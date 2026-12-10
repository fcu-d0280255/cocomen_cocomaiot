using Binodata.ClawDevice.Management.Business.CoreBusiness.ClientsBusiness.ViewModels;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ConstBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.Services;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.IoT.Cocoma.Entities.EF;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Helper;
//using Binodata.Libary.Utility;
using Binodata.MetaTech.Common.Services;
using Binodata.Web.Common.Constants;
using Binodata.Web.Common.Models;
using NLog;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Transactions;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ClientsBusiness
{
    public partial class ClientManagerServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<Managers> dataAccess = null;
        private ClientManagerQuery managerQuery = null;
        private ClientQuery clientQuery = null;
        private UserInfo user = null;
        private static string timeZone = null;

        public ClientManagerServant(UserInfo userInfo)
        {
            user = userInfo;
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            IUnitOfWork unitofWork = factory.GetUnitOfWork<BINODATA_IOT_COCOMAEntities>();
            dataAccess = new GenericDataAccess<Managers>(unitofWork);
            clientQuery = new ClientQuery(unitofWork.GetGenericRepository<Clients>());
            managerQuery = new ClientManagerQuery(unitofWork.GetGenericRepository<Managers>());
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }

        /// <summary>
        /// 新增下層單位帳戶,未完成
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        public Optional<string> Add(CreateClientManagerViewModel vm)
        {
            return logger.TryCatch<string>(() =>
            {
                using (var scope = new TransactionScope())
                {

                    Managers clientManager = AutoMapperInstance.ConvertModel<CreateClientManagerViewModel, Managers>(vm);
                    clientManager.Creator = user.Account;
                    clientManager.AccountType = 3;
                    clientManager.Role = ConstServant.GetAccountTypeName(3);//下層單位
                    clientManager.ClientId = clientQuery.SelectByGUID(vm.ClientGuid).ClientId;

                    //未完成的欄位
                    //clientManager.AccountStatus;

                    dataAccess.Add(clientManager);
                    Register(vm);
                    scope.Complete();
                    return Optional<string>.Ok("Client has been inserted");
                }
            });
        }

        /// <summary>
        /// 驗證ViewModel
        /// </summary>
        /// <param name="mail">信箱</param>
        /// <param name="phone">電話</param>
        /// <returns></returns>
        public Optional<ModelStateDictionary> CheckViewModel(string mail, string phone)
        {
            return logger.CheckViewModel(modelState =>
            {
                CheckMailPhoneFilled(modelState, mail, phone);
            });
        }

        /// <summary>
        /// 檢查信箱或電話的擇一必填
        /// </summary>
        /// <param name="modelState"></param>
        /// <param name="mail">信箱</param>
        /// <param name="phone">電話</param>
        private void CheckMailPhoneFilled(ModelStateDictionary modelState, string mail, string phone)
        {
            if (string.IsNullOrEmpty(mail) && string.IsNullOrEmpty(phone))
            {
                modelState.AddModelError("ValidateException", "信箱或電話 擇一必填");
            }
        }

        /// <summary>
        /// 註冊登入伺服器
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        private void Register(CreateClientManagerViewModel vm)
        {
            Binodata.Libary.Utility.VOptional<RegisterResult> result =
                AuthenticationService.RegisterDirectConfirm(new RegisterModel
                {
                    Account = vm.Account,
                    Password = vm.Password,
                    Email = vm.Mail,
                    PhoneNumber = vm.CellPhoneNumber,
                    Role = ConstServant.GetAccountTypeName(3),
                    NickName = vm.NickName,
                    ValidateType = RegisterType.EmailPhoneAtLeastOne
                });
            if (result == false)
                throw new Exception("註冊登入伺服器失敗");
        }

        public Optional<IPagedList<ClientManagerViewModel>> PageList(int page = 1, int pageSize = 10)
        {
            return logger.TryCatch(() =>
            {
                IQueryable<Managers> dbms = dataAccess.QueryByCondition(PageListFilter()).OrderBy(x => x.ManagerId);
                IPagedList<ClientManagerViewModel> pagedVms = AutoMapperInstance.QueryableToPagedList<Managers, ClientManagerViewModel>(dbms, page, pageSize,
                    (dbm, vm) =>
                    {
                        vm.ClientName = dbm.Clients.Name;
                    });
                return Optional<IPagedList<ClientManagerViewModel>>.Ok(pagedVms);
            });
        }

        public Optional<List<ClientManagerViewModel>> GetManagersList(int batchPage = 0, int fetchSize = 5000)
        {
            //var query = dataAccess.QueryByCondition(PageListFilter()).OrderBy(x => x.ManagerId);
            //var viewModel = AutoMapperInstance.QueryableToIEnumerable<Managers, ClientManagerViewModel>(manager,
            //    (dbm, vm) => {
            //        vm.ClientName = dbm.Clients.Name;
            //    }).ToList();
            //return Optional<List<ClientManagerViewModel>>.Ok(viewModel);
            return logger.TryCatch<List<ClientManagerViewModel>>(() =>
            {
                var query = dataAccess.QueryByCondition(PageListFilter()).OrderBy(x => x.ManagerId);

                var vms = AutoMapperInstance.ConvertModel<List<Managers>, List<ClientManagerViewModel>>(query.ToList());

                return Optional<List<ClientManagerViewModel>>.Ok(vms);
            });
        }

        /// <summary>
        /// 若user為Layer0 秀除了Lay0以外全部
        /// 若user為非Layer0 只秀下層
        /// </summary>
        /// <returns></returns>
        private Expression<Func<Managers, Boolean>> PageListFilter()
        {
            if (user.Layer == 0)
            {
                return x => x.Clients.Layer > 0;
            }
            else
            {
                return x => x.Clients.ParentClientId == user.ClientId;
            }
        }

        public Optional<string> Delete(Guid guid)
        {
            return logger.TryCatch<string>(() =>
            {
                var manager = managerQuery.SelectByGUID(guid);
                dataAccess.Delete(manager);
                return Optional<string>.Ok("Manager has been deleted");
            });
        }

        public Optional<DetailClientManagerViewModel> Detail(Guid guid)
        {
            return logger.TryCatch<DetailClientManagerViewModel>(() =>
            {
                var manager = managerQuery.SelectByGUID(guid);
                var vm = AutoMapperInstance.ConvertModel<Managers, DetailClientManagerViewModel>(manager);
                vm.ClientName = manager.Clients.Name;
                if (vm.CreateDateTime != null)
                {
                    vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.CreateDateTime.Value, timeZone);
                }
                if (vm.UpdateDateTime != null)
                {
                    vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.UpdateDateTime.Value, timeZone);
                }
                return Optional<DetailClientManagerViewModel>.Ok(vm);
            });
        }

        public Optional<UpdateClientManagerViewModel> Update(Guid guid)
        {
            return logger.TryCatch<UpdateClientManagerViewModel>(() =>
            {
                var manager = managerQuery.SelectByGUID(guid);
                UpdateClientManagerViewModel vm = AutoMapperInstance.ConvertModel<Managers, UpdateClientManagerViewModel>(manager);
                vm.ClientName = manager.Clients.Name;
                return Optional<UpdateClientManagerViewModel>.Ok(vm);
            });
        }

        public Optional<string> Update(UpdateClientManagerViewModel vm)
        {
            return logger.TryCatch<string>(() =>
            {
                var managers = managerQuery.SelectByGUID(vm.ManagerGUID);
                vm.Account = managers.Account;
                var updManagers = AutoMapperInstance.ConvertModel<UpdateClientManagerViewModel, Managers>(vm, managers);
                updManagers.Updator = user.Account;
                dataAccess.Update(updManagers);
                return Optional<string>.Ok("Manager has been updated");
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

    public partial class ClientManagerServant
    {
        public Optional<CreateClientManagerViewModel> Add()
        {
            return logger.TryCatch<CreateClientManagerViewModel>(() =>
            {
                var vm = AppendReadOnlyData(new CreateClientManagerViewModel());
                return Optional<CreateClientManagerViewModel>.Ok(vm);
            });
        }

        public Optional<CreateClientManagerViewModel> AddInvalid(CreateClientManagerViewModel vm)
        {
            return logger.TryCatch<CreateClientManagerViewModel>(() =>
            {
                vm = AppendReadOnlyData(vm);
                return Optional<CreateClientManagerViewModel>.Ok(vm);
            });
        }

        public Optional<UpdateClientManagerViewModel> UpdateInvalid(UpdateClientManagerViewModel vm)
        {
            return logger.TryCatch<UpdateClientManagerViewModel>(() =>
            {
                vm = AppendReadOnlyData(vm);
                return Optional<UpdateClientManagerViewModel>.Ok(vm);
            });
        }

        private CreateClientManagerViewModel AppendReadOnlyData(CreateClientManagerViewModel vm)
        {
            var userClient = clientQuery.FindUserClient(user);
            var usserChildClients = clientQuery.FindChildClients(userClient, x => true);
            var clientsSelectList = usserChildClients.Select(childClient => new SelectListItem()
            {
                Value = childClient.ClientGUID.ToString(),
                Text = childClient.Name
            });
            vm.ClientsSelectList = clientsSelectList;
            return vm;
        }

        private UpdateClientManagerViewModel AppendReadOnlyData(UpdateClientManagerViewModel vm)
        {
            var clientManager = managerQuery.SelectByGUID(vm.ManagerGUID);
            vm.Account = clientManager.Account;
            vm.ClientName = clientManager.Clients.Name;
            return vm;
        }

    }
}
