using AutoMapper;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.Web.Common.Services;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Cocoma.ClawApp.Business.ModelMapper;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness;
using Cocoma.ClawApp.Business.Security;
using System.Web;
using System.Web.Mvc;
using Binodata.Libary.Utility;
using System.Web.Configuration;
using System.IO;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.AppointedStoreBusiness;
using System.Net;
using Cocoma.ClawApp.Business.Common;
using System.Transactions;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness
{
    public partial class ClientServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private UserInfo user = null;
        private GenericDataAccess<Client> dataAccess = null;
        private GenericDataAccess<ClientPocket> ClientPocketdataAccess;
        private GenericDataAccess<ClientPocketLog> ClientPocketLogdataAccess;
        private GenericDataAccess<Manager> ManagerdataBase = null;
        private GenericDataAccess<SharedRewardCommonInfo> SharedRewardCommonInfodataBase = null;
        private static string timeZone = null;
        private IUnitOfWork unitofWork = null;
        private Binodata.IoT.Cocoma.Entities.EF.BINODATA_IOT_COCOMAEntities cocomaContext;
        private string filePath = WebConfigurationManager.AppSettings["ClientURL"];


        private MapperConfiguration config;

        public ClientServant()
        {
            InitDataAccess();
            InitMapperConfig();
        }



        public ClientServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            InitMapperConfig();
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            cocomaContext = new Binodata.IoT.Cocoma.Entities.EF.BINODATA_IOT_COCOMAEntities();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<Client>(unitofWork);
            ClientPocketdataAccess = new GenericDataAccess<ClientPocket>(unitofWork);
            ClientPocketLogdataAccess = new GenericDataAccess<ClientPocketLog>(unitofWork);
            ManagerdataBase = new GenericDataAccess<Manager>(unitofWork);
        }
        private void InitMapperConfig()
        {
            config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<ClientCategory, CategoryViewModel>();
                cfg.CreateMap<Client, ClientViewModel>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => GetClientCategoryTextList(src)))
                .ForMember(dest => dest.PicSrc, opt => opt.MapFrom(src => GetClientPictureFileNameList(src)))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClientGUID.Value));
                cfg.CreateMap<Client, ClientDetailViewModel>();
                cfg.CreateMap<Client, ClientSettingViewModel>()
                    .ForMember(dest => dest.ParentClientName,
                                opt => opt.MapFrom(src => src.Client2 != null ? src.Client2.Name : ""));
                cfg.CreateMap<Client, SharedRewardClient>();
                cfg.CreateMap<Client, IndexViewModel>()
                .ForMember(dest => dest.ClientStatusName, opt => opt.MapFrom(src => src.ClientStatus.TypeName));
            });
        }

        /// <summary>
        /// 若user為Layer0 秀除了Lay0以外全部
        /// 若user為非Layer0 只秀下層
        /// </summary>
        /// <returns></returns>
        private Expression<Func<Manager, Boolean>> ManagerFilter(long clientID)
        {
            return x => x.ClientId == clientID;
        }

        /// <summary>
        /// 若user為Layer0 秀除了Lay0以外全部
        /// 若user為非Layer0 只秀下層
        /// </summary>
        /// <returns></returns>
        private Expression<Func<Client, Boolean>> ClientFilter(int dealerClientType)
        {
            if (user.Layer == 0)
            {
                return x => x.Layer > 0 && x.ClientType == dealerClientType;
            }
            else
            {
                return x => x.ParentClientId == user.ClientId && x.ClientType == dealerClientType;
            }
        }

        public Optional<List<IndexViewModel>> Index()
        {
            return logger.Transaction(() =>
            {
                var dealerClientType = GeneralConstType.GetClientTypeCode(ClientTypeName.Dealer);

                IQueryable<Client> query = dataAccess.QueryByCondition(ClientFilter(dealerClientType)).OrderByDescending(x => x.CreateDateTime);

                var vms = config.ConvertModel<List<Client>, List<IndexViewModel>>(query.ToList());

                foreach (var item in vms)
                {
                    GetParentIdName(item);

                    GenericDataAccess<ClientPocket> ClientPocketdataBase = GetSystemPointAmount(item);

                    GetPurchasePointAmount(item, ClientPocketdataBase);

                    item.HasbeenUsed = HasBeenUsed(item.ClientId);
                }

                return Optional<List<IndexViewModel>>.Ok(vms);
            });
        }

        private bool HasBeenUsed(long clientId)
        {
            var HasbeenUsed = false;
            var result = dataAccess.QueryByCondition(x => x.ParentClientId == clientId).Count();
            if (result != 0)
            {
                HasbeenUsed = true;
            }
            return HasbeenUsed;
        }

        private static void GetPurchasePointAmount(IndexViewModel item, GenericDataAccess<ClientPocket> ClientPocketdataBase)
        {
            var PurchasePointCode = (int)CurrencyType.PurchasePoint;

            IQueryable<ClientPocket> PurchasePointquery = ClientPocketdataBase.QueryByCondition(x => x.ClientId == item.ClientId).Where(x => x.CurrencyId == PurchasePointCode);

            var getPurchasePoint = PurchasePointquery.SingleOrDefault();

            if (getPurchasePoint != null)
            {
                item.PurchasePoint = getPurchasePoint.Amount;
            }
        }

        private GenericDataAccess<ClientPocket> GetSystemPointAmount(IndexViewModel item)
        {
            var ClientPocketdataBase = new GenericDataAccess<ClientPocket>(unitofWork);

            var SystemPointCode = (int)CurrencyType.SystemPoint;

            IQueryable<ClientPocket> SystemPointquery = ClientPocketdataBase.QueryByCondition(x => x.ClientId == item.ClientId).Where(x => x.CurrencyId == SystemPointCode);

            var getSystemPoint = SystemPointquery.SingleOrDefault();

            if (getSystemPoint != null)
            {
                item.SystemPoint = getSystemPoint.Amount;
            }

            return ClientPocketdataBase;
        }

        private void GetParentIdName(IndexViewModel item)
        {
            IQueryable<Client> Parentquery = dataAccess.QueryByCondition(x => x.ClientId == item.ParentClientId);

            var getParentName = Parentquery.SingleOrDefault().Name;

            item.ParentClientName = getParentName;
        }

        /// <summary>
        /// 新增下層營運商的商業邏輯層
        /// 主要對應Controller之 action name 的接口
        /// 由此商業邏輯層去負責統整下層營運商相關功能的邏輯
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        public Optional<string> Create(CreateViewModel vm)
        {
            return logger.Transaction(() =>
            {
                Client client = CreateClient(vm);

                CreateClientPocket(client);

                return Optional<string>.Ok("Client has been inserted");
            });
        }

        public List<ClientListViewModel> ClientList()
        {
            string ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
            var query = dataAccess.QueryByCondition(x => x.ClientType == 2 && x.ClientStatusId == 0);
            var devicequery = cocomaContext.StoreLocations.Where(x => x.LocationTypeId == 4);
            List<ClientListViewModel> vm = new List<ClientListViewModel>();
            if (query != null)
            {
                vm = AutoMapperInstance.ConvertList<Client, ClientListViewModel>(query, (dbm, vms) =>
                {

                    vms.PicUrl = dbm.Picture.Select(x => "http://" + ftpPath + "/upload/Client/" + x.FileName).ToList();
                });
            }
            return CombineDeviceClient(vm,devicequery);
        }

        private List<ClientListViewModel> CombineDeviceClient(List<ClientListViewModel> vm, IQueryable<Binodata.IoT.Cocoma.Entities.EF.StoreLocations> query)
        {
            List<ClientListViewModel> result = new List<ClientListViewModel>();
            result = vm;
            foreach (var item in query)
            {
                result.Add(
                    new ClientListViewModel
                    {
                        Name = item.LocationCode,
                        Telephone = item.Telephone,
                        Town = item.Town,
                        City = item.City,
                        LocationAddress = item.LocationAddress,
                        BusinessHours = item.BusinessHours,
                        Longitude = (float)item.Longitude,
                        Latitude = (float)item.Latitude,
                        Email = "",
                        Memo = item.Memo,
                        PicUrl = GetStoreFileNameList(item.LocationId)
                    }
               );
            }
            return result;
        }

        private void CreateClientPocket(Client client)
        {
            var ClientPocketdataBase = new GenericDataAccess<ClientPocket>(unitofWork);

            ClientPocket clientpocket = new ClientPocket();

            clientpocket.ClientId = client.ClientId;
            clientpocket.CurrencyId = (int)CurrencyType.SystemPoint;
            clientpocket.Amount = GeneralConstType.GetIniTableAmount(IniTableMemo.ClientSystemAmountInit);
            clientpocket.CreateDateTime = DateTime.UtcNow;

            ClientPocket Purchaseclientpocket = new ClientPocket();

            Purchaseclientpocket.ClientId = client.ClientId;
            Purchaseclientpocket.CurrencyId = (int)CurrencyType.PurchasePoint;
            Purchaseclientpocket.Amount = 0;
            Purchaseclientpocket.CreateDateTime = DateTime.UtcNow;

            ClientPocketdataBase.Add(clientpocket);
            ClientPocketdataBase.Add(Purchaseclientpocket);
        }

        private Client CreateClient(CreateViewModel vm)
        {
            Client client = AutoMapperInstance.ConvertModel<CreateViewModel, Client>(vm);

            client.Account = ClientStaticServant.GenerateClientAccount();
            client.ClientType = GeneralConstType.GetClientTypeCode(ClientTypeName.Dealer);
            client.Layer = user.Layer + 1;
            client.Creator = user.Account;
            client.CreateDateTime = DateTime.UtcNow;
            client.ParentClientId = user.ClientId;
            client.ClientStatusId = ClientStatusCode.Review; //經銷商需審核
            dataAccess.Add(client);

            return client;
        }

        public Optional<string> Delete(Guid guid)
        {
            return logger.TryCatch<string>(() =>
            {
                Client client = dataAccess.QueryByCondition(x => x.ClientGUID == guid).Single();
                var result = HasAppointedStore(client.ClientId);

                if (result)
                    return Optional<String>.Error("Client can not be deleted because he has AppointedStore");

                DeleteManager(client.ClientId);
                DeleteClientPocketLog(client.ClientId);
                DeleteClientPocket(client.ClientId);
                dataAccess.Delete(client);

                return Optional<string>.Ok("Client has been deleted");
            });
        }

        public Optional<ClientBankViewModel> ClientBankInfoUpdate(Guid guid)
        {
            return logger.Transaction(() =>
            {
                Client client = dataAccess.QueryByCondition(x => x.ClientGUID == guid).Single();

                var vm = AutoMapperInstance.ConvertModel<Client, ClientBankViewModel>(client);

                return Optional<ClientBankViewModel>.Ok(vm);
            });
        }

        public Optional<string> ClientBankInfoUpdate(ClientBankViewModel vm)
        {
            return logger.TryCatch<string>(() =>
            {
                Client client = dataAccess.QueryByCondition(x => x.ClientGUID == vm.ClientGUID).Single();
                client.Memo = vm.Memo;
                client.Email = vm.Email;
                client.FinancialCode = vm.FinancialCode;
                client.BankAccount = vm.BankAccount;
                client.UpdateDateTime = DateTime.UtcNow;
                dataAccess.Update(client);

                return Optional<string>.Ok("BankInfo has been updated");
            });
        }

        private bool HasAppointedStore(long clientId)
        {
            int asNum = dataAccess.QueryByCondition(x => x.ParentClientId == clientId).Count();
            return asNum != 0 ? true : false;
        }

        private void DeleteManager(long clientId)
        {
            List<Manager> managerList = ManagerdataBase.QueryByCondition(x => x.ClientId == clientId).ToList();
            if (managerList != null)
            {
                foreach (var manager in managerList)
                {
                    ManagerdataBase.Delete(manager);
                }
            }
        }

        private void DeleteClientPocketLog(long clientId)
        {
            List<ClientPocketLog> clientPocketLogList = ClientPocketLogdataAccess.QueryByCondition(x => x.ClientId == clientId).ToList();
            if (clientPocketLogList != null)
            {
                foreach (var clientPocketLog in clientPocketLogList)
                {
                    ClientPocketLogdataAccess.Delete(clientPocketLog);
                }
            }
        }

        private void DeleteClientPocket(long clientId)
        {
            List<ClientPocket> clientPocketList = ClientPocketdataAccess.QueryByCondition(x => x.ClientId == clientId).ToList();
            if (clientPocketList != null)
            {
                foreach (var clientPocket in clientPocketList)
                {
                    ClientPocketdataAccess.Delete(clientPocket);
                }
            }
        }

        public Optional<DetailsViewModel> Details(Guid guid)
        {
            return logger.TryCatch(() =>
            {
                var vm = ClientRecord.First<DetailsViewModel>(m => m.ClientGUID == guid);

                vm.clientManagerViewModels = ManagerRecord.Find<ClientManagerViewModel>(ManagerFilter(vm.ClientID));

                foreach (var clientManager in vm.clientManagerViewModels)
                {
                    clientManager.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(clientManager.CreateDateTime.Value, timeZone);
                    clientManager.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(clientManager.UpdateDateTime.Value, timeZone);
                }

                IQueryable<Client> Parentquery = dataAccess.QueryByCondition(x => x.ClientId == vm.ParentClientId);

                var getParentName = Parentquery.SingleOrDefault().Name;

                vm.ParentClientName = getParentName;
                vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.CreateDateTime.Value, timeZone);
                vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.UpdateDateTime.Value, timeZone);
                vm.ClientBankInfo = GetClientBankInfo(vm.ClientID);
                vm.user = user;
                return Optional<DetailsViewModel>.Ok(vm);
            });
        }

        private ClientBankViewModel GetClientBankInfo(long clientId)
        {
            ClientBankViewModel vm = new ClientBankViewModel();
            var client = dataAccess.QueryByCondition(X => X.ClientId == clientId).FirstOrDefault();
            if (client != null)
            {
                vm.Memo = client.Memo;
                vm.Email = client.Email;
                vm.BankAccount = client.BankAccount;
                vm.FinancialCode = client.FinancialCode;
            }
            return vm;
        }

        public Optional<UpdateViewModel> Edit(Guid guid)
        {
            return logger.TryCatch<UpdateViewModel>(() =>
            {
                var vm = ClientRecord.First<UpdateViewModel>(m => m.ClientGUID == guid);
                return Optional<UpdateViewModel>.Ok(vm);
            });
        }


        public Optional<string> Update(UpdateViewModel vm)
        {
            return logger.TryCatch<string>(() =>
            {
                ClientRecord.First(m => m.ClientGUID == vm.ClientGUID);

                if (vm.City == "請選擇")
                {
                    vm.City = null;
                    vm.Town = null;
                }
                ClientRecord.UpdateFirst(m => m.ClientGUID == vm.ClientGUID, vm);

                return Optional<string>.Ok("Client has been updated");
            });
        }

        public Optional<UpdateSettingStoreViewModel> StoreEdit(Guid guid)
        {
            return logger.TryCatch<UpdateSettingStoreViewModel>(() =>
            {
                Client client = dataAccess.QueryByCondition(x => x.ClientGUID == guid).Single();

                var vm = AutoMapperInstance.ConvertModel<Client, UpdateSettingStoreViewModel>(client);

                vm.CategoryId = client.ClientCategory.FirstOrDefault().Id;

                var PictureDataBase = new GenericDataAccess<Picture>(unitofWork);
                IQueryable<Picture> query = PictureDataBase.QueryByCondition(x => x.ClientId == client.ClientId);

                if (query != null)
                {
                    vm.Photos = query.Select(m => new PrizeBusiness.ViewModel.Photo { Id = m.Id, FileName = m.FileName }).ToList();

                    foreach (var photo in vm.Photos)
                    {
                        var ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
                        photo.Src = "http://" + ftpPath + "/upload/Client/" + photo.FileName;

                    }
                }

                return Optional<UpdateSettingStoreViewModel>.Ok(vm);
            });
        }


        public Optional<string> StoreUpdate(UpdateSettingStoreViewModel vm)
        {
            return logger.TryCatch<string>(() =>
            {
                Client client = dataAccess.QueryByCondition(x => x.ClientGUID == vm.ClientGUID).Single();
                client.Name = vm.Name;
                client.ClientAliasesName = vm.ClientAliasesName;
                client.City = vm.City;
                client.Town = vm.Town;
                client.LocationAddress = vm.LocationAddress;
                client.Longitude = vm.Longitude;
                client.Latitude = vm.Latitude;
                client.Telephone = vm.Telephone;
                client.Fax = vm.Fax;
                client.BusinessHours = vm.BusinessHours;
                client.Memo = vm.Memo;
                client.Updator = user.Account;
                client.TaxId = vm.TaxId;

                dataAccess.Update(client);

                var clientCategoryDataAccesss = new GenericDataAccess<ClientCategory>(unitofWork);

                var StoreOriginalCategory = client.ClientCategory.FirstOrDefault().Id;
                IQueryable<ClientCategory> Clientquery = clientCategoryDataAccesss.QueryByCondition(x => x.Id == StoreOriginalCategory);
                client.ClientCategory.Remove(Clientquery.Single());

                IQueryable<ClientCategory> query = clientCategoryDataAccesss.QueryByCondition(x => x.Id == vm.CategoryId);
                client.ClientCategory.Add(query.Single());

                dataAccess.Update(client);

                if (vm.ThumbList != null)
                    PhotoRecord.Update(m => vm.ThumbList.Contains(m.Id), entity => entity.ClientId = client.ClientId);

                return Optional<string>.Ok("Client has been updated");
            });
        }

        private string Regular(DateTime? time)
        {
            return time.HasValue ? time.Value.ToString("yyyyMMddHHmmss") : null;
        }


        /// <summary>
        /// 確認特約商可否登入
        /// </summary>
        /// <param name="vms"></param>
        /// <returns></returns>
        public Optional<bool> CheckStoreLogin(string account)
        {
            return logger.TryCatch(() =>
            {
                bool result = false;

                var ManagerdataBase = new GenericDataAccess<Manager>(unitofWork);
                IQueryable<Manager> query = ManagerdataBase.QueryByCondition(x => x.Account == account);

                var ClientStatusId = query.Single().Client.ClientStatusId;

                var StatusIsOn = GeneralConstType.GetClientStatusCode(ClientStatusName.On);

                if (ClientStatusId == StatusIsOn)
                {
                    result = true;
                }

                return Optional<bool>.Ok(result);
            });
        }



        /// <summary>
        /// 特約商確認送出次數
        /// </summary>
        /// <param name="vms"></param>
        /// <returns></returns>
        public Optional<string> DepositCheckConfirm(DepositCheckVIewModel vms, string account)
        {
            UpdateDepositTask(vms, account);
            AddDepositCheckLog(vms);
            DecreaseDeposit(vms);

            return Optional<string>.Ok("Memeber deposit has been inserted. The record has been reviewing...");
        }

        /// <summary>
        /// 特約商取消送出次數
        /// </summary>
        /// <param name="vms"></param>
        /// <returns></returns>
        public Optional<string> DepositCheckCancel(DepositCheckVIewModel vms, string account)
        {
            return logger.TryCatch(() =>
            {
                UpdateDepositTask(vms, account);
                AddDepositCheckLog(vms);

                return Optional<string>.Ok("Memeber deposit has been inserted. The record has been reviewing...");
            });
        }


        /// <summary>
        /// 確認是否存在審核中的紀錄
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Optional<DepositCheckRespVIewModel> ReviewDeposit(DepositCheckVIewModel value, string account)
        {
            return logger.Transaction(() =>
            {
                var DepositRecordExist = HasDepositRecord(value);

                DepositCheckRespVIewModel vm = new DepositCheckRespVIewModel();
                Optional<DepositCheckRespVIewModel> result = null;

                bool isDoConfirm = value.Check;


                if (isDoConfirm)
                {
                    result = DoConfirmDeposit(value, DepositRecordExist, vm, account);
                }
                else
                {
                    result = DoCancelDeposit(value, DepositRecordExist, vm, account);
                }

                return result;
            });
        }

        /// <summary>
        /// 執行特約商審核行為
        /// </summary>
        /// <param name="value"></param>
        /// <param name="DepositRecordExist"></param>
        /// <param name="vm"></param>
        /// <returns></returns>
        public Optional<DepositCheckRespVIewModel> DoConfirmDeposit(DepositCheckVIewModel value, bool DepositRecordExist, DepositCheckRespVIewModel vm, string account)
        {
            Optional<DepositCheckRespVIewModel> result;
            if (DepositRecordExist)
            {
                result = ConfirmDepositIsEnough(value, vm, account);
            }
            else
            {
                vm.Success = 0;
                result = Optional<DepositCheckRespVIewModel>.Error("查無此交易紀錄,交易確認失敗", 404, vm);
            }

            return result;
        }

        /// <summary>
        /// 特約商執行取消審核紀錄行為
        /// </summary>
        /// <param name="value"></param>
        /// <param name="DepositRecordExist"></param>
        /// <param name="vm"></param>
        /// <returns></returns>
        private Optional<DepositCheckRespVIewModel> DoCancelDeposit(DepositCheckVIewModel value, bool DepositRecordExist, DepositCheckRespVIewModel vm, string account)
        {
            Optional<DepositCheckRespVIewModel> result;
            if (DepositRecordExist)
            {
                vm.Success = 1;
                DepositCheckCancel(value, account);
                PushNotification(value, vm, account);

                result = Optional<DepositCheckRespVIewModel>.Ok(vm);
            }
            else
            {
                vm.Success = 0;
                result = Optional<DepositCheckRespVIewModel>.Error("查無此交易紀錄,交易取消失敗", 402, vm);
            }

            return result;
        }

        /// <summary>
        /// 確認特約商次數是否足夠 足夠則交易成功，不足則交易失敗
        /// </summary>
        /// <param name="value"></param>
        /// <param name="vm"></param>
        /// <returns></returns>
        public Optional<DepositCheckRespVIewModel> ConfirmDepositIsEnough(DepositCheckVIewModel value, DepositCheckRespVIewModel vm, string account)
        {
            Optional<DepositCheckRespVIewModel> result;
            var CheckClientPocket = CheckClientAmount(value);
            if (CheckClientPocket.Value)
            {
                //審核的資料存在且次數足夠
                vm.Success = 1;
                DepositCheckConfirm(value, account);
                PushNotification(value, vm, account);

                result = Optional<DepositCheckRespVIewModel>.Ok(vm);
            }
            else
            {
                vm.Success = 0;
                result = Optional<DepositCheckRespVIewModel>.Error("特約商次數不足,交易確認失敗", 403, vm);
            }

            return result;
        }

        private void PushNotification(DepositCheckVIewModel value, DepositCheckRespVIewModel vm, string account)
        {
            Service.PushService servant = new Service.PushService();
            DepositCheckPushViewModel vmp = new DepositCheckPushViewModel();
            var deposit = GetDepositTaskByTaskId(value.TaskId);

            vmp.Check = value.Check;
            vmp.Taskid = value.TaskId;
            vmp.text = "已獲得" + deposit.Deposit + "次數";
            vmp.UpdateTime = vm.UpdateDateTime;
            vmp.Type = "Deposit";

            var title = "審核通過";
            var text = "已獲得" + deposit.Deposit + "次數";

            if (!vmp.Check)
            {
                vmp.text = "特約商取消" + deposit.Deposit + "次數";
                title = "取消次數";
                text = "特約商取消" + deposit.Deposit + "次數";
            }

            var memberDataBase = new GenericDataAccess<Cocoma.Member.Entities.Member>(unitofWork);
            Cocoma.Member.Entities.Member member = memberDataBase.QueryByCondition(x => x.Account == deposit.MemberAccount).SingleOrDefault();
            servant.SendPushNotification(member.PushToken, title, text, vmp);
        }

        /// <summary>
        /// 確認特約商口袋是否有足夠的次數
        /// </summary>
        /// <param name="vms"></param>
        /// <returns></returns>
        public Optional<bool> CheckClientAmount(DepositCheckVIewModel vms)
        {
            return logger.TryCatch(() =>
            {
                bool result = false;

                DepositTask GetDepositRecord = GetDepositTaskByTaskId(vms.TaskId);

                var GetDeposit = GetDepositRecord.Deposit;
                var GetClientGUID = GetDepositRecord.StoreGUID;

                IQueryable<Client> Clientquery = dataAccess.QueryByCondition(x => x.ClientGUID == GetClientGUID);

                var GetClientAmount = Clientquery.Single().ClientPocket.Select(x => x.Amount).Sum();

                if (GetClientAmount >= GetDeposit)
                {
                    result = true;
                }
                return Optional<bool>.Ok(result);
            });
        }


        /// <summary>
        /// 藉由TaskId取得DepositTask
        /// </summary>
        /// <param name="vms"></param>
        /// <returns></returns>
        private DepositTask GetDepositTaskByTaskId(string TaskId)
        {
            var DepositTaskdataBase = new GenericDataAccess<DepositTask>(unitofWork);
            DepositTask GetDepositRecord = DepositTaskdataBase.QueryByCondition(x => x.TaskId == TaskId).Single();

            return GetDepositRecord;
        }


        public Optional<string> DecreaseDeposit(DepositCheckVIewModel value)
        {
            DepositTask depositRecord = GetDepositTaskByTaskId(value.TaskId);
            var ClientSystemPointIsEnough = CheckSystemPointIsEnough(depositRecord);
            var ClientSystemPointIsZero = CheckSystemPointIsZero(value, depositRecord);

            var ClientSystemPoints = GetClientSystemPointData(depositRecord, (int)CurrencyType.SystemPoint);
            var ClientPurchasePoints = GetClientSystemPointData(depositRecord, (int)CurrencyType.PurchasePoint);

            AddMemberPocketAmount(depositRecord);

            int RemainingPoint = depositRecord.Deposit - ClientSystemPoints.Amount;

            if (RemainingPoint < 0)
            {
                RemainingPoint = 0;
            }

            if (!ClientSystemPointIsZero)
            {
                AddSystemPocketDeposit(depositRecord, ClientSystemPoints, RemainingPoint);
            }

            if (!ClientSystemPointIsEnough)
            {
                AddPurchasePocketDeposit(ClientPurchasePoints, RemainingPoint);
            }

            return Optional<string>.Ok("Data has been inserted.");
        }

        private void AddPurchasePocketDeposit(ClientPocket ClientPurchasePoints, int RemainingPoint)
        {
            //update client pocket record (purchase)
            ClientPurchasePoints.Amount -= RemainingPoint;
            ClientPurchasePoints.UpdateDateTime = DateTime.UtcNow;

            ClientPocketdataAccess.Update(ClientPurchasePoints);

            //add client pocketlog (purchase)
            ClientPocketLog purchaseLog = new ClientPocketLog();

            purchaseLog.ClientId = ClientPurchasePoints.ClientId;
            purchaseLog.PocketId = ClientPurchasePoints.PocketId;
            purchaseLog.DecreaseAmount = RemainingPoint;
            purchaseLog.CreateDateTime = DateTime.UtcNow;
            purchaseLog.TransactionId = 8; //遊戲(購買次數)

            ClientPocketLogdataAccess.Add(purchaseLog);
        }

        private void AddSystemPocketDeposit(DepositTask depositRecord, ClientPocket ClientSystemPoints, int RemainingPoint)
        {
            //update client pocket record (system)
            ClientSystemPoints.Amount -= depositRecord.Deposit;

            if (ClientSystemPoints.Amount < 0)
            {
                ClientSystemPoints.Amount = 0;
            }
            ClientSystemPoints.UpdateDateTime = DateTime.UtcNow;

            ClientPocketdataAccess.Update(ClientSystemPoints);

            //add client pocketlog (system)
            ClientPocketLog clientSystemlog = new ClientPocketLog();

            clientSystemlog.ClientId = ClientSystemPoints.ClientId;
            clientSystemlog.PocketId = ClientSystemPoints.PocketId;
            clientSystemlog.DecreaseAmount = depositRecord.Deposit - RemainingPoint;
            clientSystemlog.CreateDateTime = DateTime.UtcNow;
            clientSystemlog.TransactionId = 7; //遊戲(系統次數)

            ClientPocketLogdataAccess.Add(clientSystemlog);
        }

        /// <summary>
        /// 增加會員購買取得次數
        /// </summary>
        /// <param name="depositRecord"></param>
        public void AddMemberPocketAmount(DepositTask depositRecord)
        {
            var MemberPocketdatabase = new GenericDataAccess<MemberPocket>(unitofWork);

            MemberPocket memberpocket = MemberPocketdatabase.QueryByCondition(p => p.Member.Account == depositRecord.MemberAccount && p.CurrencyId == (int)CurrencyType.PurchasePoint).Single();
            memberpocket.Amount += depositRecord.Deposit;

            MemberPocketdatabase.Update(memberpocket);

            MemberPocketLog memberlog = new MemberPocketLog();
            memberlog.PocketId = memberpocket.PocketId;
            memberlog.MemberId = memberpocket.MemberId;
            memberlog.IncreaseAmount = depositRecord.Deposit;
            memberlog.CreateDateTime = DateTime.UtcNow;

            memberpocket.Member.MemberPocketLog.Add(memberlog);

        }


        /// <summary>
        /// 確認特約商 系統贈點足夠
        /// </summary>
        /// <returns></returns>
        public bool CheckSystemPointIsEnough(DepositTask depositRecord)
        {
            bool result = false;

            var GetSystemPointData = GetClientSystemPointData(depositRecord, (int)CurrencyType.SystemPoint);

            if (GetSystemPointData.Amount >= depositRecord.Deposit)
            {
                result = true;
            }
            return result;
        }


        /// <summary>
        /// 確認特約商 系統贈點是否為零
        /// </summary>
        /// <param name="vms"></param>
        /// <returns></returns>
        public bool CheckSystemPointIsZero(DepositCheckVIewModel vms, DepositTask GetDepositRecord)
        {

            bool result = false;

            var GetSystemPointData = GetClientSystemPointData(GetDepositRecord, (int)CurrencyType.SystemPoint);

            if (GetSystemPointData.Amount == 0)
            {
                result = true;
            }
            return result;

        }


        /// <summary>
        /// 取得該筆DepositTask的特約商次數
        /// </summary>
        /// <param name="GetDepositRecord"></param>
        /// <returns></returns>
        private ClientPocket GetClientSystemPointData(DepositTask GetDepositRecord, int Currencyid)
        {
            var GetClientGUID = GetDepositRecord.StoreGUID;

            IQueryable<ClientPocket> Clientquery = ClientPocketdataAccess.QueryByCondition(x => x.Client.ClientGUID == GetClientGUID).Where(x => x.CurrencyId == Currencyid);
            var GetClientCurrencyDeposit = Clientquery.Single();

            return GetClientCurrencyDeposit;
        }


        /// <summary>
        /// 更新 提交次數記錄 審核狀態
        /// </summary>
        /// <param name="vms"></param>
        public void UpdateDepositTask(DepositCheckVIewModel vms, string account)
        {
            var DepositTaskdataBase = new GenericDataAccess<DepositTask>(unitofWork);
            IQueryable<DepositTask> query = DepositTaskdataBase.QueryByCondition(x => x.TaskId == vms.TaskId);
            var getDeposit = query.Single();

            getDeposit.Updator = account;
            getDeposit.UpdateDateTime = DateTime.UtcNow;

            if (vms.Check)
            {
                getDeposit.StatusId = GeneralConstType.GetAPPStatusTypeCode(APPstatusTypeName.Confirm);

            }
            else
            {
                getDeposit.StatusId = GeneralConstType.GetAPPStatusTypeCode(APPstatusTypeName.Cancel);
            }

            DepositTaskdataBase.Update(getDeposit);
        }


        /// <summary>
        /// 在 DepositTaskLog 新增一筆紀錄
        /// </summary>
        /// <param name="vms"></param>
        public void AddDepositCheckLog(DepositCheckVIewModel vms)
        {
            var DepositTaskLogdataBase = new GenericDataAccess<DepositTaskLog>(unitofWork);

            DepositTaskLog depositTaskLog = new DepositTaskLog();

            depositTaskLog.LogId = DateTime.UtcNow.Ticks.ToString();
            depositTaskLog.TaskId = vms.TaskId;
            depositTaskLog.StatusId = GeneralConstType.GetAPPStatusTypeCode(APPstatusTypeName.Confirm);
            depositTaskLog.CreateDateTime = DateTime.UtcNow;

            DepositTaskLogdataBase.Add(depositTaskLog);
        }


        /// <summary>
        /// 確認是否有此審核交易紀錄
        /// </summary>
        /// <param name="vms"></param>
        /// <returns></returns>
        public bool HasDepositRecord(DepositCheckVIewModel vms)
        {
            bool result = false;

            var APPstasusIsReview = GeneralConstType.GetAPPStatusTypeCode(APPstatusTypeName.Review);
            var DepositTaskdataBase = new GenericDataAccess<DepositTask>(unitofWork);
            DepositTask DepositRecord = DepositTaskdataBase.QueryByCondition(x => x.TaskId == vms.TaskId).Where(x => x.StatusId == APPstasusIsReview).SingleOrDefault();

            var CancelDeposit = CancelDeposits(DepositRecord, DepositTaskdataBase);

            if (DepositRecord != null && CancelDeposit == false)
            {
                result = true;
            }

            return result;
        }

        private Optional<bool> CancelDeposits(DepositTask DepositRecord, GenericDataAccess<DepositTask> DepositTaskdataBase)
        {
            return logger.TryCatch(() =>
            {
                bool Cancel = false;

                var NowDateTime = DateTime.UtcNow;

                var CancelDateTime = DepositRecord.CreateDateTime.AddMinutes(15);

                if (NowDateTime > CancelDateTime)
                {
                    Cancel = true;
                    var APPstasusIsCancelled = GeneralConstType.GetAPPStatusTypeCode(APPstatusTypeName.Cancel);
                    DepositRecord.StatusId = APPstasusIsCancelled;
                    DepositRecord.UpdateDateTime = DateTime.UtcNow;
                    DepositTaskdataBase.Update(DepositRecord);

                    return Optional<bool>.Ok(Cancel);
                }
                return Optional<bool>.Error("審核時效已過", 406);
            });
        }

        public Optional<ClientDepositRecordViewModel> GetClientDepoistLog(string account, string timeZone)
        {
            return logger.Transaction(() =>
            {
                var DepositTaskdataBase = new GenericDataAccess<DepositTask>(unitofWork);
                var ManagerdataBase = new GenericDataAccess<Manager>(unitofWork);

                IQueryable<Manager> Managerquery = ManagerdataBase.QueryByCondition(x => x.Account == account);
                var GetClientGUID = Managerquery.Single().Client.ClientGUID;

                IQueryable<Client> Clientquery = dataAccess.QueryByCondition(x => x.ClientGUID == GetClientGUID);
                var GetClientAmount = Clientquery.Single().ClientPocket.Select(x => x.Amount).Sum();
                var GetClientId = Clientquery.Select(x => x.ClientId).First();

                IQueryable<DepositTask> query = DepositTaskdataBase.QueryByCondition(x => x.StoreGUID == GetClientGUID).OrderByDescending(x => x.CreateDateTime);

                ClientDepositRecordViewModel allvm = new ClientDepositRecordViewModel();

                var clientCategoryDataAccesss = new GenericDataAccess<ClientCategory>(unitofWork);
                IQueryable<ClientCategory> ClientCategoryquery = clientCategoryDataAccesss.QueryByCondition(x => x.Id == GetClientId);
                var GetClientCategory = ClientCategoryquery.Select(x => x.Name).FirstOrDefault();

                allvm.Account = account;
                allvm.Amount = GetClientAmount;
                allvm.Category = GetClientCategory;
                allvm.Name = Managerquery.Single().Client.Name;

                if (query != null)
                {
                    var vms = AutoMapperInstance.ConvertList<DepositTask, DepositRecordViewModel>(query,
                     (dbm, vm) =>
                     {
                         vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone).Regular();
                         vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.UpdateDateTime, timeZone).Regular();
                         vm.StatusName = GeneralConstType.GetAPPStatusTypeName(dbm.StatusId);
                         vm.AppAccount = dbm.Updator;
                         if (dbm.MemberAccount != null)
                             vm.MemberAccount = GetPhoneLastThreeNum(dbm.MemberAccount);
                     });

                    allvm.DepositRecords = vms;
                }

                return Optional<ClientDepositRecordViewModel>.Ok(allvm);

            });
        }


        public string GetPhoneLastThreeNum(string phone)
        {
            int PhoneLength = phone.Length;
            string PhoneStr = null;

            for (int i = 0; i < PhoneLength; i++)
            {
                bool IsNum = Char.IsNumber(phone, i);

                if (IsNum)
                {
                    PhoneStr += phone.Substring(i, 1);
                }
            }

            int start = PhoneStr.Length - 4;

            string result = "******" + PhoneStr.Substring(start);

            return result;
        }

        public Optional<string> GetEncodedStoreGuid(string account)
        {
            return logger.TryCatch(() =>
            {
                IQueryable<Client> ClientQuery = dataAccess.QueryByCondition(x => x.Manager.Any(y => y.Account == account));

                var storeGUID = ClientQuery.SingleOrDefault().ClientGUID;

                if (storeGUID != null)
                {
                    var Encrypt = GetEncryptGUID(storeGUID);
                    //return Optional<string>.Ok(Encrypt);
                    var PageSwitchURL = GetPageSwitchURL(Encrypt);
                    return Optional<string>.Ok(PageSwitchURL);
                }
                else
                {
                    return Optional<string>.Error("商店不存在", 401);
                }
            });
        }

        public string GetEncryptGUID(Guid? storeGUID)
        {
            SymmetricEncryption servant = new SymmetricEncryption();

            var GetGUID = servant.Encrypt(storeGUID.ToString());
            //return GetGUID;
            var ClientGUIDEncrypt = HttpContext.Current.Server.UrlEncode(GetGUID);
            return ClientGUIDEncrypt;
        }

        public string GetPageSwitchURL(string encrypt)
        {
            string PageSwitchURL = filePath + encrypt;
            return PageSwitchURL;
        }


        public Optional<List<CategoryViewModel>> GetCategoryList()
        {
            return logger.TryCatch(() =>
            {
                var ClientCategorydataBase = new GenericDataAccess<ClientCategory>(unitofWork);
                IQueryable<ClientCategory> query = ClientCategorydataBase.QueryByCondition(x => true);

                List<CategoryViewModel> vms = config.ConvertModel<List<ClientCategory>, List<CategoryViewModel>>(query.ToList());

                return Optional<List<CategoryViewModel>>.Ok(vms);
            });
        }

        public Optional<List<ClientViewModel>> GetCooperationSiteList(GetCooperationSiteViewModel vm)
        {
            return logger.TryCatch(() =>
            {

                var ClientdataBase = new GenericDataAccess<ClientCategory>(unitofWork);
                IQueryable<ClientCategory> query = ClientdataBase.QueryByCondition(x =>
                    x.Id == (vm.CategoryId == 0 ? x.Id : vm.CategoryId)
                );
                var store = cocomaContext.StoreLocations.Where(x => x.LocationTypeId == 4).ToList();

                List<Client> clientList = CombineClientList(vm, query);
                var result = ClientConverter(clientList, store);
                return Optional<List<ClientViewModel>>.Ok(result);
            });
        }


        private List<ClientViewModel> ClientConverter(List<Client> clientList, List<Binodata.IoT.Cocoma.Entities.EF.StoreLocations> storelist)
        {
            List<ClientViewModel> result = new List<ClientViewModel>();
            foreach (var item in clientList)
            {
                result.Add(new ClientViewModel()
                {
                    Id = item.ClientGUID.Value,
                    BusinessHours = item.BusinessHours,
                    City = item.City,
                    Latitude = item.Latitude,
                    LocationAddress = item.LocationAddress,
                    Longitude = item.Longitude,
                    Name = item.Name,
                    PicSrc = GetClientPictureFileNameList(item),
                    Telephone = item.Telephone,
                    Town = item.Town,
                    Type = GetClientCategoryTextList(item),
                    ClientStatusId = item.ClientStatusId
                });
            }

            foreach (var item in storelist)
            {
                result.Add(new ClientViewModel()
                {
                    Id = item.LocationGUID.Value,
                    BusinessHours = item.BusinessHours,
                    City = item.City,
                    Latitude = item.Latitude,
                    LocationAddress = item.LocationAddress,
                    Longitude = item.Longitude,
                    Name = item.LocationCode,
                    PicSrc = GetStoreFileNameList(item.LocationId),
                    Telephone = item.Telephone,
                    Town = item.Town,
                    Type = new List<string> { "其他" },
                    ClientStatusId = 0
                });
            }


            return result;
        }

        private List<string> GetClientCategoryTextList(Client vm)
        {
            List<string> returnValue = new List<string>();
            var ClientdataBase = new GenericDataAccess<ClientCategory>(unitofWork);
            var query = ClientdataBase.QueryByCondition(x => x.Client.Where(z => z.ClientId == vm.ClientId).FirstOrDefault().ClientId == vm.ClientId);
            foreach (var item in query)
            {
                returnValue.Add(item.Name);
            }
            return returnValue;
        }

        private List<string> GetClientPictureFileNameList(Client vm)
        {
            List<string> returnValue = new List<string>();
            var ClientdataBase = new GenericDataAccess<Picture>(unitofWork);
            var query = ClientdataBase.QueryByCondition(x => x.ClientId == vm.ClientId).ToList();

            var ftpPath = WebConfigurationManager.AppSettings["FTPpath"];

            foreach (var item in query)
            {
                returnValue.Add("http://" + ftpPath + "/upload/Client/" + item.FileName);
            }

            return returnValue;
        }

        private List<string> GetStoreFileNameList(long storeid)
        {
            List<string> returnValue = new List<string>();
            var query = cocomaContext.Picture.Where(x => x.LocationId == storeid).ToList();
            var ftpPath = WebConfigurationManager.AppSettings["FTPpath"];

            foreach (var item in query)
            {
                returnValue.Add("http://" + ftpPath + "/upload/Device/" + item.FileName);
            }

            return returnValue;
        }

        /// <summary>
        /// 依照列表條件組合 Client List
        /// </summary>
        /// <param name="vm"></param>
        /// <param name="query"></param>
        /// <returns></returns>
        private static List<Client> CombineClientList(GetCooperationSiteViewModel vm, IQueryable<ClientCategory> query)
        {
            List<Client> clientList = new List<Client>();
            foreach (var item in query)
            {
                clientList.AddRange(item.Client.Where(GetQueryCondition(vm)));
            }

            return clientList;
        }

        /// <summary>
        /// 取得特約商列表條件 條件包含 Town, City (只顯示已啟用的特約商)
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        private static Func<Client, bool> GetQueryCondition(GetCooperationSiteViewModel vm)
        {
            return x => x.Town == (vm.Town == string.Empty ? x.Town : vm.Town)
                                && x.City == (vm.City == string.Empty ? x.City : vm.City)
                                && x.ClientType == GeneralConstType.GetClientTypeCode(ClientTypeName.SpecialStore)
                                && x.ClientStatusId == 0;
        }

        public Optional<ClientDetailViewModel> GetClientByClientId(long id)
        {
            return logger.TryCatch(() =>
            {
                var ClientdataBase = new GenericDataAccess<Client>(unitofWork);
                int ClientType = GeneralConstType.GetClientTypeCode(ClientTypeName.SpecialStore);
                int ClientStatusId = GeneralConstType.GetClientStatusCode(ClientStatusName.On);
                IQueryable<Client> query = ClientdataBase.QueryByCondition(x => x.ClientId == id && x.ClientType == ClientType && x.ClientStatusId == ClientStatusId);

                ClientDetailViewModel vm = config.ConvertModel<Client, ClientDetailViewModel>(query.FirstOrDefault());

                return Optional<ClientDetailViewModel>.Ok(vm);
            });
        }

        /// <summary>
        /// 給予商家的Id 取得 商家 的詳細資料 
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public Optional<ClientSettingViewModel> GetClientDetail(long clientId)
        {
            return logger.TryCatch(() =>
            {
                Client client = dataAccess.QueryByCondition(c => c.ClientId == clientId).Single();
                var settingVm = config.ConvertModel<Client, ClientSettingViewModel>(client);
                settingVm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(settingVm.CreateDateTime, timeZone); ;
                if (settingVm.UpdateDateTime != null)
                {
                    settingVm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(settingVm.UpdateDateTime.Value, timeZone);
                }
                var managerdatabase = new GenericDataAccess<Manager>(unitofWork);
                Manager manager = managerdatabase.QueryByCondition(x => x.Account == user.Account).Single();

                var managervm = AutoMapperInstance.ConvertModel<Manager, ManagerBusiness.ViewModels.DetailsViewModel>(manager);
                managervm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(managervm.CreateDateTime.Value, timeZone);
                if (managervm.UpdateDateTime != null)
                {
                    managervm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(managervm.UpdateDateTime.Value, timeZone);
                }
                settingVm.DetailsViewModel = managervm;

                if (client.ClientType == 2)
                {
                    settingVm.CategoryName = client.ClientCategory.FirstOrDefault().Name;

                    var PictureDataBase = new GenericDataAccess<Picture>(unitofWork);

                    IQueryable<Picture> query = PictureDataBase.QueryByCondition(x => x.ClientId == client.ClientId);

                    if (query != null)
                    {
                        settingVm.Photos = query.Select(m => new PrizeBusiness.ViewModel.Photo { Id = m.Id, FileName = m.FileName }).ToList();

                        foreach (var photo in settingVm.Photos)
                        {
                            var ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
                            var url = "http://" + ftpPath + "/upload/Client/" + photo.FileName;

                            photo.Src = url;
                        }
                    }
                }

                if (client.ClientType == 0)
                    settingVm.sharedRewardInfo = GetSharedRewardInfo();

                return Optional<ClientSettingViewModel>.Ok(settingVm);

            });
        }

        public Optional<ClientSharedRewardInfoViewModel> SharedRewardInfoUpdate()
        {
            return logger.TryCatch(() =>
            {
                ClientSharedRewardInfoViewModel vm = GetSharedRewardInfo();
                return Optional<ClientSharedRewardInfoViewModel>.Ok(vm);
            });
        }

        public Optional<string> SharedRewardInfoUpdate(ClientSharedRewardInfoViewModel vm)
        {
            return logger.Transaction(() =>
            {
                SharedRewardCommonInfodataBase = new GenericDataAccess<SharedRewardCommonInfo>(unitofWork);
                SharedRewardCommonInfo info = SharedRewardCommonInfodataBase.QueryByCondition(x => true).SingleOrDefault();
                if (user.Layer == 0)
                {
                    info.BankAccount = vm.BankAccount;
                    info.CompanyNo = vm.CompanyNo;
                    info.IDN = vm.IDN;
                    info.Name = vm.Name;
                    SharedRewardCommonInfodataBase.Update(info);
                    return Optional<string>.Ok("info has been updated");
                }
                return Optional<string>.Error("沒有權限");
            });
        }

        private ClientSharedRewardInfoViewModel GetSharedRewardInfo()
        {
            SharedRewardCommonInfodataBase = new GenericDataAccess<SharedRewardCommonInfo>(unitofWork);

            ClientSharedRewardInfoViewModel vm = new ClientSharedRewardInfoViewModel();
            var info = SharedRewardCommonInfodataBase.QueryByCondition(x => true).SingleOrDefault();
            if (info != null)
            {
                vm = AutoMapperInstance.ConvertModel<SharedRewardCommonInfo, ClientSharedRewardInfoViewModel>(info);
            }
            return vm;
        }

        private void SetPocketAmountVM(ClientSettingViewModel settingVm, IQueryable<ClientPocket> pockets)
        {
            ClientPocket sysPocket = pockets.Where(p => p.CurrencyId == (int)CurrencyType.SystemPoint).FirstOrDefault();
            settingVm.SystemPoint = sysPocket != null ? sysPocket.Amount : 0;

            ClientPocket purchasePocket = pockets.Where(p => p.CurrencyId == (int)CurrencyType.PurchasePoint).FirstOrDefault();
            settingVm.PurchasePoint = purchasePocket != null ? purchasePocket.Amount : 0;
        }

        public Optional<string> SetToken(string account, string pushtoken)
        {
            return logger.TryCatch(() =>
            {
                var managerDatabase = new GenericDataAccess<Manager>(unitofWork);
                Manager manager = managerDatabase.QueryByCondition(x => x.Account == account).SingleOrDefault();

                if (manager != null)
                {
                    manager.PushToken = pushtoken;
                    managerDatabase.Update(manager);

                    return Optional<string>.Ok("Success");
                }

                return Optional<string>.Error("查無此資料", 406);
            });
        }

        public Optional<List<CategoryViewModel>> GetAllCategoryType()
        {
            return logger.TryCatch(() =>
            {
                var ClientCategoryDataAccess = new GenericDataAccess<ClientCategory>(unitofWork);

                IQueryable<ClientCategory> query = ClientCategoryDataAccess.QueryByCondition(x => true).OrderBy(x => x.Id);

                List<CategoryViewModel> vms = AutoMapperInstance.ConvertModel<List<ClientCategory>, List<CategoryViewModel>>(query.ToList());

                return Optional<List<CategoryViewModel>>.Ok(vms);

            });
        }

        public Optional<string> GetClientAccountByClientId(long id)
        {
            return logger.TryCatch(() =>
            {
                var Client = dataAccess.QueryByCondition(x => x.ClientId == id).SingleOrDefault();
                if (Client != null)
                {
                    return Optional<string>.Ok(Client.Account);
                }
                return Optional<string>.Error("管理者不存在");
            });
        }


        public string GetClientEmailByClientId(long id)
        {
            var Client = dataAccess.QueryByCondition(x => x.ClientId == id).SingleOrDefault();
            return Client.Email;
        }

        /// <summary>
        /// 是否有上層經銷商（排除總部身分）
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public bool HasDealerClient(long clientId)
        {
            using (TransactionScope servant = new TransactionScope(TransactionScopeOption.Suppress))
            {
                var returnValue = false;
                int dealerClientType = GeneralConstType.GetClientTypeCode(ClientTypeName.Dealer);

                var client = dataAccess.QueryByCondition(x => x.ClientId == clientId).Single();

                int ParentClientCount = dataAccess.QueryByCondition(x => x.ClientId == client.ParentClientId && x.ClientType == dealerClientType).Count();

                if (ParentClientCount > 0)
                {
                    returnValue = true;
                }
                return returnValue;
            }
        }

        public long clientGetUpperLayerDealerClientId(long clientId)
        {
            using (TransactionScope servant = new TransactionScope(TransactionScopeOption.Suppress))
            {
                int specialStore = GeneralConstType.GetClientTypeCode(ClientTypeName.SpecialStore);

                var client = dataAccess.QueryByCondition(x => x.ClientId == clientId).Single();

                long returnValue = dataAccess.QueryByCondition(x => x.ClientId == client.ParentClientId && x.ClientType != specialStore).Single().ClientId;

                return returnValue;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public SharedRewardClient GetSharedRewardClient(long clientId)
        {
            using (TransactionScope servant = new TransactionScope(TransactionScopeOption.Suppress))
            {
                SharedRewardClient vm = null;
                var client = dataAccess.QueryByCondition(x => x.ClientId == clientId).SingleOrDefault();
                if (client != null)
                {
                    vm = new SharedRewardClient();
                    vm = AutoMapperInstance.ConvertModel<Client, SharedRewardClient>(client);
                    vm.OrderInfoList = new List<OrderInfos>();
                }
                return vm;
            }
        }

        /// <summary>
        /// 新增未存在分潤列表中的Client
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="clientList"></param>
        /// <returns></returns>
        public List<SharedRewardClient> AddSharedRewardClientList(long clientId, List<SharedRewardClient> clientList)
        {
            var client = clientList.Find(x => x.ClientId == clientId);
            var getClientResult = GetSharedRewardClient(clientId);
            if (client == null && getClientResult != null)
            {
                clientList.Add(getClientResult);
            }
            return clientList;
        }

        public Optional<MemoryStream> GetQRCode(string text)
        {
            var encrypt = HttpContext.Current.Server.UrlEncode(text);
            string PageSwitchURL = filePath + encrypt;
            Optional<MemoryStream> result = QRCodeGenerator.GetQRCodeImage(PageSwitchURL);
            return result;
        }

        public Optional<string> ChangeStatus(IndexViewModel vm, int status)
        {
            var query = dataAccess.QueryByCondition(x => x.ClientGUID == vm.ClientGUID).SingleOrDefault();

            query.ClientStatusId = status;
            query.Updator = user.Account;
            dataAccess.Update(query);

            return Optional<string>.Ok("status has been updated");
        }

        /// <summary>
        /// 驗證身分證/統編是否重複
        /// </summary>
        /// <param name="Title">身分證/統編</param>
        /// <returns></returns>
        public VOptional<bool> HasIDN(string idn)
        {
            var client = dataAccess.QueryByCondition(m => m.IDN == idn && m.ClientType == ClientTypeCode.Dealer).SingleOrDefault();
            bool result = (client == null ? true : false);

            return VOptional<bool>.Ok(result);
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
