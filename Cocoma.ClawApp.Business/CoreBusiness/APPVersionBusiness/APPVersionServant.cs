using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Format.DateFormat;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.APPVersionBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness
{
    public class APPVersionServant : IDisposable
    {

        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<APPVersion> dataAccess = null;
        private IUnitOfWork unitofWork = null;
        private UserInfo user = null;

        public APPVersionServant()
        {
            InitDataAccess();
        }

        public APPVersionServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<APPVersion>(unitofWork);
        }

        public Optional<List<APPVersionIndexViewModel>> Index()
        {
            return logger.TryCatch(() =>
            {
                var query = dataAccess.QueryByCondition(x =>true);

                if (query != null)
                {
                    List<APPVersionIndexViewModel> vm = AutoMapperInstance.ConvertModel<List<APPVersion>, List<APPVersionIndexViewModel>>(query.ToList());
                    return Optional<List<APPVersionIndexViewModel>>.Ok(vm);
                }

                return Optional<List<APPVersionIndexViewModel>>.Error("查無此資料", 406);
            });
        }

        public Optional<APPVersionUpdateViewModel> Update(long id)
        {
            return logger.Transaction(() =>
            {
                var query = dataAccess.QueryByCondition(x => x.Id == id).Single();

                APPVersionUpdateViewModel vm = null;

                if (query != null)
                {
                     vm = AutoMapperInstance.ConvertModel<APPVersion, APPVersionUpdateViewModel>(query);
                    return Optional<APPVersionUpdateViewModel>.Ok(vm);
                }
                
                return Optional<APPVersionUpdateViewModel>.Error("查無此資料", 406);
            });
        }

        public Optional<string> Update(APPVersionUpdateViewModel vm)
        {
            return logger.Transaction(() =>
            {
                APPVersion appVersion = dataAccess.QueryByCondition(x => x.Id == vm.Id).Single();

                appVersion.VerCode = vm.VerCode;
                appVersion.VerName = vm.VerName;
                appVersion.Description = vm.Description;
                dataAccess.Update(appVersion);

                return Optional<string>.Ok("AppVersion has been updated");
            });
        }

        public Optional<APPVersionsViewModel> GetVersion(string os)
        {
            return logger.TryCatch(() =>
            {
                var query = dataAccess.QueryByCondition(x => x.OS == os).SingleOrDefault();

                if (query != null)
                {
                    APPVersionsViewModel vm = AutoMapperInstance.ConvertModel<APPVersion, APPVersionsViewModel>(query);
                    return Optional<APPVersionsViewModel>.Ok(vm);
                }

                return Optional<APPVersionsViewModel>.Error("查無此資料", 406);
            });
        }

        public void Dispose()
        {
            if (dataAccess != null)
            {
                dataAccess.Dispose();
            }
        }
    }
}
