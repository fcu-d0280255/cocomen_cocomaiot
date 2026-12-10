using System;
using System.Linq;
using System.Collections.Generic;
using Binodata.IoT.Library.DataResult;
using Cocoma.ClawApp.Business.CoreBusiness.CooperationVendorBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.DBBusiness;
using Binodata.IoT.Library.Helper;

namespace Cocoma.ClawApp.Business.CoreBusiness.CooperationSiteBusiness
{
    public static class CooperationVendorServant
    {
        public static IEnumerable<IndexViewModel> Index()
        {
            return CooperationVendorRecord.FindAll<IndexViewModel>();
        }

        public static ApiResult<List<CooperationSiteViewModel>> IndexForApi()
        {
            try
            {
                var result = from model in CooperationVendorRecord.FindAll<CooperationSite>()
                             select new CooperationSiteViewModel
                             {
                                 Name = model.LocationCode,
                                 City = model.City,
                                 Town = model.Town,
                                 Address = model.LocationAddress,
                                 Longitude = model.Longitude,
                                 Latitude = model.Latitude,
                                 BusinessHours = model.BusinessHours,
                                 Memo = model.Memo,
                                 CreateDateTime = model.CreateDateTime.Regular(),
                                 UpdateDateTime = model.UpdateDateTime.Regular()
                             };
                return Api.OK(result.ToList());
            }
            catch
            {
                return Api.Error< List<CooperationSiteViewModel> >("其他錯誤( 199 )");
            }
        }

        public static DetailsViewModel Details(Guid guid)
        {
            return CooperationVendorRecord.First<DetailsViewModel>( m => m.LocationGUID == guid);
        }

        public static EditViewModel Edit(Guid guid)
        {
            return CooperationVendorRecord.First<EditViewModel>(m => m.LocationGUID == guid);
        }

        public static void Update(Guid LocationGUID, UpdateViewModel vm)
        {
            CooperationVendorRecord.UpdateFirst(m => m.LocationGUID== LocationGUID, vm);
        }

        public static void Create(CreateViewModel vm)
        {
            CooperationVendorRecord.Create(vm);
        }

        public static void Delete(Guid guid)
        {
            CooperationVendorRecord.DeleteFirst( m => m.LocationGUID == guid);
        }

        private static string Regular(this DateTime? time)
        {
            return time.HasValue ? time.Value.ToString("yyyyMMddHHmmss") : null;
        }
    }
}





