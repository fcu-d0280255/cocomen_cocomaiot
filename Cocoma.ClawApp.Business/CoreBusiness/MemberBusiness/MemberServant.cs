using AutoMapper;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.Libary.Utility;
using Binodata.Web.Common.Services;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.ClawApp.Business.ViewModels;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Linq;
using Binodata.IoT.Library.DataResult;
using Cocoma.ClawApp.Business.Common;
using Cocoma.ClawApp.Business.Security;
using System.Collections.Generic;
using Binodata.IoT.Library.Format.DateFormat;
using Binodata.IoT.Library.Helper;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http;
using Binodata.IoT.Library.NetWork.Http.Common;
using System.Web.Configuration;
using Binodata.IoT.Library.NetWork.Http;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using Cocoma.ClawApp.Business.CoreBusiness.BingoManagementBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.CoinManagementBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness
{
    public class MemberServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<Client> dataAccess = null;
        private GenericDataAccess<Cocoma.Member.Entities.Member> memberDataAccess = null;
        private GenericDataAccess<VIPDepositTask> vipDepositTaskDataAccess = null;
        private GenericDataAccess<MemberPocket> MemberPocketDataAccess = null;
        private GenericDataAccess<CoinGameLog> coinGameLogDataAccess = null;
        private GenericDataAccess<CoinWeightValue> CoinWeightValueDataAccess = null;
        private GenericDataAccess<Prize> PrizeDataAccess = null;
        private GenericDataAccess<VirtualPrize> VirtualPrizeDataAccess = null;
        private GenericDataAccess<TestLog> testLogDataAccess = null;
        private GenericDataAccess<PrizeBundleInfo> prizeBundleInfoDataAccess = null;
        private GenericDataAccess<PrizeBundleRelationship> prizeBundleRelationshipDataAccess = null;
        private GenericDataAccess<RecycleRecordLog> recycleRecordLogDataAccess = null;
        private GenericDataAccess<Member.Entities.MascotProductLog> mascotProductLogDataAccess = null;
        private GenericDataAccess<MascotInteractLog> mascotInteractLogDataAccess = null;
        private GenericDataAccess<CommTask> commTaskDataAccess = null;
        private GenericDataAccess<PropStoreLog> propStoreLogDataAccess = null;
        private GenericDataAccess<MemberTransCoinLog> memberTransCoinLogDataAccess = null;
        private GenericDataAccess<ExchangeRecord> exchangeRecordDataAccess = null;


        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;

        private string picPath = WebConfigurationManager.AppSettings["FTPpath"];
        string path = null;

        private MapperConfiguration config;

        public MemberServant()
        {
            InitDataAccess();
            path = "http://" + picPath + "/upload/Prize/";
            InitMapperConfig();
        }
        public MemberServant(UserInfo userInfo)
        {
            InitDataAccess();
            path = "http://" + picPath + "/upload/Prize/";
            user = userInfo;
            InitMapperConfig();
        }
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<Client>(unitofWork);
            memberDataAccess = new GenericDataAccess<Member.Entities.Member>(unitofWork);
            MemberPocketDataAccess = new GenericDataAccess<MemberPocket>(unitofWork);
            coinGameLogDataAccess = new GenericDataAccess<CoinGameLog>(unitofWork);
            CoinWeightValueDataAccess = new GenericDataAccess<CoinWeightValue>(unitofWork);
            PrizeDataAccess = new GenericDataAccess<Prize>(unitofWork);
            VirtualPrizeDataAccess = new GenericDataAccess<VirtualPrize>(unitofWork);
            testLogDataAccess = new GenericDataAccess<TestLog>(unitofWork);
            vipDepositTaskDataAccess = new GenericDataAccess<VIPDepositTask>(unitofWork);
            prizeBundleInfoDataAccess = new GenericDataAccess<PrizeBundleInfo>(unitofWork);
            prizeBundleRelationshipDataAccess = new GenericDataAccess<PrizeBundleRelationship>(unitofWork);
            mascotProductLogDataAccess = new GenericDataAccess<Member.Entities.MascotProductLog>(unitofWork);
            mascotInteractLogDataAccess = new GenericDataAccess<MascotInteractLog>(unitofWork);
            recycleRecordLogDataAccess = new GenericDataAccess<RecycleRecordLog>(unitofWork);
            commTaskDataAccess = new GenericDataAccess<CommTask>(unitofWork);
            propStoreLogDataAccess = new GenericDataAccess<PropStoreLog>(unitofWork);
            memberTransCoinLogDataAccess = new GenericDataAccess<MemberTransCoinLog>(unitofWork);
        }


        private void InitMapperConfig()
        {
            config = new MapperConfiguration(cfg =>
            {

            });
        }

        public Optional<StoreQRCodeRespViewModel> GetStoreByQRCodeResult(StoreQRCodeViewModel value)
        {
            return logger.TryCatch(() =>
            {
                var QRcodeGuid = ConvertQRCodeToGuid(value.EnCode);
                Client store = GetStoreByGuid(QRcodeGuid);

                StoreQRCodeRespViewModel vm = new StoreQRCodeRespViewModel();

                int SceneType = GeneralConstType.GetDepositTypeId(DepositTypeName.Scene);

                vm.TypeId = SceneType;
                vm.Name = store.Name;
                vm.Abbreviation = store.ClientAliasesName;
                vm.Category = store.ClientCategory.FirstOrDefault().Name;
                vm.Ratio = 20;  //todo : 20 is hard code
                vm.StoreGUID = QRcodeGuid;

                return Optional<StoreQRCodeRespViewModel>.Ok(vm);

            });
        }


        public Optional<DepositTaskQRCodeRespViewModel> GetDepositTaskByQRCodeResult(StoreQRCodeViewModel value)
        {
            return logger.TryCatch(() =>
            {
                var QRcodeGuid = ConvertQRCodeToGuid(value.EnCode);
                DepositTask DepositTask = GetDepositTaskByGuid(QRcodeGuid);
                var storeGUID = DepositTask.StoreGUID;
                Client store = GetStoreByGuid(storeGUID);

                DepositTaskQRCodeRespViewModel vm = new DepositTaskQRCodeRespViewModel();

                int SystemType = GeneralConstType.GetDepositTypeId(DepositTypeName.System);

                vm.TypeId = SystemType;
                vm.Name = store.Name;
                vm.Abbreviation = store.ClientAliasesName;
                vm.Encode = EncodebyTaskGUID(DepositTask.TaskGUID.Value);
                vm.Deposit = DepositTask.Deposit;
                vm.CurrencyType = DepositTask.Currency.Type;

                var SpecialStoreType = GeneralConstType.GetClientTypeCode(ClientTypeName.SpecialStore);

                if (store.ClientType == SpecialStoreType)
                {
                    vm.Category = store.ClientCategory.FirstOrDefault().Name;
                }

                return Optional<DepositTaskQRCodeRespViewModel>.Ok(vm);

            });
        }

        public Optional<VirtualRecordQRCodeRespViewModel> GetVirtualRecordByQRCodeResult(StoreQRCodeViewModel value)
        {
            return logger.TryCatch(() =>
            {
                var QRcodeGuid = ConvertQRCodeToGuid(value.EnCode);
                VirtualExchangeRecord record = GetVirtualRecordByGuid(QRcodeGuid);
                var storeGUID = record.VirtualPrize.ClientGUID;
                Client store = GetStoreByGuid(storeGUID);

                VirtualRecordQRCodeRespViewModel vm = new VirtualRecordQRCodeRespViewModel();
                if (record.VirtualPrize.ShippingType == (int)ExchangeTypeName.SerialNumber)
                    vm.TypeId = 5;//虛擬票卷是序號功用
                else
                    vm.TypeId = 2;//兌換虛擬票券

                vm.Name = store.Name;
                vm.Abbreviation = store.ClientAliasesName;
                vm.Encode = EncodebyTaskGUID(record.GUID);
                vm.PrizeName = record.VirtualPrize.Name;
                vm.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(record.DueDateTime, "Taipei").ToYYYYMMDD();
                vm.Description = record.VirtualPrize.Description;
                vm.Bundle = PrizeBundleDetail(record.VirtualPrize.GUID);



                var SpecialStoreType = GeneralConstType.GetClientTypeCode(ClientTypeName.SpecialStore);

                if (store.ClientType == SpecialStoreType)
                {
                    vm.Category = store.ClientCategory.FirstOrDefault().Name;
                }

                return Optional<VirtualRecordQRCodeRespViewModel>.Ok(vm);

            });
        }

        private string EncodebyTaskGUID(Guid guid)
        {
            SymmetricEncryption servant = new SymmetricEncryption();

            string encode = servant.Encrypt(guid.ToString());

            return encode;
        }

        public Optional<object> DetermineQRCode(StoreQRCodeViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                Guid QRcodeGuid = ConvertQRCodeToGuid(vm.EnCode);
                int SceneType = GeneralConstType.GetDepositTypeId(DepositTypeName.Scene);
                int SystemType = GeneralConstType.GetDepositTypeId(DepositTypeName.System);

                DepositTask DepositTask = GetDepositTaskByGuid(QRcodeGuid);
                Client store = GetStoreByGuid(QRcodeGuid);
                VirtualExchangeRecord exchangeRecord = GetVirtualRecordByGuid(QRcodeGuid);

                if (store != null)
                {
                    var StoreResult = GetStoreByQRCodeResult(vm).Value;

                    return Optional<object>.Ok(StoreResult);
                }

                else if (DepositTask != null)
                {
                    var DepositTaskResult = GetDepositTaskByQRCodeResult(vm).Value;

                    return Optional<object>.Ok(DepositTaskResult);
                }

                else if (exchangeRecord != null)
                {
                    var DepositTaskResult = GetVirtualRecordByQRCodeResult(vm).Value;

                    return Optional<object>.Ok(DepositTaskResult);
                }

                return Optional<object>.Error("商店不存在", 401);

            });
        }

        public Optional<PreDepositSubRespViewModel> DetermineDepositQRCode(string phone, PreDepositSubViewModel vm)
        {
            return logger.Transaction(() =>
            {
                var isExist = CheckMemberExistByAccount(phone);
                if (isExist)
                {
                    var result = DetermineDepositTask(phone, vm);
                    return result;
                }
                return Optional<PreDepositSubRespViewModel>.Error("會員不存在", 405);
            });
        }

        private Optional<PreDepositSubRespViewModel> DetermineDepositTask(string phone, PreDepositSubViewModel vm)
        {
            var DepositTaskdataBase = new GenericDataAccess<DepositTask>(unitofWork);
            PreDepositSubRespViewModel vmRes = new PreDepositSubRespViewModel();

            Guid QRcodeGuid = ConvertQRCodeToGuid(vm.EnCode);
            DepositTask depositTask = GetDepositTaskByGuid(QRcodeGuid);
            //var isOverDue = CheckOverDueDateTime(depositTask.DueDateTime.Value);

            if (depositTask != null & depositTask.MemberAccount == null)
            {
                //if (isOverDue)
                //{
                UpdateMemberPocketByAccount(phone, depositTask);
                depositTask.MemberAccount = phone;
                depositTask.UpdateDateTime = DateTime.UtcNow;
                depositTask.StatusId = APPstatusTypeCode.Confirm;
                DepositTaskdataBase.Update(depositTask);

                using (ClientServant servant = new ClientServant())
                {
                    servant.AddDepositCheckLog(new DepositCheckVIewModel() { TaskId = depositTask.TaskId });
                }

                vmRes.Success = 1; //true
                return Optional<PreDepositSubRespViewModel>.Ok(vmRes);
                //}
                //return Optional<PreDepositSubRespViewModel>.Error("審核時間失效", 406);
            }
            return Optional<PreDepositSubRespViewModel>.Error("已被領取，無法重複獲得", 404);
        }

        private PrizeBundle PrizeBundleDetail(Guid prizeguid)
        {
            PrizeBundle result = new PrizeBundle();
            List<PrizeDetail> vm = new List<PrizeDetail>();
            var data = prizeBundleRelationshipDataAccess.QueryByCondition(x => x.PrizeGuid == prizeguid && x.Publish && x.IsMain).FirstOrDefault();
            if (data != null)
            {
                vm = data.PrizeBundleInfo.PrizeBundleRelationship.Where(x => x.Publish)
                    .Join(VirtualPrizeDataAccess.QueryByCondition(x => true), x => x.PrizeGuid, y => y.GUID, (x, y) => new PrizeDetail
                    {
                        Name = y.Name,
                        Title = y.Title,
                        Guid = y.GUID,
                        PicUrl = path + y.Picture.FirstOrDefault().FileName
                    }).ToList();
                result.BundleTitle = data.PrizeBundleInfo.Title;
                result.BundleName = data.PrizeBundleInfo.Name;
                result.BundleDesc = data.PrizeBundleInfo.Description;
            }

            result.Prize = vm;
            return result;
        }

        private void UpdateMemberPocketByAccount(string account, DepositTask depositTask)
        {
            var id = memberDataAccess.QueryByCondition(x => x.Account == account).Select(x => x.MemberId).Single();
            var memberPocket = MemberPocketDataAccess.QueryByCondition(x => x.MemberId == id && x.CurrencyId == depositTask.CurrencyId).Single();
            memberPocket.Member.MemberMarkDetail.DepositRecordRemind = true;
            memberPocket.Amount += depositTask.Deposit;
            memberPocket.UpdateDateTime = DateTime.UtcNow;
            MemberPocketDataAccess.Update(memberPocket);
        }

        private DepositTask GetDepositTaskByGuid(Guid QRcodeGuid)
        {
            var DepositTaskDataBase = new GenericDataAccess<DepositTask>(unitofWork);
            IQueryable<DepositTask> DepositTaskquery = DepositTaskDataBase.QueryByCondition(x => x.TaskGUID == QRcodeGuid);
            var DepositTask = DepositTaskquery.SingleOrDefault();
            return DepositTask;
        }

        private Client GetStoreByGuid(Guid QRcodeGuid)
        {
            var ClientdataBase = new GenericDataAccess<Client>(unitofWork);
            IQueryable<Client> Clientquery = ClientdataBase.QueryByCondition(m => m.ClientGUID == QRcodeGuid);
            var store = Clientquery.SingleOrDefault();
            return store;
        }

        private VirtualExchangeRecord GetVirtualRecordByGuid(Guid QRcodeGuid)
        {
            var VirtualExchangeRecordDataBase = new GenericDataAccess<VirtualExchangeRecord>(unitofWork);
            IQueryable<VirtualExchangeRecord> Recordquery = VirtualExchangeRecordDataBase.QueryByCondition(m => m.GUID == QRcodeGuid);
            var record = Recordquery.SingleOrDefault();
            return record;
        }

        public Guid ConvertQRCodeToGuid(string QRCode)
        {
            SymmetricEncryption servant = new SymmetricEncryption();

            var GetGUID = servant.Decrypt(QRCode);

            var GUIDConvert = Guid.Parse(GetGUID);

            return GUIDConvert;
        }


        public Optional<DepositSubRespViewModel> DepositSub(string account, DepositSubViewModel vms)
        {
            return logger.TryCatch(() =>
            {
                DepositSubRespViewModel vm = new DepositSubRespViewModel();

                vm.TaskId = DateTime.UtcNow.Ticks.ToString();
                vm.UpdateDateTime = DateTime.UtcNow.Regular();

                bool isExist = CheckMemberExistByAccount(account);

                if (isExist)
                {
                    DepositTask deposit = AddDepositTask(account, vms, vm.TaskId);

                    var managerdatabase = new GenericDataAccess<Manager>(unitofWork);
                    var appAccountType = GeneralConstType.GetAccountTypeCode(AccountTypeName.SpecialStoreAPP);
                    var managerList = managerdatabase.QueryByCondition(x => x.Client.ClientGUID == vms.StoreGuid).Where(x => x.AccountType == appAccountType).ToList();

                    PushNotification(account, vms, deposit, managerList);

                    return Optional<DepositSubRespViewModel>.Ok(vm);
                }
                return Optional<DepositSubRespViewModel>.Error("會員不存在", 405);

            });
        }

        private static void PushNotification(string account, DepositSubViewModel vms, DepositTask deposit, List<Manager> managerList)
        {
            Service.PushService servant = new Service.PushService();
            DepositSubPushViewModel vmp = new DepositSubPushViewModel();

            vmp.Account = account;
            vmp.Deposit = vms.Deposit;
            vmp.Income = vms.Income;
            vmp.Taskid = deposit.TaskId;
            vmp.UpdateTime = deposit.UpdateDateTime.Regular();
            vmp.Type = "Deposit";

            var title = "有新次數提交審核";
            var text = "待審核次數" + vms.Deposit;

            foreach (var item in managerList)
            {
                servant.SendPushNotification(item.PushToken, title, text, vmp);
            }
        }


        /// <summary>
        /// 檢查 會員是否存在
        /// </summary>
        /// <param name="account">帳號</param>
        /// <returns></returns>
        internal bool CheckMemberExistByAccount(string account)
        {
            Member.Entities.Member member = GetMemeberbyAccount(account);
            if (member != null)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 檢查此充值 是否超過截止時間
        /// </summary>
        /// <param name="dueDateTime">截止時間</param>
        /// <returns></returns>
        internal bool CheckOverDueDateTime(DateTime dueDateTime)
        {
            DateTime dateTimeNow = DateTime.UtcNow;
            var result = DateTime.Compare(dateTimeNow, dueDateTime);
            if (result <= 0)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 取得會員by account
        /// </summary>
        /// <param name="memberAccount"></param>
        /// <returns></returns>
        internal Member.Entities.Member GetMemeberbyAccount(string memberAccount)
        {
            var member = memberDataAccess.QueryByCondition(m => m.Account == memberAccount).SingleOrDefault();

            return member;
        }


        private DepositTask AddDepositTask(string account, DepositSubViewModel vms, string taskId)
        {
            var DepositTaskdataBase = new GenericDataAccess<DepositTask>(unitofWork);

            DepositTask deposit = GetDepositTask(account, vms, taskId);
            DepositTaskLog depositTaskLog = GetDepositTaskLog(deposit);

            deposit.DepositTaskLog.Add(depositTaskLog);
            DepositTaskdataBase.Add(deposit);

            return deposit;
        }

        private static DepositTask GetDepositTask(string account, DepositSubViewModel vms, string taskId)
        {
            int SceneType = GeneralConstType.GetDepositTypeId(DepositTypeName.Scene);

            DepositTask deposit = new DepositTask();

            deposit.TaskId = taskId;
            deposit.TaskGUID = Guid.NewGuid();
            deposit.DepositTypeId = SceneType;
            deposit.MemberAccount = account;
            deposit.StoreGUID = vms.StoreGuid;
            deposit.StatusId = GeneralConstType.GetAPPStatusTypeCode(APPstatusTypeName.Review);
            deposit.CreateDateTime = DateTime.UtcNow;
            deposit.UpdateDateTime = DateTime.UtcNow;
            deposit.CurrencyId = (int)CurrencyType.PurchasePoint;
            deposit.Income = vms.Income;
            deposit.Deposit = vms.Income / 20;  //todo: 20 is hard code

            int DueTime = GeneralConstType.GetIniTableAmount(IniTableMemo.SceneDepositDueTime);
            deposit.DueDateTime = DateTime.UtcNow.AddMinutes(DueTime);

            return deposit;
        }

        private static DepositTaskLog GetDepositTaskLog(DepositTask deposit)
        {
            DepositTaskLog depositTaskLog = new DepositTaskLog();

            depositTaskLog.LogId = TickIdCreator.CreateLogId();
            depositTaskLog.StatusId = deposit.StatusId;
            depositTaskLog.CreateDateTime = DateTime.UtcNow;
            return depositTaskLog;
        }


        public Optional<DepositSubRespViewModel> HasClientGUID(string account, DepositSubViewModel vms)
        {
            return logger.TryCatch<DepositSubRespViewModel>(() =>
            {
                var ClientdataBase = new GenericDataAccess<Client>(unitofWork);
                IQueryable<Client> query = ClientdataBase.QueryByCondition(m => m.ClientGUID == vms.StoreGuid);

                var store = query.SingleOrDefault();

                if (store != null)
                {
                    var result = DepositSub(account, vms);
                    return Optional<DepositSubRespViewModel>.Ok(result.Value);
                }
                return Optional<DepositSubRespViewModel>.Error("商店QRCode不存在", 401);
            });
        }


        public Optional<DepositDelRespViewModel> HasDepositRecord(DepositDelViewModel vms)
        {
            return logger.TryCatch(() =>
            {
                var DepositTaskdataBase = new GenericDataAccess<DepositTask>(unitofWork);
                IQueryable<DepositTask> query = DepositTaskdataBase.QueryByCondition(x => x.TaskId == vms.TaskId);

                var DepositRecord = query.SingleOrDefault();
                var APPstasusIsReview = GeneralConstType.GetAPPStatusTypeCode(APPstatusTypeName.Review);

                if (DepositRecord != null && DepositRecord.StatusId == APPstasusIsReview)
                {
                    var result = DepositDel(vms);
                    return Optional<DepositDelRespViewModel>.Ok(result);
                }

                return Optional<DepositDelRespViewModel>.Error("查無此交易紀錄,交易取消失敗", 402);
            });

        }



        public DepositDelRespViewModel DepositDel(DepositDelViewModel vms)
        {
            DepositDelRespViewModel vm = new DepositDelRespViewModel();

            UpdateDepositTask(vms);
            AddDepositTaskLogDel(vms);

            vm.Success = 1;

            return vm;
        }

        private void AddDepositTaskLogDel(DepositDelViewModel vms)
        {
            var DepositTaskLogdataBase = new GenericDataAccess<DepositTaskLog>(unitofWork);

            DepositTaskLog depositTaskLog = new DepositTaskLog();

            depositTaskLog.LogId = DateTime.UtcNow.Ticks.ToString();
            depositTaskLog.TaskId = vms.TaskId;
            depositTaskLog.StatusId = GeneralConstType.GetAPPStatusTypeCode(APPstatusTypeName.Cancel);
            depositTaskLog.CreateDateTime = DateTime.UtcNow;

            DepositTaskLogdataBase.Add(depositTaskLog);
        }


        private void UpdateDepositTask(DepositDelViewModel vms)
        {
            var DepositTaskdataBase = new GenericDataAccess<DepositTask>(unitofWork);
            IQueryable<DepositTask> query = DepositTaskdataBase.QueryByCondition(x => x.TaskId == vms.TaskId);

            var GetDeposit = query.Single();
            GetDeposit.StatusId = GeneralConstType.GetAPPStatusTypeCode(APPstatusTypeName.Cancel);
            GetDeposit.UpdateDateTime = DateTime.UtcNow;

            DepositTaskdataBase.Update(GetDeposit);
        }

        public Optional<string> AddAddress(string account, MemberCreateAddressViewModel value)
        {
            return logger.TryCatch(() =>
            {
                MemberAddress memberAddress = AutoMapperInstance.ConvertModel<MemberCreateAddressViewModel, MemberAddress>(value);

                var MemberAddressdataBase = new GenericDataAccess<MemberAddress>(unitofWork);

                Member.Entities.Member member = memberDataAccess.QueryByCondition(x => x.Account == account).Single();

                memberAddress.MemberId = member.MemberId;

                MemberAddressdataBase.Add(memberAddress);

                return Optional<string>.Ok("Success");
            });
        }

        public Optional<List<MemberAddressListViewModel>> GetListAddress(string account)
        {
            return logger.TryCatch(() =>
            {
                var MemberAddressdataBase = new GenericDataAccess<MemberAddress>(unitofWork);

                Member.Entities.Member member = memberDataAccess.QueryByCondition(x => x.Account == account).Single();

                IQueryable<MemberAddress> query = MemberAddressdataBase.QueryByCondition(x => x.MemberId == member.MemberId);

                MemberAddressListViewModel defaultAddress = new MemberAddressListViewModel() { Id = 1, ContactName = "", ContactPhone = "", ContactAddress = "臺中市西屯區漢口路一段2-6號2樓", PostalCode = "407" };

                List<MemberAddressListViewModel> vm = new List<MemberAddressListViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertModel<List<MemberAddress>, List<MemberAddressListViewModel>>(query.ToList());
                }

                ///vm.Add(defaultAddress);

                return Optional<List<MemberAddressListViewModel>>.Ok(vm);
            });
        }

        public Optional<string> UpdateAddress(string account, MemberUpdateAddressViewModel request)
        {
            return logger.Transaction(() =>
            {
                var member = memberDataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault();
                if(member != null)
                {
                    var data = member.MemberAddress.Where(x => x.Id == request.Id).FirstOrDefault();
                    if(data != null)
                    {
                        data.PostalCode = request.PostalCode;
                        data.ContactAddress = request.ContactAddress;
                        data.ContactName = request.ContactName;
                        data.ContactPhone = request.ContactPhone;
                        data.UpdateDateTime = DateTime.UtcNow;
                        memberDataAccess.Update(member);
                        return Optional<string>.Ok("Success!");
                    }
                    return Optional<string>.Error("無此紀錄!");
                }
                return Optional<string>.Error("無此會員!");
                
            });
        }

        public Optional<string> DelAddress(string account, long id)
        {
            return logger.TryCatch(() =>
            {
                var MemberAddressdataBase = new GenericDataAccess<MemberAddress>(unitofWork);

                Member.Entities.Member member = memberDataAccess.QueryByCondition(x => x.Account == account).Single();

                MemberAddress memberAddress = MemberAddressdataBase.QueryByCondition(x => x.Id == id).Where(x => x.MemberId == member.MemberId).SingleOrDefault();

                if (memberAddress != null)
                {
                    MemberAddressdataBase.Delete(memberAddress);

                    return Optional<string>.Ok("Success");
                }

                return Optional<string>.Error("查無此資料", 406);
            });
        }

        public Optional<PostDepositViewModel> PostDeposit(string account, string timeZone, GetPageViewModel gpvm)
        {
            return logger.TryCatch(() =>
            {
                PostDepositViewModel vm = new PostDepositViewModel();
                List<MemberPoc> list = new List<MemberPoc>();

                var purchaseAmount = (int)CurrencyType.PurchasePoint;
                var systemAmount = (int)CurrencyType.SystemPoint;
                var storePointAmount = (int)CurrencyType.StorePoint;
                var coinAmount = (int)CurrencyType.CoinPoint;

                var nowdate = TimeZoneFactory.GetTimeZoneNow("Taipei");
                var task = vipDepositTaskDataAccess.QueryByCondition(t => t.Account == account
                && t.AvailableDateTime.Year == nowdate.Year
                && t.AvailableDateTime.Month == nowdate.Month
                && t.AvailableDateTime.Day == nowdate.Day).FirstOrDefault();
                if (task != null)
                {
                    vm.SystemDepositUpper = task.Deposit;
                }
                else
                {
                    var initTableDataBase = new GenericDataAccess<IniTable>(unitofWork);
                    var GetIniTableAmount = GeneralConstType.GetIniTableAmount(IniTableMemo.MemberSystemDailyAmountInit);
                    vm.SystemDepositUpper = GetIniTableAmount;
                }

                vm.TotalDeposit = GetPocketCurrencyAmount(account, purchaseAmount) + GetPocketCurrencyAmount(account, systemAmount) + GetPocketCurrencyAmount(account, storePointAmount);
                vm.SystemDeposit = GetPocketCurrencyAmount(account, systemAmount);
                vm.ConsuDeposit = GetPocketCurrencyAmount(account, purchaseAmount);
                vm.CoinAmount = GetPocketCurrencyAmount(account, coinAmount);

                var depositTaskDataBase = new GenericDataAccess<DepositTask>(unitofWork);
                var confirmStatus = GeneralConstType.GetAPPStatusTypeCode(APPstatusTypeName.Confirm);

                int currentpage = 1;
                int totalnumber = depositTaskDataBase.QueryByCondition(x => x.MemberAccount == account).Where(x => x.StatusId == confirmStatus).Count();
                vm.TotalNumber = totalnumber;
                vm.TotalPage = totalnumber / gpvm.PageSize <= 1 ? 1 : (totalnumber % gpvm.PageSize) == 0 ? (totalnumber / gpvm.PageSize) : (totalnumber / gpvm.PageSize) + 1;
                if (gpvm.CurrentPage > vm.TotalPage)
                    currentpage = vm.TotalPage;
                else if (gpvm.CurrentPage < 1)
                    currentpage = 1;
                else
                    currentpage = gpvm.CurrentPage;

                var member = memberDataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault();
                member.MemberMarkDetail.DepositRecordRemind = false;
                memberDataAccess.Update(member);

                var depositlog = depositTaskDataBase.QueryByCondition(x => x.MemberAccount == account && x.StatusId == confirmStatus && (x.CurrencyId == 2 || x.CurrencyId == 4)).Select(x => new MemberPoc
                {
                    Source = x.CurrencyId == 2 ? "QRcode贈送" : "購買獲得",
                    TotalDeposit = x.Deposit,
                    DateTime = x.UpdateDateTime
                }).ToList();

                var dailylog = member.MemberPocket.FirstOrDefault(x => x.CurrencyId == (int)CurrencyType.SystemPoint)
                .DailyFreeDeposit.Select(x => new MemberPoc
                {
                    Source = "每日禮包",
                    TotalDeposit = (int)x.Amount,
                    DateTime = (DateTime)x.CreateDateTime
                }).ToList();

                var recyclelog = recycleRecordLogDataAccess.QueryByCondition(x => x.Account == account && x.RecycleDeposit > 0).Select(x => new MemberPoc
                {
                    Source = "系統購回",
                    TotalDeposit = (int)x.RecycleDeposit,
                    DateTime = (DateTime)x.CreateDateTime
                }).ToList();

                var mascotlog = mascotInteractLogDataAccess.QueryByCondition(x => x.MemberAccount == account && x.GiftType == 1 && x.GiftAmount > 0).Select(x => new MemberPoc
                {
                    Source = "小怪獸遊戲",
                    TotalDeposit = (int)x.GiftAmount,
                    DateTime = x.CreatedDate
                }).ToList();

                var viplog = vipDepositTaskDataAccess.QueryByCondition(x => x.Account == account && x.Status == true).Select(x => new MemberPoc
                {
                    Source = "VIP專屬",
                    TotalDeposit = x.Deposit,
                    DateTime = x.UpdateDateTime
                }).ToList();

                var drawcardlog = commTaskDataAccess.QueryByCondition(x => x.MemberAccount == account && x.Status == 1)
                .GroupBy(x => x.CreateDateTime)
                .Select(x => new MemberPoc
                {
                    Source = "每日抽",
                    TotalDeposit = 0-x.Count(),
                    DateTime = x.Key
                }).ToList();

                var mascotcostlog = mascotInteractLogDataAccess.QueryByCondition(x => x.MemberAccount == account && x.ItemType == 1).Select(x => new MemberPoc
                {
                    Source = "小怪獸遊戲",
                    TotalDeposit = -1,
                    DateTime = x.CreatedDate
                }).ToList();

                var propstorelog = propStoreLogDataAccess.QueryByCondition(x => x.MemberAccount == account).Select(x => new MemberPoc
                {
                    Source = "購買商城道具",
                    TotalDeposit = 0-x.TotalCurrency,
                    DateTime = x.CreatedDate
                }).ToList();

                list = depositlog.Concat(dailylog).Concat(recyclelog).Concat(mascotlog).Concat(viplog)
                .Concat(drawcardlog).Concat(mascotcostlog).Concat(propstorelog)
                .OrderByDescending(x => x.DateTime).Skip((currentpage - 1) * gpvm.PageSize).Take(gpvm.PageSize).ToList();
                vm.MemberPoc = list;

                return Optional<PostDepositViewModel>.Ok(vm);
            });
        }

        public Optional<PostCostDepositViewModel> PostCostDeposit(string account, string timeZone, GetPageViewModel gpvm)
        {
            return logger.TryCatch(() =>
            {
                PostCostDepositViewModel vm = new PostCostDepositViewModel();
                List<MemberPoc> list = new List<MemberPoc>();

                var purchaseAmount = (int)CurrencyType.PurchasePoint;
                var systemAmount = (int)CurrencyType.SystemPoint;
                var storePointAmount = (int)CurrencyType.StorePoint;

                var nowdate = TimeZoneFactory.GetTimeZoneNow("Taipei");
                var task = vipDepositTaskDataAccess.QueryByCondition(t => t.Account == account
                && t.AvailableDateTime.Year == nowdate.Year
                && t.AvailableDateTime.Month == nowdate.Month
                && t.AvailableDateTime.Day == nowdate.Day).FirstOrDefault();
                if (task != null)
                {
                    vm.SystemDepositUpper = task.Deposit;
                }
                else
                {
                    var initTableDataBase = new GenericDataAccess<IniTable>(unitofWork);
                    var GetIniTableAmount = GeneralConstType.GetIniTableAmount(IniTableMemo.MemberSystemDailyAmountInit);
                    vm.SystemDepositUpper = GetIniTableAmount;
                }

                vm.TotalDeposit = GetPocketCurrencyAmount(account, purchaseAmount) + GetPocketCurrencyAmount(account, systemAmount) + GetPocketCurrencyAmount(account, storePointAmount);
                vm.SystemDeposit = GetPocketCurrencyAmount(account, systemAmount);
                vm.ConsuDeposit = GetPocketCurrencyAmount(account, purchaseAmount);

                var depositTaskDataBase = new GenericDataAccess<DepositTask>(unitofWork);
                var confirmStatus = GeneralConstType.GetAPPStatusTypeCode(APPstatusTypeName.Confirm);

                int currentpage = 1;
                int totalnumber = depositTaskDataBase.QueryByCondition(x => x.MemberAccount == account).Where(x => x.StatusId == confirmStatus).Count();
                vm.TotalNumber = totalnumber;
                vm.TotalPage = totalnumber / gpvm.PageSize <= 1 ? 1 : (totalnumber % gpvm.PageSize) == 0 ? (totalnumber / gpvm.PageSize) : (totalnumber / gpvm.PageSize) + 1;
                if (gpvm.CurrentPage > vm.TotalPage)
                    currentpage = vm.TotalPage;
                else if (gpvm.CurrentPage < 1)
                    currentpage = 1;
                else
                    currentpage = gpvm.CurrentPage;

                var member = memberDataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault();
                member.MemberMarkDetail.DepositRecordRemind = false;
                memberDataAccess.Update(member);

                var tempa = commTaskDataAccess.QueryByCondition(x => x.MemberAccount == account && x.Status == 1)
                .GroupBy(x => x.CreateDateTime)
                .Select(x => new MemberPoc
                {
                    Source = "每日抽",
                    TotalDeposit = x.Count(),
                    DateTime = x.Key
                }).ToList();

                var tempb = mascotInteractLogDataAccess.QueryByCondition(x => x.MemberAccount == account && x.ItemType == 1).Select(x => new MemberPoc
                {
                    Source = "小怪獸遊戲",
                    TotalDeposit = 1,
                    DateTime = x.CreatedDate
                }).ToList();

                var tempc = propStoreLogDataAccess.QueryByCondition(x => x.MemberAccount == account).Select(x => new MemberPoc
                {
                    Source = "購買商城道具",
                    TotalDeposit = x.TotalCurrency,
                    DateTime = x.CreatedDate
                }).ToList();

                list = tempa.Concat(tempb).Concat(tempc).OrderByDescending(x => x.DateTime).Skip((currentpage - 1) * gpvm.PageSize).Take(gpvm.PageSize).ToList();
                vm.MemberPoc = list;

                return Optional<PostCostDepositViewModel>.Ok(vm);
            });
        }

        public Optional<PostCoinViewModel> PostCoin(string account, GetPageViewModel gpvm)
        {
            return logger.Transaction(() =>
            {
                PostCoinViewModel vm = new PostCoinViewModel();
                List<MemberPoc> logs = new List<MemberPoc>();

                var depositTaskDataBase = new GenericDataAccess<DepositTask>(unitofWork);
                var confirmStatus = GeneralConstType.GetAPPStatusTypeCode(APPstatusTypeName.Confirm);

                int cointype = (int)CurrencyType.CoinPoint;

                var member = memberDataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault();
                var pocket = member.MemberPocket.FirstOrDefault(x => x.CurrencyId == cointype);
                var deposit = member.MemberPocket.Where(x => x.CurrencyId != cointype);
                member.MemberMarkDetail.DepositRecordRemind = false;
                memberDataAccess.Update(member);

                var coingamelog = coinGameLogDataAccess.QueryByCondition(x => x.Account == account)
                .Select(x => new MemberPoc
                {
                    TotalDeposit = -1,
                    Source = "轉轉樂消耗",
                    DateTime = (DateTime)x.CreateDateTime
                });

                var feedmascotcostlog = mascotInteractLogDataAccess.QueryByCondition(x => x.ItemType == 3 && x.MemberAccount == account)
                .Select(x => new MemberPoc
                {
                    TotalDeposit = -1,
                    Source = "小怪獸餵食",
                    DateTime = x.CreatedDate
                });

                var transcoincostlog = memberTransCoinLogDataAccess.QueryByCondition(x => x.GiverAccount == account)
                .Select(x => new MemberPoc
                {
                    TotalDeposit = 0-x.Amount,
                    Source = "贈與晶幣",
                    DateTime = (DateTime)x.CreateDateTime
                });
                
                var qrcodelog = depositTaskDataBase.QueryByCondition(x => x.MemberAccount == account && x.StatusId == confirmStatus && x.CurrencyId == 3).Select(x => new MemberPoc
                {
                    Source = "QRcode贈送",
                    TotalDeposit = x.Deposit,
                    DateTime = x.UpdateDateTime
                }).ToList();

                var feedmascotlog = mascotInteractLogDataAccess.QueryByCondition(x => x.GiftType == 3 && x.MemberAccount == account)
                .Select(x => new MemberPoc
                {
                    TotalDeposit = x.GiftAmount,
                    Source = "小怪獸吐出",
                    DateTime = x.CreatedDate
                });

                var recyclelog = recycleRecordLogDataAccess.QueryByCondition(x => x.Account == account
                && (x.RecycleStatus == (int)RecycleCurrencyStatusEnum.Coin || x.RecycleStatus == (int)RecycleCurrencyStatusEnum.Both)
                && x.RecycleCoin > 0)
                .Select(x => new MemberPoc
                {
                    TotalDeposit = (int)x.RecycleCoin,
                    Source = "回購獲得",
                    DateTime = (DateTime)x.CreateDateTime
                });

                var transcoinlog = memberTransCoinLogDataAccess.QueryByCondition(x => x.GainerAccount == account)
                .Select(x => new MemberPoc
                {
                    TotalDeposit = x.Amount,
                    Source = "轉移獲得晶幣",
                    DateTime = (DateTime)x.CreateDateTime
                });

                logs = logs.Concat(coingamelog).Concat(feedmascotcostlog).Concat(transcoincostlog)
                .Concat(qrcodelog).Concat(feedmascotlog).Concat(recyclelog).Concat(transcoinlog)
                .OrderByDescending(x => x.DateTime).ToList();
                
                int currentpage = 1;
                int totalnumber = logs.Count();
                vm.TotalNumber = totalnumber;
                vm.TotalPage = totalnumber / gpvm.PageSize <= 1 ? 1 : (totalnumber % gpvm.PageSize) == 0 ? (totalnumber / gpvm.PageSize) : (totalnumber / gpvm.PageSize) + 1;

                if (gpvm.CurrentPage > vm.TotalPage)
                    currentpage = vm.TotalPage;
                else if (gpvm.CurrentPage < 1)
                    currentpage = 1;
                else
                    currentpage = gpvm.CurrentPage;

                vm.TotalCoin = pocket.Amount;
                vm.TotalDeposit = deposit.Sum(x => x.Amount);
                vm.Record = logs.Skip((currentpage - 1) * gpvm.PageSize).Take(gpvm.PageSize).ToList();

                return Optional<PostCoinViewModel>.Ok(vm);
            });
        }

        public Optional<GetDepositViewModel> GetDeposit(string account, string timeZone)
        {
            return logger.TryCatch(() =>
            {
                GetDepositViewModel vm = new GetDepositViewModel();

                var purchaseAmount = (int)CurrencyType.PurchasePoint;
                var systemAmount = (int)CurrencyType.SystemPoint;
                var storePointAmount = (int)CurrencyType.StorePoint;

                var initTableDataBase = new GenericDataAccess<IniTable>(unitofWork);
                var GetIniTableAmount = GeneralConstType.GetIniTableAmount(IniTableMemo.MemberSystemDailyAmountInit);

                vm.TotalDeposit = GetPocketCurrencyAmount(account, purchaseAmount) + GetPocketCurrencyAmount(account, systemAmount) + GetPocketCurrencyAmount(account, storePointAmount);
                vm.SystemDeposit = GetPocketCurrencyAmount(account, systemAmount);
                vm.SystemDepositUpper = GetIniTableAmount;
                vm.ConsuDeposit = GetPocketCurrencyAmount(account, purchaseAmount);

                var depositTaskDataBase = new GenericDataAccess<DepositTask>(unitofWork);
                var confirmStatus = GeneralConstType.GetAPPStatusTypeCode(APPstatusTypeName.Confirm);

                IQueryable<DepositTask> depositQuery = depositTaskDataBase.QueryByCondition(x => x.MemberAccount == account).Where(x => x.StatusId == confirmStatus).OrderByDescending(x => x.UpdateDateTime).Take(20);
                if (depositQuery.Count() != 0)
                {
                    var vmpoc = AutoMapperInstance.ConvertList<DepositTask, MemberPoc>(depositQuery,
                    (dbm, vms) =>
                    {
                        var storeGuid = dbm.StoreGUID;
                        Client client = dataAccess.QueryByCondition(x => x.ClientGUID == storeGuid).Single();

                        vms.Source = client.Name;
                        vms.TotalDeposit = dbm.Deposit;
                        //vms.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.UpdateDateTime, timeZone).Regular();
                    });
                    vm.MemberPoc = vmpoc;
                }
                return Optional<GetDepositViewModel>.Ok(vm);
            });
        }

        private int GetPocketCurrencyAmount(string account, int currencyid)
        {
            IQueryable<MemberPocket> memberpocketQuery = MemberPocketDataAccess.QueryByCondition(x => x.Member.Account == account).Where(x => x.CurrencyId == currencyid);

            //var PocketAmount = memberpocketQuery.Single().Amount;
            var PocketAmount = memberpocketQuery.Select(x => x.Amount).FirstOrDefault();

            return PocketAmount;
        }

        public Optional<string> SetToken(string phone, string pushtoken)
        {
            return logger.TryCatch(() =>
            {
                Cocoma.Member.Entities.Member memberdata = memberDataAccess.QueryByCondition(x => x.Account == phone).SingleOrDefault();

                if (memberdata != null)
                {
                    memberdata.PushToken = pushtoken;
                    memberDataAccess.Update(memberdata);

                    return Optional<string>.Ok("Success");
                }

                return Optional<string>.Error("查無此資料", 406);
            });
        }

        public Optional<MemberCoinPocketViewModel> GetMemberPocketCoin(string phone)
        {
            return logger.TryCatch(() =>
            {
                MemberCoinPocketViewModel vm = new MemberCoinPocketViewModel();

                MemberPocket member = GetMemberCoinData(phone);

                vm.Coin = member.Amount;

                return Optional<MemberCoinPocketViewModel>.Ok(vm);
            });
        }

        private MemberPocket GetMemberCoinData(string phone)
        {
            var CoinType = (int)CurrencyType.CoinPoint;
            var member = MemberPocketDataAccess.QueryByCondition(x => x.Member.Account == phone).Where(x => x.CurrencyId == CoinType).Single();

            return member;
        }

        public Optional<MemberCoinExchangeViewModel> CoinExchange(string phone)
        {
            return logger.TryCatch(() =>
            {
                MemberCoinExchangeViewModel vm = new MemberCoinExchangeViewModel();

                MemberPocket member = GetMemberCoinData(phone);

                List<CoinWeightValue> coinWeightValue = CoinWeightValueDataAccess.QueryByCondition(x => true).ToList();

                coinWeightValue = ConfirmQuantity(coinWeightValue); //確認獎品數量是否足夠與虛擬票券是否過期

                var CoinPrize = GetPrizeIdByCoinWeightRandom(coinWeightValue);

                if (member.Amount > 0)
                {
                    vm = GetCoinResult(CoinPrize, member, phone);

                    if (vm == null)
                        return Optional<MemberCoinExchangeViewModel>.Error("虛擬兌換券已到期", 414);

                    return Optional<MemberCoinExchangeViewModel>.Ok(vm);
                }

                //TODO
                return Optional<MemberCoinExchangeViewModel>.Error("晶幣不足", 408);
            });
        }

        private List<CoinWeightValue> ConfirmQuantity(List<CoinWeightValue> prizeList)
        {
            List<CoinWeightValue> result = new List<CoinWeightValue>();
            result.AddRange(GetEntityPrize(prizeList));
            result.AddRange(GetVirtualPrize(prizeList));
            return result;
        }

        private List<CoinWeightValue> GetEntityPrize(List<CoinWeightValue> prizeList)
        {
            var entityPrize = prizeList.Where(x => x.AttributeId == (int)PrizeAttributeName.Entity);

            var entityprizes = PrizeDataAccess.QueryByCondition(x => x.Publish == true && x.Inventory > 0);

            var entityList = from c in entityPrize
                             join s in entityprizes on c.PrizeId equals s.Id
                             select c;

            return entityList.ToList();
        }

        private List<CoinWeightValue> GetVirtualPrize(List<CoinWeightValue> prizeList)
        {
            var virtualPrize = prizeList.Where(x => x.AttributeId == (int)PrizeAttributeName.Virtual);

            var virtualprizes = VirtualPrizeDataAccess.QueryByCondition(x => x.Publish == true && x.DueDateTime.Value.CompareTo(DateTime.UtcNow) > 0 && x.Inventory > 0);

            var virtualList = from c in virtualPrize
                              join s in virtualprizes on c.PrizeId equals s.Id
                              select c;

            return virtualList.ToList();
        }

        private MemberCoinExchangeViewModel GetCoinResult(MemberCoinWeightViewModel coinPrize, MemberPocket member, string phone)
        {
            MemberCoinExchangeViewModel vm = new MemberCoinExchangeViewModel();

            var prizeData = GetPrize(coinPrize.PrizeId, coinPrize.AttributeId);

            if (prizeData.Guid == Guid.Empty)
                return null;

            vm.PrizeGuid = prizeData.Guid;
            vm.AttributeId = coinPrize.AttributeId;
            vm.IsVirtual = Convert.ToInt32(coinPrize.AttributeId == 1);
            member.Amount -= 1;
            vm.Coin = member.Amount;

            if (prizeData.IsBig)
            {
                var ExchangeGuid = Guid.NewGuid();
                vm.AwardRecordGuid = ExchangeGuid;
                member.Member.MemberMarkDetail.PrizeBagRemind = true;

                AddExchange(phone, coinPrize.PrizeId, vm);

                UpdatePrizeInventory(prizeData.Guid, coinPrize.AttributeId);
            }

            coinGameLogDataAccess.Add(new CoinGameLog
            {
                Account = phone,
                PrizeName = prizeData.PrizeName,
                IsBig = prizeData.IsBig,
                CoinPacket = member.Amount,
                CreateDateTime = DateTime.UtcNow,
                AwardRecordGuid = vm.AwardRecordGuid
            });

            MemberPocketDataAccess.Update(member);
            return vm;
        }

        /// <summary>
        /// 更新獎品數量
        /// </summary>
        /// <param name="guid"></param>
        /// <param name="attributeId"></param>
        private void UpdatePrizeInventory(Guid guid, int attributeId)
        {
            if (attributeId == (int)PrizeAttributeName.Entity)
            {
                Prize prize = PrizeDataAccess.QueryByCondition(x => x.GUID == guid).First();
                prize.Inventory -= 1;
                prize.UpdateDateTime = DateTime.UtcNow;
                PrizeDataAccess.Update(prize);
            }
            if (attributeId == (int)PrizeAttributeName.Virtual) //虛擬
            {
                VirtualPrize prize = VirtualPrizeDataAccess.QueryByCondition(x => x.GUID == guid).First();
                prize.Inventory -= 1;
                prize.UpdateDateTime = DateTime.UtcNow;
                VirtualPrizeDataAccess.Update(prize);
            }
        }

        private MemberCoinPrizeDataViewModel GetPrize(long prizeId, int attributeId)
        {
            MemberCoinPrizeDataViewModel vm = new MemberCoinPrizeDataViewModel();

            if (attributeId == (int)PrizeAttributeName.Entity)
            {
                Prize prize = PrizeDataAccess.QueryByCondition(x => x.Id == prizeId).First();
                vm.Guid = prize.GUID;
                vm.AttributeId = prize.AttributeId;
                vm.IsBig = prize.IsBig;
                vm.PrizeName = prize.Name;
            }

            if (attributeId == (int)PrizeAttributeName.Virtual) //虛擬
            {
                VirtualPrize prize = VirtualPrizeDataAccess.QueryByCondition(x => x.Id == prizeId && x.DueDateTime.Value.CompareTo(DateTime.UtcNow) > 0 && x.Inventory > 0).SingleOrDefault();
                if (prize != null)
                {
                    vm.Guid = prize.GUID;
                    vm.AttributeId = prize.AttributeId;
                    vm.IsBig = prize.IsBig;
                    vm.PrizeName = prize.Name;
                }
            }
            return vm;
        }

        private MemberCoinWeightViewModel GetPrizeIdByCoinWeightRandom(List<CoinWeightValue> coinWeightValue)
        {
            //初始化模擬權重數據
            List<MemberCoinWeightViewModel> list = new List<MemberCoinWeightViewModel>();
            foreach (var coin in coinWeightValue)
            {
                list.Add(new MemberCoinWeightViewModel { PrizeId = coin.PrizeId, AttributeId = coin.AttributeId, Weight = coin.Value });
            }

            //根據權重隨機取指定記錄條數
            MemberCoinWeightViewModel newList = RandomHelper.GetRandomObject<MemberCoinWeightViewModel>(list);

            return newList;
        }

        private void AddExchange(string phone, long prizeId, MemberCoinExchangeViewModel vm)
        {
            if (vm.AttributeId == (int)PrizeAttributeName.Entity)
                AddExchangeRecord(phone, prizeId, vm);

            if (vm.AttributeId == (int)PrizeAttributeName.Virtual)
                AddVirtualExchangeRecord(phone, prizeId, vm);
        }

        private void AddExchangeRecord(string phone, long prizeId, MemberCoinExchangeViewModel vm)
        {
            var ExchangeDataAccess = new GenericDataAccess<ExchangeRecord>(unitofWork);
            var prize = PrizeDataAccess.QueryByCondition(x => x.Id == prizeId).FirstOrDefault();

            ExchangeRecord exchangeRecord = new ExchangeRecord
            {
                GUID = vm.AwardRecordGuid,
                Account = phone,
                PrizeId = prizeId,
                Status = (int)ExchangeStatusTypeCode.Prepareing,
                CreateDateTime = DateTime.UtcNow,
                UpdateDateTime = DateTime.UtcNow,
                Type = prize.ShippingType,
                DueDateTime = DateTime.UtcNow.AddDays(prize.KeepDays),
                PrizeName = prize.Name
            };

            ExchangeDataAccess.Add(exchangeRecord);
        }

        private void AddVirtualExchangeRecord(string phone, long prizeId, MemberCoinExchangeViewModel vm)
        {
            var VirtualExchangeRecordDataAccess = new GenericDataAccess<VirtualExchangeRecord>(unitofWork);

            var virtualprize = VirtualPrizeDataAccess.QueryByCondition(x => x.Id == prizeId).FirstOrDefault();

            VirtualExchangeRecord virtualExchangeRecord = new VirtualExchangeRecord
            {
                GUID = vm.AwardRecordGuid,
                Account = phone,
                PrizeId = prizeId,
                CreateDateTime = DateTime.UtcNow,
                UpdateDateTime = DateTime.UtcNow,
                DueDateTime = DateTime.UtcNow.AddDays(virtualprize.KeepDays),
                Status = (int)VirtualExchangeStatusTypeCode.UnUsed,
                Type = (int)VirtualExchangeRecordTypeCode.Game
            };

            VirtualExchangeRecordDataAccess.Add(virtualExchangeRecord);

            if (virtualExchangeRecord.VirtualExchangeRecordDetail == null)
            {
                virtualExchangeRecord.VirtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                {
                    Id = virtualExchangeRecord.Id,
                    Status = (int)ExchangeStatusTypeCode.Prepareing,
                    Type = virtualprize.ShippingType
                };
            }
            else
            {
                virtualExchangeRecord.VirtualExchangeRecordDetail.Status = (int)ExchangeStatusTypeCode.Prepareing;
                virtualExchangeRecord.VirtualExchangeRecordDetail.Type = virtualprize.ShippingType;
            }

            VirtualExchangeRecordDataAccess.Update(virtualExchangeRecord);

        }

        private string GetPrizeName(long prizeId)
        {
            var prize = PrizeDataAccess.QueryByCondition(x => x.Id == prizeId).SingleOrDefault();
            if (prize != null)
                return prize.Name;
            return null;
        }

        public Optional<string> GetPurchasePoint(string account)
        {
            return logger.Transaction(() =>
            {
                var member = memberDataAccess.QueryByCondition(x => x.Account == account).SingleOrDefault();

                if (member != null)
                {
                    var purchaseAmount = (int)CurrencyType.PurchasePoint;
                    var pocket = MemberPocketDataAccess.QueryByCondition(x => x.MemberId == member.MemberId).Where(x => x.CurrencyId == purchaseAmount).SingleOrDefault();
                    pocket.Amount += 1;
                    pocket.UpdateDateTime = DateTime.UtcNow;
                    MemberPocketDataAccess.Update(pocket);
                    return Optional<string>.Ok("恭喜獲得遊戲次數X1");
                }

                return Optional<string>.Error("會員未註冊", 205);
            });
        }

        public Optional<string> CheckMemberExist(string account)
        {
            return logger.Transaction(() =>
            {
                var Ismember = memberDataAccess.QueryByCondition(x => x.Account == account).Any();
                if (!Ismember)
                    return Optional<string>.Error("不存在此會員!",101);
                return Optional<string>.Ok("Success!");
            });
        }

        public Optional<string> CheckMemberCoinEnough(string account, int amount)
        {
            return logger.Transaction(() =>
            {
                var member = memberDataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault();
                if (member != null)
                {
                    var pocket = member.MemberPocket.FirstOrDefault(x => x.CurrencyId == (int)CurrencyType.CoinPoint);
                    if (amount > 0)
                    {
                        if (pocket.Amount >= amount)
                        {
                            return Optional<string>.Ok("Success!");
                        }
                        return Optional<string>.Error("晶幣不足!",203);
                    }
                    return Optional<string>.Error("錯誤數量!",202);
                }
                return Optional<string>.Error("不存在此會員!",201);
            });
        }
        public Optional<int> MemberTransCoin(int amount, string giver_account, string gainer_account)
        {
            return logger.Transaction(() =>
            {
                if (giver_account != gainer_account)
                {
                    var Giver = memberDataAccess.QueryByCondition(x => x.Account == giver_account).FirstOrDefault();
                    if (Giver != null)
                    {
                        var Gainer = memberDataAccess.QueryByCondition(x => x.Account == gainer_account).FirstOrDefault();
                        if (Gainer != null)
                        {
                            var Giver_Pocket = Giver.MemberPocket.FirstOrDefault(x => x.CurrencyId == (int)CurrencyType.CoinPoint);
                            var Gainer_Pocket = Gainer.MemberPocket.FirstOrDefault(x => x.CurrencyId == (int)CurrencyType.CoinPoint);

                            if (Giver_Pocket != null || Gainer_Pocket != null)
                            {
                                if (amount > 0 && Giver_Pocket.Amount >= amount)
                                {
                                    Giver_Pocket.Amount -= amount;
                                    Gainer_Pocket.Amount += amount;
                                    Giver.MemberMarkDetail.DepositRecordRemind = true;
                                    Gainer.MemberMarkDetail.DepositRecordRemind = true;
                                    memberTransCoinLogDataAccess.Add(new MemberTransCoinLog
                                    {
                                        GiverAccount = giver_account,
                                        GainerAccount = gainer_account,
                                        Amount = amount,
                                        CreateDateTime = DateTime.UtcNow
                                    });
                                    return Optional<int>.Ok(Giver_Pocket.Amount);
                                }
                                return Optional<int>.Error("錯誤晶幣數量!", 305);
                            }
                            return Optional<int>.Error("錯誤口袋!", 304);
                        }
                        return Optional<int>.Error("錯誤獲得者!", 303);
                    }
                    return Optional<int>.Error("錯誤授予者!", 302);
                }
                return Optional<int>.Error("交易獲得者與授予者相同!", 301);
            });
        }

        public Optional<string> DeBugInfoInsertToTestLog(TestLogViewModel vm)
        {
            return logger.Transaction(() =>
            {
                return Optional<string>.Ok("Success");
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

    public class MemberCoinPocketViewModel
    {
        public int Coin { get; set; }
    }

    public class TestLogViewModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Comment { get; set; }
    }
}
