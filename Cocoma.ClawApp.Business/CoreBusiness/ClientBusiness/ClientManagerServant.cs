using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Helper;
using Binodata.MetaTech.Common.Services;
using Binodata.Web.Common.Constants;
using Binodata.Web.Common.Models;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.Service;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.ClawApp.Business.ViewModels;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Mail;
using System.Transactions;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness
{
    public partial class ClientManagerServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private IUnitOfWork unitofWork = null;

        //private GenericDataAccess<Managers> dataAccess = null;
        //private ClientManagerQuery managerQuery = null;
        //private ClientQuery clientQuery = null;
        private UserInfo user = null;
        private static string timeZone = null;

        public ClientManagerServant()
        {
            InitDataAccess();
        }
        public ClientManagerServant(UserInfo userInfo)
        {
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
        }


        public Optional<IEnumerable<ClientManagerViewModel>> Index()
        {
            return logger.TryCatch<IEnumerable<ClientManagerViewModel>>(() =>
            {
                var vm = ManagerRecord.FindAll<ClientManagerViewModel>();
                return Optional<IEnumerable<ClientManagerViewModel>>.Ok(vm);
            });
        }

        /// <summary>
        /// 新增下層單位帳戶
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        /// 
        //entity.AccountType = GetAccountTypeByClientLayer(clients.First().Layer);
        public Optional<string> Create(CreateClientManagerViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                var client = ClientRecord.First(m => m.ClientId == user.ClientId);
                vm.AccountType = GeneralConstType.GetAccountTypeCode(AccountTypeName.Dealer);

                ManagerRecord.Create<CreateClientManagerViewModel>(vm);
                Register(vm);
                return Optional<string>.Ok("Manager has been Registered");
            });
        }

        private int GetAccountTypeByClientLayer(int layer)
        {
            switch (layer)
            {
                case 0:
                    return 0;
                case 1:
                    return 1;
                case 2:
                case 3:
                case 4:
                    return 2;
                case 5:
                    return 3;
                default:
                    throw new Exception(string.Format("Cilents Table Layer {0} Not Exist", layer));
            }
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
                    Role = GetRoleByAccountType(vm.AccountType),
                    NickName = vm.NickName,
                    ValidateType = RegisterType.EmailPhoneAtLeastOne
                });
            if (result == false)
                throw new Exception("註冊登入伺服器失敗");
        }

        private void Register(AccountViewModel vm)
        {
            Binodata.Libary.Utility.VOptional<RegisterResult> result =
                AuthenticationService.RegisterDirectConfirm(new RegisterModel
                {
                    Account = vm.Account,
                    Password = vm.Password,
                    Email = vm.Mail,
                    PhoneNumber = vm.CellPhoneNumber,
                    Role = GetRoleByAccountType(vm.AccountType),
                    ValidateType = RegisterType.EmailPhoneAtLeastOne
                });
            if (result == false)
                throw new Exception("註冊登入伺服器失敗");
        }

        public Optional<string> Delete(Guid guid)
        {
            return logger.TryCatch<string>(() =>
            {
                var manager = ManagerRecord.DeleteFirst(m => m.GUID == guid);
                return Optional<string>.Ok("Manager has been deleted");
            });
        }

        public Optional<DetailClientManagerViewModel> Detail(Guid guid)
        {
            return logger.TryCatch<DetailClientManagerViewModel>(() =>
            {
                var manager = ManagerRecord.First<DetailClientManagerViewModel>(m => m.GUID == guid);
                manager.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(manager.CreateDateTime.Value, timeZone); ;
                manager.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(manager.UpdateDateTime.Value, timeZone); ;
                return Optional<DetailClientManagerViewModel>.Ok(manager);
            });
        }

        public Optional<UpdateClientManagerViewModel> Update(Guid guid)
        {
            return logger.TryCatch<UpdateClientManagerViewModel>(() =>
            {
                var manager = ManagerRecord.First<UpdateClientManagerViewModel>(m => m.GUID == guid);
                return Optional<UpdateClientManagerViewModel>.Ok(manager);
            });
        }

        public Optional<string> Update(UpdateClientManagerViewModel vm)
        {
            return logger.TryCatch<string>(() =>
            {
                ManagerRecord.UpdateFirst(m => m.GUID == vm.GUID, vm);
                return Optional<string>.Ok("Manager has been updated");
            });
        }

        public Optional<UpdateSettingClientManagerViewModel> SettingUpdate(Guid guid)
        {
            return logger.TryCatch<UpdateSettingClientManagerViewModel>(() =>
            {
                var manager = ManagerRecord.First<UpdateSettingClientManagerViewModel>(m => m.GUID == guid);
                return Optional<UpdateSettingClientManagerViewModel>.Ok(manager);
            });
        }

        public Optional<string> SettingUpdate(UpdateSettingClientManagerViewModel vm)
        {
            return logger.TryCatch<string>(() =>
            {
                ManagerRecord.UpdateFirst(m => m.GUID == vm.GUID, vm);
                return Optional<string>.Ok("Manager has been updated");
            });
        }
        public void Dispose()
        {
        }

    }

    public partial class ClientManagerServant
    {
        public Optional<CreateClientManagerViewModel> Create(Guid clientGuid)
        {
            return logger.TryCatch<CreateClientManagerViewModel>(() =>
            {
                //var vm = AppendReadOnlyData(new CreateClientManagerViewModel());
                var vm = new CreateClientManagerViewModel();
                var client = ClientRecord.First(m => m.ClientGUID == clientGuid);
                vm.ClientGuid = client.ClientGUID.Value;
                vm.ClientId = client.ClientId;
                return Optional<CreateClientManagerViewModel>.Ok(vm);
            });
        }

        //public Optional<CreateClientManagerViewModel> AddInvalid(CreateClientManagerViewModel vm)
        //{
        //    return logger.TryCatch<CreateClientManagerViewModel>(() =>
        //    {
        //        vm = AppendReadOnlyData(vm);
        //        return Optional<CreateClientManagerViewModel>.Ok(vm);
        //    });
        //}

        public Optional<UpdateClientManagerViewModel> UpdateInvalid(UpdateClientManagerViewModel vm)
        {
            return logger.TryCatch<UpdateClientManagerViewModel>(() =>
            {
                vm = AppendReadOnlyData(vm);
                return Optional<UpdateClientManagerViewModel>.Ok(vm);
            });
        }

        //private CreateClientManagerViewModel AppendReadOnlyData(CreateClientManagerViewModel vm)
        //{
        //    var userClient = ClienteRecord.FindUserClient(user);
        //    var usserChildClients = clientQuery.FindChildClients(userClient, x => true);
        //    var clientsSelectList = usserChildClients.Select(childClient => new SelectListItem()
        //    {
        //        Value = childClient.ClientGUID.ToString(),
        //        Text = childClient.Name
        //    });
        //    vm.ClientsSelectList = clientsSelectList;
        //    return vm;
        //}

        private UpdateClientManagerViewModel AppendReadOnlyData(UpdateClientManagerViewModel vm)
        {
            var clientManager = ManagerRecord.First(m => m.GUID == vm.GUID);
            var client = ClientRecord.First(m => m.ClientId == clientManager.ClientId);
            vm.Account = clientManager.Account;
            vm.ClientName = client.Name;
            return vm;
        }

        public static string GetRoleByAccountType(int accountType)
        {
            return AccountTypeRecord.First<MemberAccountType>(m => m.AccountTypeId == accountType).AccountTypeName;
        }
    }
    public partial class ClientManagerServant
    {
        public Optional<string> RegisterAuthorizedStore(RegisterViewModel vm)
        {
            return logger.Transaction(() =>
            {
                Client client = CreateClient(vm);
                CreateClientPocket(client);
                CreateManager(vm, client);
                SendMail(vm);

                return Optional<string>.Ok("Client an manager has been Registered");
            });
        }

        private void SendMail(RegisterViewModel vm)
        {
            if (vm.AccountViewModel.Mail != null)
            {
                SmtpClient clientMail = new SmtpClient("smtp.gmail.com", 587);
                clientMail.EnableSsl = true;
                clientMail.Credentials = new NetworkCredential("gaussian1998@gmail.com", "cxnibfauxqwxaugi");/*("simon@cocomen-iot.com", "1q2w#E$R");*/
                clientMail.Send("simon@cocomen-iot.com", vm.AccountViewModel.Mail
                   , "[Cocomen]註冊特約商後台登入帳號密碼",
                   "您好，您已成功註冊COCOMEN特約商，隨信附上您的特約商帳號密碼，" + "\r\n"
                   + "歡迎使用COCOMEN特約商後台登入進行管理，感謝您的使用，謝謝。" + "\r\n"
                   + "帳號:" + " " + vm.AccountViewModel.Account + "\r\n"
                   + "密碼:" + vm.AccountViewModel.Password);
            }
        }

        private void CreateManager(RegisterViewModel vm, Client client)
        {
            var ManagerdataBase = new GenericDataAccess<Manager>(unitofWork);

            Manager manager = AutoMapperInstance.ConvertModel<AccountViewModel, Manager>(vm.AccountViewModel);

            vm.AccountViewModel.AccountType = manager.AccountType = GeneralConstType.GetAccountTypeCode(AccountTypeName.SpecialStore);
            vm.AccountViewModel.ClientId = manager.ClientId = client.ClientId;
            manager.CreateDateTime = DateTime.UtcNow;
            manager.UpdateDateTime = DateTime.UtcNow;

            ManagerdataBase.Add(manager);

            Register(vm.AccountViewModel);
        }

        private void CreateClientPocket(Client client)
        {
            var ClientPocketdataBase = new GenericDataAccess<ClientPocket>(unitofWork);

            ClientPocket clientpocket = new ClientPocket();

            clientpocket.ClientId = client.ClientId;
            clientpocket.CurrencyId = (int)CurrencyType.SystemPoint;
            clientpocket.Amount = GeneralConstType.GetIniTableAmount(IniTableMemo.StoreSystemAmountInit);
            clientpocket.CreateDateTime = DateTime.UtcNow;
            clientpocket.UpdateDateTime = DateTime.UtcNow;

            ClientPocket Purchaseclientpocket = new ClientPocket();

            Purchaseclientpocket.ClientId = client.ClientId;
            Purchaseclientpocket.CurrencyId = (int)CurrencyType.PurchasePoint;
            Purchaseclientpocket.Amount = 0;
            Purchaseclientpocket.CreateDateTime = DateTime.UtcNow;


            ClientPocketdataBase.Add(clientpocket);
            ClientPocketdataBase.Add(Purchaseclientpocket);
        }

        private Client CreateClient(RegisterViewModel vm)
        {
            var dataBase = new GenericDataAccess<Client>(unitofWork);

            Client client = AutoMapperInstance.ConvertModel<RegisterViewModel, Client>(vm);

            client.Account = ClientStaticServant.GenerateClientAccount();
            client.ClientType = GeneralConstType.GetClientTypeCode(ClientTypeName.SpecialStore);
            client.Layer = vm.Layer + 1;
            client.Creator = vm.Name;
            client.CreateDateTime = DateTime.UtcNow;
            client.UpdateDateTime = DateTime.UtcNow;
            client.ClientStatusId = vm.ClientStatusId;
            client.IsOnSite = vm.IsOnSite;
            dataBase.Add(client);

            client.ParentClientId = vm.ClientId;


            var clientCategoryDataAccesss = new GenericDataAccess<ClientCategory>(unitofWork);
            IQueryable<ClientCategory> query = clientCategoryDataAccesss.QueryByCondition(x => x.Id == vm.CategoryId);
            client.ClientCategory.Add(query.Single());
           
            dataBase.Update(client);

            var thmblist = vm.ThumbList;

            PhotoRecord.Update(m => vm.ThumbList.Contains(m.Id), entity => entity.ClientId = client.ClientId);

            return client;
        }
    }
}
