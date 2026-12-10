using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.Common;
using Cocoma.Member.Entities;
using Binodata.IoT.Cocoma.Entities.EF;

namespace Cocoma.ClawApp.Services.AdminWeb
{
    /// <summary>
    /// 吉祥物內購項目
    /// </summary>
    public class MascotProductService : BaseService<MascotProduct>, IMascotProductService
    {
        /// <summary>
        /// service
        /// </summary>
        /// <param name="dbModel">dbmodel</param>
        public MascotProductService(COCOMA_MEMBER_DBEntities dbModel, BINODATA_IOT_COCOMAEntities iotDbModel)
            : base(dbModel, iotDbModel)
        {

        }

        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        public PageResult<MascotProductListVm> GetList(SearchVm search)
        {
            var data = DbModel.MascotProduct
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedDate)
                .Where(x => x.IsEnabled)
                .Select(x => new MascotProductListVm()
                {
                    ProductId = x.ProductId,
                    Title = x.Title,
                    PocketAmount = x.PocketAmount,
                    PhotoId = x.PhotoId,
                    IsPublish = x.IsPublish,
                    GooglePlayProductId = x.GooglePlayProductId,
                    AppStoreProductId = x.AppStoreProductId,
                    CreatedDate = x.CreatedDate
                });

            // search MascotProduct data
            if (!string.IsNullOrEmpty(search.KeyWord))
            {
                data = data.Where(x => x.Title.Contains(search.KeyWord));
            }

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
        public Result<string> GetCreateSave(MascotProductDetailVm vmD, string userId)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                var data = new MascotProduct();
                data.ProductId = Guid.NewGuid();
                data.Title = vmD.Title;
                data.PocketAmount = vmD.PocketAmount;
                data.PhotoId = vmD.PhotoId;
                data.GooglePlayProductId = vmD.GooglePlayProductId;
                data.AppStoreProductId = vmD.AppStoreProductId;
                data.CreatedBy = userId;
                data.CreatedDate = DateTime.UtcNow.ToTaipeiTime();
                data.UpdatedBy = userId;
                data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();
                data.IsPublish = vmD.IsPublish;
                data.IsEnabled = true;

                DbModel.MascotProduct.Add(data);
                DbModel.SaveChanges();

                result.Success = true;
                result.Id = data.ProductId.ToString();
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
        /// <param name="id">beacon id</param>
        /// <returns></returns>
        public MascotProductDetailVm GetDetail(Guid id)
        {
            var data = DbModel.MascotProduct.Where(x => x.ProductId == id).FirstOrDefault();
            if (data != null)
            {
                var pageData = new MascotProductDetailVm();
                pageData.ProductId = data.ProductId;
                pageData.Title = data.Title;
                pageData.PhotoId = data.PhotoId;
                pageData.PocketAmount = data.PocketAmount;
                pageData.GooglePlayProductId = data.GooglePlayProductId;
                pageData.AppStoreProductId = data.AppStoreProductId;
                pageData.IsPublish = data.IsPublish;
                pageData.CreatedBy = data.CreatedBy;
                pageData.CreatedDate = data.CreatedDate;
                pageData.UpdatedBy = data.UpdatedBy;
                pageData.UpdatedDate = data.UpdatedDate;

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
        public Result<string> GetEditSave(MascotProductDetailVm vmD, string userId)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                var data = DbModel.MascotProduct.Where(x => x.ProductId == vmD.ProductId).FirstOrDefault();
                if (data != null)
                {
                    data.Title = vmD.Title;
                    data.PocketAmount = vmD.PocketAmount;
                    data.PhotoId = vmD.PhotoId;
                    data.GooglePlayProductId = vmD.GooglePlayProductId;
                    data.AppStoreProductId = vmD.AppStoreProductId;
                    data.UpdatedBy = userId;
                    data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();
                    data.IsPublish = vmD.IsPublish;

                    DbModel.SaveChanges();

                    result.Id = data.ProductId.ToString();
                    result.Success = true;
                }
            }
            catch (Exception e)
            {
                result.Message = e.Message;
            }
            return result;
        }
    }
}
