using Binodata.IoT.Cocoma.Entities.EF;
using Cocoma.ClawApp.Business.Common;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.PropStore;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Services.AdminWeb
{
    /// <summary>
    /// 商城道具項目
    /// </summary>
    public class PropStoreService : BaseService<PropStore>, IPropStoreService
    {
        /// <summary>
        /// service
        /// </summary>
        /// <param name="dbModel">dbmodel</param>
        public PropStoreService(COCOMA_MEMBER_DBEntities dbModel, BINODATA_IOT_COCOMAEntities iotDbModel)
            : base(dbModel, iotDbModel)
        {

        }

        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        public PageResult<PropStoreListVm> GetList(SearchVm search)
        {
            var data = DbModel.PropStore
               .AsNoTracking()
               .OrderByDescending(x => x.UpdatedDate)
               .Where(x => x.IsEnabled)
               .Select(x => new PropStoreListVm
               {
                   PropId = x.PropId,
                   Name = x.Name,
                   PhotoId = x.PhotoId,
                   Description = x.Description,
                   CurrencyValue = x.CurrencyValue,
                   ContributionValue = x.ContributionValue,
                   HpValue = x.HpValue,
                   ExpValue = x.ExpValue,
                   IsPublish = x.IsPublish,
                   UpdateDate = x.UpdatedDate
               });

            // sorting
            data = QueryHelper.Sorting(data.AsQueryable(), search.Sorting, search.SortingDesc);

            // page result
            return QueryHelper.ToPageResult(data.AsQueryable(), search);
        }

        /// <summary>
        /// create-save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="userId">user id</param>
        /// <returns></returns>
        public Result<string> GetCreateSave(PropStoreDetailVm vmD, string userId)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                var data = new PropStore();
                data.PropId = Guid.NewGuid();
                data.Name = vmD.Name;
                data.PhotoId = vmD.PhotoId;
                data.Description = vmD.Description;
                data.CurrencyValue = vmD.CurrencyValue;
                data.ContributionValue = vmD.ContributionValue;
                data.HpValue = vmD.HpValue;
                data.ExpValue = vmD.ExpValue;
                data.CreatedBy = userId;
                data.CreatedDate = DateTime.UtcNow.ToTaipeiTime();
                data.UpdatedBy = userId;
                data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();
                data.IsPublish = vmD.IsPublish;
                data.IsEnabled = true;

                // create InteractItem
                GetCreateInteractItemSave(data.PropId, data.Name);

                DbModel.PropStore.Add(data);
                DbModel.SaveChanges();

                result.Success = true;
                result.Id = data.PropId.ToString();
            }
            catch (Exception e)
            {
                result.Message = e.Message;
            }
            return result;
        }

        /// <summary>
        /// detail
        /// </summary>
        /// <param name="id">prop id</param>
        /// <returns></returns>
        public PropStoreDetailVm GetDetail(Guid id)
        {
            var data = DbModel.PropStore.Where(x => x.PropId == id).FirstOrDefault();
            if (data != null)
            {
                var pageData = new PropStoreDetailVm
                {
                    PropId = data.PropId,
                    Name = data.Name,
                    PhotoId = data.PhotoId,
                    Description = data.Description,
                    CurrencyValue = data.CurrencyValue,
                    ContributionValue = data.ContributionValue,
                    HpValue = data.HpValue,
                    ExpValue = data.ExpValue,
                    CreateBy = data.CreatedBy,
                    CreateDate = data.CreatedDate,
                    UpdateBy = data.UpdatedBy,
                    UpdateDate = data.UpdatedDate,
                    IsPublish = data.IsPublish
                };

                return pageData;
            }
            return null;
        }

        /// <summary>
        /// edit-save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="userId">user id</param>
        /// <returns></returns>
        public Result<string> GetEditSave(PropStoreDetailVm vmD, string userId)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                var data = DbModel.PropStore.Where(x => x.PropId == vmD.PropId).FirstOrDefault();
                if (data != null)
                {
                    data.Name = vmD.Name;
                    data.PhotoId = vmD.PhotoId;
                    data.Description = vmD.Description;
                    data.CurrencyValue = vmD.CurrencyValue;
                    data.ContributionValue = vmD.ContributionValue;
                    data.HpValue = vmD.HpValue;
                    data.ExpValue = vmD.ExpValue;
                    data.IsPublish = vmD.IsPublish;
                    data.UpdatedBy = userId;
                    data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();

                    // update InteractItem
                    GetEditInteractItemSave(data.PropId, data.Name);

                    DbModel.SaveChanges();

                    result.Id = data.PropId.ToString();
                    result.Success = true;
                }
            }
            catch (Exception e)
            {
                result.Message = e.Message;
            }
            return result;
        }

        #region 共用

        /// <summary>
        /// create InteractItem
        /// </summary>
        /// <param name="propId">商城道具編號</param>
        /// <param name="propName">商城道具名稱</param>
        /// <param name="isPublish">商城道具狀態</param>
        public void GetCreateInteractItemSave(Guid propId, string propName)
        {
            var data = new InteractItem();
            data.InteractItemId = propId;
            data.ItemType = 6;
            data.ItemTypeName = propName;
            data.IsEnabled = true;

            DbModel.InteractItem.Add(data);
        }

        /// <summary>
        /// 更新InteractItem
        /// </summary>
        /// <param name="propId">商城道具編號</param>
        /// <param name="propName">商城道具名稱</param>
        /// <param name="isPublish">商城道具狀態</param>
        public void GetEditInteractItemSave(Guid propId, string propName)
        {
            var data = DbModel.InteractItem.Where(x => x.InteractItemId == propId && x.ItemType == 6).FirstOrDefault();
            if (data != null)
            {
                data.ItemTypeName = propName;
            }
            else
            {
                GetCreateInteractItemSave(propId, propName);
            }
        }

        #endregion
    }
}
