using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Helper;
using Binodata.Libary.Utility;
using Binodata.MetaTech.Common.Services;
using Binodata.Web.Common.Constants;
using Binodata.Web.Common.Models;
using Cocoma.ClawApp.Business.CoreBusiness.ASAppAccountBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.ASAppAccountBusiness
{
    public class ASAppAccountServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<Manager> dataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        private static string timeZone = null;

        public ASAppAccountServant()
        {
            InitDataAccess();
        }
        public ASAppAccountServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<Manager>(unitofWork);
        }

        public Optional<List<ASAppAccountViewModel>> List(long clientId)
        {
            return logger.Transaction(() =>
            {
                var GetAccountType = GeneralConstType.GetAccountTypeCode(AccountTypeName.SpecialStoreAPP);

                IQueryable<Manager> query = dataAccess.QueryByCondition(x => x.AccountType == GetAccountType).Where(x => x.ClientId == clientId).OrderByDescending(x => x.CreateDateTime);

                var vms = AutoMapperInstance.ConvertModel<List<Manager>, List<ASAppAccountViewModel>>(query.ToList());

                foreach (var vm in vms)
                {
                    vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.CreateDateTime.Value, timeZone);
                    vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.UpdateDateTime.Value, timeZone);
                }

                return Optional<List<ASAppAccountViewModel>>.Ok(vms);
            });
        }

        public Optional<bool> HasAccount(string account)
        {
            return logger.Transaction<bool>(() =>
            {
                bool result = false;

                var ManagerdataBase = new GenericDataAccess<Manager>(unitofWork);
                IQueryable<Manager> query = ManagerdataBase.QueryByCondition(x => x.Account == account);

                var resident = query.SingleOrDefault();

                if (resident == null)
                {
                    result = true;
                }
                return Optional<bool>.Ok(result);
            });
        }


        public Optional<string> RegisterAuthorizedStore(ASAppAccountCreateViewModel vm, long clientId)
        {
            return logger.Transaction(() =>
            {
                Manager manager = AutoMapperInstance.ConvertModel<ASAppAccountCreateViewModel, Manager>(vm);
                manager.Name = vm.Name;
                CreateManager(vm, clientId);

                return Optional<string>.Ok("Client an manager has been Registered");
            });
        }


        private void CreateManager(ASAppAccountCreateViewModel vm, long clientId)
        {
            var ManagerdataBase = new GenericDataAccess<Manager>(unitofWork);

            Manager manager = new Manager();

            vm.AccountType = manager.AccountType = GeneralConstType.GetAccountTypeCode(AccountTypeName.SpecialStoreAPP);
            vm.ClientId = manager.ClientId = clientId;

            manager.Name = vm.Name;
            manager.Account = vm.Account;
            manager.GUID = vm.ClientGUID;
            manager.CreateDateTime = DateTime.UtcNow;
            manager.UpdateDateTime = DateTime.UtcNow;

            ManagerdataBase.Add(manager);
            Register(vm);
        }

        public static string GetRoleByAccountType(int accountType)
        {
            return AccountTypeRecord.First<MemberAccountType>(m => m.AccountTypeId == accountType).AccountTypeName;
        }

        private void Register(ASAppAccountCreateViewModel vm)
        {
            RegisterModel vms = new RegisterModel();

            vms.Account = vm.Account;
            vms.Password = vm.Password;
            vms.Role = GetRoleByAccountType(vm.AccountType);
            vms.ValidateType = RegisterType.NotNeed;

            Binodata.Libary.Utility.VOptional<RegisterResult> result = AuthenticationService.RegisterDirectConfirm(vms);

            if (result == false)
                throw new Exception("註冊登入伺服器失敗");
        }
        public Optional<string> Delete(Guid guid)
        {
            return logger.Transaction(() =>
            {
                var ManagerdataBase = new GenericDataAccess<Manager>(unitofWork);
                Manager manager = ManagerdataBase.QueryByCondition(x => x.GUID == guid).Single();

                dataAccess.Delete(manager);

                return Optional<string>.Ok("record has been affected");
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
