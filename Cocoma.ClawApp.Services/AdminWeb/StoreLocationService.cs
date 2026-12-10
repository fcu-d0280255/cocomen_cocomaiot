using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.Member.Entities;
using Binodata.IoT.Cocoma.Entities.EF;

namespace Cocoma.ClawApp.Services.AdminWeb
{
    public class StoreLocationService : BaseService<Beacon>, IStoreLocationService
    {
        /// <summary>
        /// service
        /// </summary>
        /// <param name="dbModel">dbmodel</param>
        public StoreLocationService(COCOMA_MEMBER_DBEntities dbModel, BINODATA_IOT_COCOMAEntities iotDbModel)
            : base(dbModel, iotDbModel)
        {

        }

        /// <summary>
        /// List
        /// </summary>
        /// <returns></returns>
        public List<StoreLocationVm> GetList()
        {
            var data = IotDbModel.StoreLocations.Include(x => x.StoreLocationType)
                .OrderBy(x => x.City)
                .Where(x => x.LocationGUID.HasValue)
                .Select(x => new StoreLocationVm()
                {
                    LocationGuid = x.LocationGUID.Value,
                    Name = x.LocationCode + "(" + x.StoreLocationType.LocationTypeName + ")",
                    CityName = x.City,
                    TownName = x.Town,
                    Address = x.LocationAddress
                });
            return data.ToList();
        }

        /// <summary>
        /// 取得未指定吉祥物的店家
        /// </summary>
        /// <param name="id">mascotId</param>
        /// <returns></returns>
        public List<StoreLocationVm> GetMascotList(Guid? id)
        {
            // 取得未刪除的吉祥物所綁定的店家，不管有沒有啟用
            var locationGuids = DbModel.Mascot.Where(x => x.LocationGuid != null && x.IsEnabled && x.MascotId != id).Select(x => x.LocationGuid).ToList();
            var data = IotDbModel.StoreLocations.Include(x => x.StoreLocationType)
                .OrderBy(x => x.City)
                .Where(x => x.LocationGUID.HasValue && !locationGuids.Contains(x.LocationGUID))
                .Select(x => new StoreLocationVm()
                {
                    LocationGuid = x.LocationGUID.Value,
                    Name = x.LocationCode + "(" + x.StoreLocationType.LocationTypeName + ")",
                    CityName = x.City,
                    TownName = x.Town,
                    Address = x.LocationAddress
                });
            return data.ToList();
        }

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id">guid</param>
        /// <returns></returns>
        public StoreLocationVm GetDetail(Guid id)
        {
            var data = IotDbModel.StoreLocations.Include(x => x.StoreLocationType)
                .OrderBy(x => x.City)
                .Where(x => x.LocationGUID.HasValue && x.LocationGUID == id)
                .Select(x => new StoreLocationVm()
                {
                    LocationGuid = x.LocationGUID.Value,
                    Name = x.LocationCode + "(" + x.StoreLocationType.LocationTypeName + ")",
                    CityName = x.City,
                    TownName = x.Town,
                    Address = x.LocationAddress
                });
            return data.FirstOrDefault();
        }
    }
}
