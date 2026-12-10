using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.CoreBusiness.Mascot;
using Cocoma.Member.Entities;
using Binodata.IoT.Cocoma.Entities.EF;

namespace Cocoma.ClawApp.Services.AdminWeb
{
    /// <summary>
    /// 吉祥物使用者貢獻度記錄
    /// </summary>
    public class MascotInteractLogService : BaseService<Beacon>, IMascotInteractLogService
    {
        /// <summary>
        /// service
        /// </summary>
        /// <param name="dbModel">dbmodel</param>
        public MascotInteractLogService(COCOMA_MEMBER_DBEntities dbModel, BINODATA_IOT_COCOMAEntities iotDbModel)
            : base(dbModel, iotDbModel)
        {

        }

        /// <summary>
        /// List
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        public PageResult<MascotInteractLogListVm> GetList(SearchVm search)
        {
            // log data
            var data = DbModel.MascotInteractLog
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new MascotInteractLogListVm()
                {
                    LogId = x.LogId,
                    LocationName = x.LocationCode,
                    MascotId = x.MascotId,
                    MascotName = x.MascotName,
                    MemberId = x.MemberId,
                    MemberAccount = x.MemberAccount,
                    MemberName = x.MemberName,
                    ActionName = x.Action + (x.ItemType == 6 ? x.PropsName : ((ItemTypes)x.ItemType).ToString()),
                    ItemTypeName = ((ItemTypes)x.ItemType).ToString(),
                    GiftTypeName = ((ItemTypes)x.GiftType).ToString(),
                    GiftAmount = x.GiftAmount,
                    PropsName = x.PropsName,
                    PrizeGuid = x.PrizeGuid,
                    PrizeName = (x.GiftType == 4 ? x.PrizeName : (((ItemTypes)x.GiftType).ToString() + x.GiftAmount)),
                    IsPrizeVirtual = x.IsPrizeVirtual,
                    CreatedDate = x.CreatedDate
                });
            
            // search log
            if (!string.IsNullOrEmpty(search.KeyWord))
            {
                data = data.Where(x => x.LocationName.Contains(search.KeyWord) 
                                    || x.MascotName.Contains(search.KeyWord) 
                                    || x.MemberAccount.Contains(search.KeyWord)
                                    || x.MemberName.Contains(search.KeyWord)
                                    || x.ActionName.Contains(search.KeyWord)
                                    || x.ItemTypeName.Contains(search.KeyWord)
                                    || x.GiftTypeName.Contains(search.KeyWord)
                                    || x.PropsName.Contains(search.KeyWord)
                                    || x.PrizeName.Contains(search.KeyWord)
                );
            }

            // sorting
            data = QueryHelper.Sorting(data, search.Sorting, search.SortingDesc);

            // page result
            return QueryHelper.ToPageResult(data, search);
        }

        #region 共用

        /// <summary>
        /// 店家列表
        /// </summary>
        /// <param name="ids">locationGuid array</param>
        /// <returns></returns>
        private List<GuidNameVm> GetLocationList(List<Guid> ids)
        {
            var data = IotDbModel.StoreLocations.AsNoTracking()
                .OrderByDescending(x => x.CreateDateTime)
                .Where(x => x.LocationGUID.HasValue && ids.Contains(x.LocationGUID.Value))
                .Select(x => new GuidNameVm()
                {
                    PageId = x.LocationGUID.Value,
                    PageName = x.LocationCode
                });
            return data.ToList();
        }

        #endregion
    }
}
