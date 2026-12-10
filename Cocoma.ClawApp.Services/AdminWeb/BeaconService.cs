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
    public class BeaconService : BaseService<Beacon>, IBeaconService
    {
        /// <summary>
        /// service
        /// </summary>
        /// <param name="dbModel">dbmodel</param>
        public BeaconService(COCOMA_MEMBER_DBEntities dbModel, BINODATA_IOT_COCOMAEntities iotDbModel)
            : base(dbModel, iotDbModel)
        {

        }

        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        public PageResult<BeaconListVm> GetList(SearchVm search)
        {
            // beacon data
            var beaconData = DbModel.Beacon
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedDate)
                .Where(x => x.IsEnabled && x.LocationGuid.HasValue);

            // beacon to list
            var data = beaconData.ToList();

            // 店家data + search
            var storeData = GetLocationList(data.Select(x => x.LocationGuid.Value));

            // beacon jon store
            var pageData = data.Join(
                storeData,
                x => x.LocationGuid,
                l => l.PageId,
                (x, l) => new BeaconListVm()
                {
                    BeaconId = x.BeaconId,
                    Name = x.Name,
                    Major = x.Major,
                    Minor = x.Minor,
                    IsPublish = x.IsPublish,
                    CreatedDate = x.CreatedDate,
                    LocationGuid = x.LocationGuid,
                    LocationName = l.PageName
                });

            // search beacon data
            if (!string.IsNullOrEmpty(search.KeyWord))
            {
                pageData = pageData.Where(x => x.Name.Contains(search.KeyWord)
                                                || x.Major.Contains(search.KeyWord)
                                                || x.Minor.Contains(search.KeyWord)
                                                || x.LocationName.Contains(search.KeyWord)
                );
            }

            // sorting
            pageData = QueryHelper.Sorting(pageData.AsQueryable(), search.Sorting, search.SortingDesc);

            // page result
            return QueryHelper.ToPageResult(pageData.AsQueryable(), search);
        }

        /// <summary>
        /// create-save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="userId">user id</param>
        /// <returns></returns>
        public Result<string> GetCreateSave(BeaconDetailVm vmD, string userId)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                var beaconData = DbModel.Beacon.FirstOrDefault(x => x.Major == vmD.Major && x.Minor == vmD.Minor);
                if (beaconData != null)
                {
                    result.Success = false;
                    result.Message = "資料已重復";
                    return result;
                }

                var data = new Beacon();
                data.BeaconId = Guid.NewGuid();
                data.Name = vmD.Name;
                data.Major = vmD.Major;
                data.Minor = vmD.Minor;
                data.CreatedBy = userId;
                data.CreatedDate = DateTime.UtcNow.ToTaipeiTime();
                data.UpdatedBy = userId;
                data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();
                data.IsPublish = vmD.IsPublish;
                data.IsEnabled = true;
                data.LocationGuid = vmD.LocationGuid;

                DbModel.Beacon.Add(data);
                DbModel.SaveChanges();

                result.Success = true;
                result.Id = data.BeaconId.ToString();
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
        public BeaconDetailVm GetDetail(Guid id)
        {
            var data = DbModel.Beacon.Where(x => x.BeaconId == id).FirstOrDefault();
            if (data != null)
            {
                var pageData = new BeaconDetailVm();
                pageData.BeaconId = data.BeaconId;
                pageData.Name = data.Name;
                pageData.Major = data.Major;
                pageData.Minor = data.Minor;
                pageData.IsPublish = data.IsPublish;
                pageData.LocationGuid = data.LocationGuid;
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
        public Result<string> GetEditSave(BeaconDetailVm vmD, string userId)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                var beaconData = DbModel.Beacon.Where(x => x.IsEnabled).FirstOrDefault(x => x.BeaconId != vmD.BeaconId && x.Major == vmD.Major && x.Minor == vmD.Minor);
                if (beaconData != null)
                {
                    result.Success = false;
                    result.Message = "資料已重復";
                    return result;
                }

                var data = DbModel.Beacon.Where(x => x.BeaconId == vmD.BeaconId).FirstOrDefault();
                if (data != null)
                {
                    data.Name = vmD.Name;
                    data.Major = vmD.Major;
                    data.Minor = vmD.Minor;
                    data.UpdatedBy = userId;
                    data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();
                    data.IsPublish = vmD.IsPublish;
                    data.LocationGuid = vmD.LocationGuid;

                    DbModel.SaveChanges();

                    result.Id = data.BeaconId.ToString();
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
        /// 店家列表
        /// </summary>
        /// <param name="ids">locationGuid array</param>
        /// <returns></returns>
        private List<GuidNameVm> GetLocationList(IEnumerable<Guid> ids)
        {
            var data = IotDbModel.StoreLocations.AsNoTracking()
                .OrderByDescending(x => x.CreateDateTime)
                .Where(x => x.LocationGUID.HasValue && ids.Contains(x.LocationGUID.Value));

            var pageData = data.Select(x => new GuidNameVm()
            {
                PageId = x.LocationGUID.Value,
                PageName = x.LocationCode
            });
            return pageData.ToList();
        }

        #endregion
    }
}
