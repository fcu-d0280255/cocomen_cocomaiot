using System;
using System.Collections.Generic;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using System.Transactions;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using System.Linq;
using Cocoma.Member.Entities;
using System.Web.Configuration;
using Binodata.Redis.Utility;
using System.Web.Script.Serialization;
using Binodata.IoT.Library.Utility;
using NLog;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using AutoMapper;
using Cocoma.ClawApp.Business.SpGateway.Models;
using Cocoma.ClawApp.Business.SpGateway;
using Cocoma.ClawApp.Business.CoreBusiness.ProductBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using Binodata.IoT.Library.Helper;
using System.Text;
using System.Globalization;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.SharedRewardBusiness.ViewModels;

namespace Cocoma.ClawApp.Business.CoreBusiness.SharedRewardBusiness
{
    public class SharedRewardServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private UserInfo user = null;
        private GenericDataAccess<Order> orderDataAccess = null;
        private GenericDataAccess<SharedReward> sharedRewardDataAccess = null;
        private GenericDataAccess<SharedRewardCommonInfo> sharedRewardCommonInfoDataAccess = null;
        private GenericDataAccess<SharedRewardFileLog> sharedRewardFileLogDataAccess = null;
        private GenericDataAccess<SharedRewardStatus> sharedRewardStatusDataAccess = null;
        private GenericDataAccess<SharedRewardRecord> sharedRewardRecordDataAccess = null;
        private GenericDataAccess<Client> clientDataAccess = null;
        private static string timeZone = null;
        private IUnitOfWork unitofWork = null;
        private SharedRewardCommonInfo commonModel = null;

        private MapperConfiguration config;

        public SharedRewardServant()
        {
            InitDataAccess();
            InitMapperConfig();
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
            commonModel = sharedRewardCommonInfoDataAccess.QueryByCondition(x => true).SingleOrDefault();
        }

        public SharedRewardServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            InitMapperConfig();
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
            commonModel = sharedRewardCommonInfoDataAccess.QueryByCondition(x => true).SingleOrDefault();
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            orderDataAccess = new GenericDataAccess<Order>(unitofWork);
            sharedRewardDataAccess = new GenericDataAccess<SharedReward>(unitofWork);
            sharedRewardCommonInfoDataAccess = new GenericDataAccess<SharedRewardCommonInfo>(unitofWork);
            sharedRewardFileLogDataAccess = new GenericDataAccess<SharedRewardFileLog>(unitofWork);
            sharedRewardStatusDataAccess = new GenericDataAccess<SharedRewardStatus>(unitofWork);
            sharedRewardRecordDataAccess = new GenericDataAccess<SharedRewardRecord>(unitofWork);
            clientDataAccess = new GenericDataAccess<Client>(unitofWork);
        }

        private void InitMapperConfig()
        {
            config = new MapperConfiguration(cfg =>
            {

            });
        }

        public Optional<SharedRewardFileViewModel> GeneraterSharedRewardFile()
        {
            return logger.Transaction(() =>
            {
                var dueDateTime = GetDueDateTime(); //上個月20號為訂單截止日
                var query = orderDataAccess.QueryByCondition(GetQueryCondition(dueDateTime));

                StringBuilder fileContent = new StringBuilder(); //檔案內容
                int totalMoney = 0;
                int totalCount = 0;
                List<SharedRewardClient> clientList = new List<SharedRewardClient>();
                List<SharedRewardRecord> recordList = new List<SharedRewardRecord>();
                var sharedRewardList = sharedRewardDataAccess.QueryByCondition(x => true).ToList();

                foreach (var order in query)
                {
                    using (ClientServant servant = new ClientServant(user))
                    {
                        if (order.SharedRewardStatusId == SharedRewardStatusCode.NonDone
                        || order.SharedRewardStatusId == SharedRewardStatusCode.ALLFail)
                        {
                            CalculateAllClientList(order, clientList);
                        }
                        else if (order.SharedRewardStatusId == SharedRewardStatusCode.DealerFail)
                        {
                            CalculateDealerClientList(order, clientList);
                        }
                        else if (order.SharedRewardStatusId == SharedRewardStatusCode.UpperFail)
                        {
                            CalculateUpperClientList(order, clientList);
                        }
                    }
                }

                totalCount = clientList.Count();
                totalMoney = GetTotalMoney(clientList);

                // -- Header --
                fileContent.Append("9");
                fileContent.Append("".PadLeft(3, ' '));
                fileContent.Append("A");
                fileContent.Append("0");
                fileContent.Append(GetTWDate());

                fileContent.Append(commonModel.BankAccount);
                fileContent.Append(AmountToString(totalCount, 5));
                fileContent.Append(AmountToString(totalMoney, 11));
                fileContent.Append("".PadLeft(153, ' '));
                fileContent.Append(commonModel.CompanyNo);

                fileContent.Append("RM");
                fileContent.Append("".PadLeft(96, ' '));
                fileContent.Append(commonModel.IDN.PadRight(10, ' '));
                fileContent.Append("".PadLeft(14, ' '));
                fileContent.AppendLine();
                // -- Header --

                // -- Body --
                foreach (var client in clientList)
                {
                    fileContent.Append("8");
                    fileContent.Append("".PadLeft(3, ' '));
                    fileContent.Append("1");
                    fileContent.Append("0");
                    fileContent.Append(GetTWDate());

                    fileContent.Append(commonModel.BankAccount);
                    fileContent.Append(client.FinancialCode.PadLeft(7, '0'));
                    fileContent.Append(client.BankAccount.PadLeft(14, '0'));
                    fileContent.Append(AmountToString(client.Amount, 10));
                    fileContent.Append("C4");

                    fileContent.Append(client.Name.PadRight(20, '　'));
                    fileContent.Append(commonModel.Name.PadRight(20, '　'));
                    fileContent.Append("珂珂瑪物聯網分潤".PadRight(20, '　'));   //附言
                    fileContent.Append("".PadRight(16, ' '));
                    fileContent.Append(commonModel.CompanyNo);

                    fileContent.Append("RM");
                    fileContent.Append("1");
                    fileContent.Append((CheckIsNull(client.Telephone)).PadRight(15, ' '));
                    fileContent.Append((CheckIsNull(client.Telephone)).PadRight(15, ' '));
                    fileContent.Append(CheckIsNull(client.Fax).PadRight(15, ' '));

                    fileContent.Append(client.Email.PadRight(50, ' '));
                    fileContent.Append(CheckIsNull(client.IDN).PadRight(10, ' '));
                    fileContent.Append(client.Memo.PadRight(7, '　')); //特約商簡稱

                    fileContent.AppendLine();

                    recordList = GenerateSharedRewardRecordList(recordList, client);

                }
                // -- Body --

                // -- Footer --

                // -- Footer --

                sharedRewardRecordDataAccess.Add(recordList);

                SharedRewardFileViewModel file = new SharedRewardFileViewModel();
                file.FileName = GetFileName();
                file.FileContent = fileContent;

                var validFileString = ValidFileString(clientList, totalMoney);
                UpdateValidFileString(validFileString, file.FileName);

                return Optional<SharedRewardFileViewModel>.Ok(file);
            });
        }

        /// <summary>
        /// 產生分潤紀錄列表
        /// 已存在的將不會重複產生
        /// </summary>
        /// <param name="recordList"></param>
        /// <param name="client"></param>
        /// <returns></returns>
        private List<SharedRewardRecord> GenerateSharedRewardRecordList(List<SharedRewardRecord> recordList, SharedRewardClient client)
        {
            foreach (var order in client.OrderInfoList)
            {
                var isExist = IsExistRecord(client, order);
                if (!isExist) //不存在才可產生
                {
                    var record = new SharedRewardRecord()
                    {
                        OrderId = order.OrderId,
                        OrderNo = order.OrderNo,
                        OrderAmount = order.Amount, //訂單金額
                        ClientId = client.ClientId,
                        Amount = order.OrderAmount, //訂單可分潤
                        SharedRewardStatusId = order.SharedStatusId,
                        DealerClientId = order.DealerClientId,
                        CreateDateTime = order.OrderCreateDateTime,
                        UpdateDateTime = order.OrderCreateDateTime,
                        OrderInterval = order.OrderCreateDateTime.ToString("yyyyMM")
                    };
                    recordList.Add(record);
                }

            }
            return recordList;
        }

        /// <summary>
        /// 檢查此分潤紀錄是否存在
        /// 存在為true
        /// </summary>
        /// <param name="client"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private bool IsExistRecord(SharedRewardClient client, OrderInfos order)
        {
            var record = sharedRewardRecordDataAccess.QueryByCondition(x => x.OrderNo == order.OrderNo && x.ClientId == client.ClientId).SingleOrDefault();
            return record == null ? false : true;
        }

        /// <summary>
        /// 計算所有經銷商之分潤
        /// </summary>
        /// <param name="order"></param>
        /// <param name="clientList"></param>
        /// <returns></returns>
        private List<SharedRewardClient> CalculateAllClientList(Order order, List<SharedRewardClient> clientList)
        {
            using (ClientServant servant = new ClientServant(user))
            {
                var sharedRewardList = sharedRewardDataAccess.QueryByCondition(x => true).ToList();
                var dealerClientName = GetClientName(order.DealerClientId);
                if (servant.HasDealerClient(order.DealerClientId.Value))
                {
                    var sharedReward = sharedRewardList.Find(x => x.Id == 1);

                    var UpperLayerDealerClientId = servant.clientGetUpperLayerDealerClientId(order.DealerClientId.Value);
                    clientList = servant.AddSharedRewardClientList(UpperLayerDealerClientId, clientList);
                    clientList = servant.AddSharedRewardClientList(order.DealerClientId.Value, clientList);

                    clientList.Find(x => x.ClientId == UpperLayerDealerClientId).Amount += (sharedReward.UpperLayerSR * order.Amount / 100);
                    clientList.Find(x => x.ClientId == order.DealerClientId.Value).Amount += (sharedReward.LayerSR * order.Amount / 100);

                    clientList.Find(x => x.ClientId == UpperLayerDealerClientId).OrderInfoList.Add(new OrderInfos
                    {
                        OrderId = order.Id,
                        OrderNo = order.OrderNo,
                        Amount = order.Amount,
                        OrderAmount = (sharedReward.UpperLayerSR * order.Amount / 100),
                        SharedStatus = order.SharedRewardStatus.TypeName,
                        SharedStatusId = order.SharedRewardStatusId,
                        AppropriationDateTime = GetAppropriationDateTime(order),
                        DealerClientId = order.DealerClientId, //服務經銷商編號
                        DealerClientName = dealerClientName, //服務經銷商名稱
                        OrderStatus = order.OrderStatusType.TypeName,
                        OrderCreateDateTime = order.CreateDatetime
                    });
                    clientList.Find(x => x.ClientId == order.DealerClientId.Value).OrderInfoList.Add(new OrderInfos
                    {
                        OrderId = order.Id,
                        OrderNo = order.OrderNo,
                        Amount = order.Amount,
                        OrderAmount = (sharedReward.LayerSR * order.Amount / 100),
                        SharedStatus = order.SharedRewardStatus.TypeName,
                        SharedStatusId = order.SharedRewardStatusId,
                        AppropriationDateTime = GetAppropriationDateTime(order),
                        DealerClientId = order.DealerClientId, //服務經銷商編號
                        DealerClientName = dealerClientName, //服務經銷商名稱
                        OrderStatus = order.OrderStatusType.TypeName,
                        OrderCreateDateTime = order.CreateDatetime
                    });

                }
                else
                {
                    var sharedReward = sharedRewardList.Find(x => x.Id == 0);

                    clientList = servant.AddSharedRewardClientList(order.DealerClientId.Value, clientList);
                    clientList.Find(x => x.ClientId == order.DealerClientId.Value).Amount += (sharedReward.LayerSR * order.Amount / 100);
                    clientList.Find(x => x.ClientId == order.DealerClientId.Value).OrderInfoList.Add(new OrderInfos
                    {
                        OrderId = order.Id,
                        OrderNo = order.OrderNo,
                        Amount = order.Amount,
                        OrderAmount = (sharedReward.LayerSR * order.Amount / 100),
                        SharedStatus = order.SharedRewardStatus.TypeName,
                        SharedStatusId = order.SharedRewardStatusId,
                        AppropriationDateTime = GetAppropriationDateTime(order),
                        DealerClientId = order.DealerClientId, //服務經銷商編號
                        DealerClientName = dealerClientName, //服務經銷商名稱
                        OrderStatus = order.OrderStatusType.TypeName,
                        OrderCreateDateTime = order.CreateDatetime
                    });
                }
                return clientList;
            }
        }

        /// <summary>
        /// 只計算上層經銷商之分潤
        /// </summary>
        /// <param name="order"></param>
        /// <param name="clientList"></param>
        /// <returns></returns>
        private List<SharedRewardClient> CalculateUpperClientList(Order order, List<SharedRewardClient> clientList)
        {
            using (ClientServant servant = new ClientServant(user))
            {
                var dealerClientName = GetClientName(order.DealerClientId);
                var sharedRewardList = sharedRewardDataAccess.QueryByCondition(x => true).ToList();
                if (servant.HasDealerClient(order.DealerClientId.Value))
                {
                    var sharedReward = sharedRewardList.Find(x => x.Id == 1);

                    var UpperLayerDealerClientId = servant.clientGetUpperLayerDealerClientId(order.DealerClientId.Value);
                    clientList = servant.AddSharedRewardClientList(UpperLayerDealerClientId, clientList);
                    clientList.Find(x => x.ClientId == UpperLayerDealerClientId).Amount += (sharedReward.UpperLayerSR * order.Amount / 100);
                    clientList.Find(x => x.ClientId == UpperLayerDealerClientId).OrderInfoList.Add(new OrderInfos
                    {
                        OrderId = order.Id,
                        OrderNo = order.OrderNo,
                        Amount = order.Amount,
                        OrderAmount = (sharedReward.UpperLayerSR * order.Amount / 100),
                        SharedStatus = order.SharedRewardStatus.TypeName,
                        SharedStatusId = order.SharedRewardStatusId,
                        AppropriationDateTime = GetAppropriationDateTime(order),
                        DealerClientId = order.DealerClientId, //服務經銷商編號
                        DealerClientName = dealerClientName, //服務經銷商名稱
                        OrderStatus = order.OrderStatusType.TypeName,
                        OrderCreateDateTime = order.CreateDatetime
                    });
                }
                return clientList;
            }
        }

        /// <summary>
        /// 只計算下層經銷商之分潤
        /// </summary>
        /// <param name="order"></param>
        /// <param name="clientList"></param>
        /// <returns></returns>
        private List<SharedRewardClient> CalculateDealerClientList(Order order, List<SharedRewardClient> clientList)
        {
            using (ClientServant servant = new ClientServant(user))
            {
                var dealerClientName = GetClientName(order.DealerClientId);
                var sharedRewardList = sharedRewardDataAccess.QueryByCondition(x => true).ToList();
                if (servant.HasDealerClient(order.DealerClientId.Value))
                {
                    var sharedReward = sharedRewardList.Find(x => x.Id == 1);
                    clientList = servant.AddSharedRewardClientList(order.DealerClientId.Value, clientList);
                    clientList.Find(x => x.ClientId == order.DealerClientId.Value).Amount += (sharedReward.LayerSR * order.Amount / 100);
                    clientList.Find(x => x.ClientId == order.DealerClientId.Value).OrderInfoList.Add(new OrderInfos
                    {
                        OrderId = order.Id,
                        OrderNo = order.OrderNo,
                        Amount = order.Amount,
                        OrderAmount = (sharedReward.LayerSR * order.Amount / 100),
                        SharedStatus = order.SharedRewardStatus.TypeName,
                        SharedStatusId = order.SharedRewardStatusId,
                        AppropriationDateTime = GetAppropriationDateTime(order),
                        DealerClientId = order.DealerClientId, //服務經銷商編號
                        DealerClientName = dealerClientName, //服務經銷商名稱
                        OrderStatus = order.OrderStatusType.TypeName,
                        OrderCreateDateTime = order.CreateDatetime
                    });
                }
                return clientList;
            }
        }

        public DateTime GetDueDateTime()
        {
            DateTime DateNow = DateTime.UtcNow;
            //DateNow = DateNow.AddMonths(-1);
            return new DateTime(DateNow.Year, DateNow.Month, 20);
        }

        private void UpdateValidFileString(long validFileString, string fileName)
        {
            SharedRewardFileLog file = new SharedRewardFileLog();
            file.FileName = fileName;
            file.ValidFileString = validFileString.ToString();
            file.Memo = "";
            file.CreateDateTime = DateTime.UtcNow;
            sharedRewardFileLogDataAccess.Add(file);
        }

        private string CheckIsNull(string content)
        {
            if (content != null)
                return content;
            return "";
        }

        private string GetTWDate()
        {
            TaiwanCalendar taiwanCalendar = new TaiwanCalendar();
            DateTime datetime = TimeZoneFactory.GetTimeByZoneInfo(DateTime.UtcNow, timeZone);
            return string.Format("{0}{1}{2}",
                                 taiwanCalendar.GetYear(datetime),
                                 datetime.Month.ToString().PadLeft(2, '0'),
                                 datetime.Day.ToString().PadLeft(2, '0'));
        }

        public Optional<List<SharedRewardListViewModel>> List()
        {
            return logger.Transaction(() =>
            {
                IQueryable<SharedReward> query = sharedRewardDataAccess.QueryByCondition(x => true);

                List<SharedRewardListViewModel> vm = new List<SharedRewardListViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertModel<List<SharedReward>, List<SharedRewardListViewModel>>(query.ToList());
                }

                return Optional<List<SharedRewardListViewModel>>.Ok(vm);
            });
        }

        public Optional<List<SharedRewardFileLogListViewModel>> FileLogList()
        {
            return logger.Transaction(() =>
            {
                IQueryable<SharedRewardFileLog> query = sharedRewardFileLogDataAccess.QueryByCondition(x => true);

                List<SharedRewardFileLogListViewModel> vms = new List<SharedRewardFileLogListViewModel>();

                if (query != null)
                {
                    vms = AutoMapperInstance.ConvertList<SharedRewardFileLog, SharedRewardFileLogListViewModel>(query, (dbm, vm) =>
                    {
                        vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone);
                    });
                }

                return Optional<List<SharedRewardFileLogListViewModel>>.Ok(vms);
            });
        }

        public Optional<SharedRewardUpdateViewModel> Update(long id)
        {
            return logger.Transaction(() =>
            {
                SharedReward sharedReward = sharedRewardDataAccess.QueryByCondition(x => x.Id == id).Single();
                var vm = AutoMapperInstance.ConvertModel<SharedReward, SharedRewardUpdateViewModel>(sharedReward);
                return Optional<SharedRewardUpdateViewModel>.Ok(vm);
            });
        }

        public Optional<string> Update(SharedRewardUpdateViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                SharedReward sharedReward = sharedRewardDataAccess.QueryByCondition(x => x.Id == vm.Id).Single();
                sharedReward.TypeName = vm.TypeName;
                sharedReward.LayerSR = vm.LayerSR;
                sharedReward.UpperLayerSR = vm.UpperLayerSR;
                sharedRewardDataAccess.Update(sharedReward);
                return Optional<string>.Ok("sharedReward has been updated");
            });
        }

        private long ValidFileString(List<SharedRewardClient> clientList, int totalMoney)
        {
            DateTime datetime = TimeZoneFactory.GetTimeByZoneInfo(DateTime.UtcNow, timeZone);

            int A = int.Parse(datetime.ToString("yyyyMMdd"));
            int B = int.Parse((string.Format("{0}{1}",
                                 commonModel.CompanyNo.Substring(commonModel.CompanyNo.Length - 3, 3),
                                 commonModel.BankAccount.Substring(0, 5))));
            long C = ValidFileStringByC(clientList);

            int D = (totalMoney * clientList.Count()) / 1000;

            int E = (A * clientList.Count()) % 100000000;

            long F = ValidFileStringByF(clientList);

            return ((A + B + C + D + E + F) % 100000000);

        }

        private long ValidFileStringByC(List<SharedRewardClient> clientList)
        {
            DateTime datetime = TimeZoneFactory.GetTimeByZoneInfo(DateTime.UtcNow, timeZone);

            long cTotal = int.Parse(commonModel.BankAccount.Substring(commonModel.BankAccount.Length - 8, 8));
            int dateCount = datetime.Day;
            foreach (var client in clientList)
            {
                cTotal += ((long.Parse(client.BankAccount) * dateCount) % 100000000);
                dateCount++;
            }

            return cTotal % 100000000;
        }

        private long ValidFileStringByF(List<SharedRewardClient> clientList)
        {
            DateTime datetime = TimeZoneFactory.GetTimeByZoneInfo(DateTime.UtcNow, timeZone);

            long cTotal = 0;
            int dateCount = datetime.Day;

            foreach (var client in clientList)
            {
                cTotal += ((GetAmount(client.Amount) * dateCount) % 100000000);
                dateCount++;
            }

            return cTotal % 100000000;
        }

        private int GetAmount(decimal amount)
        {
            return (Int32)Math.Round(amount, MidpointRounding.AwayFromZero);
        }

        private string AmountToString(decimal amount, int width)
        {
            return GetAmount(amount).ToString().PadLeft(width, '0');
        }

        private int GetTotalMoney(List<SharedRewardClient> clientList)
        {
            int totalMoney = 0;

            foreach (var client in clientList)
            {
                totalMoney += GetAmount(client.Amount);
            }

            return totalMoney;
        }

        private int GetUnTransferMoney(List<SharedRewardClient> clientList)
        {
            int unTransferMoney = 0;
            DateTime datetime = TimeZoneFactory.GetTimeByZoneInfo(DateTime.UtcNow, timeZone);

            foreach (var client in clientList)
            {
                foreach (var order in client.OrderInfoList)
                {
                    if (Convert.ToDateTime(order.AppropriationDateTime) >= datetime)
                        unTransferMoney += GetAmount(order.OrderAmount);
                }
            }
            return unTransferMoney;
        }

        private int GetSharedRewardStatus(string statusName)
        {
            var statusId = sharedRewardStatusDataAccess.QueryByCondition(x => x.TypeName == statusName).Single().Id;
            return statusId;
        }

        public string GetFileName()
        {
            var randomNum = ClientNumberServant.CreateNumber("SharedRewardFile").Value;
            return string.Format("{0}{1}{2}{3}{4}", "R", "M", commonModel.CompanyNo, randomNum, ".txt");
        }

        /// <summary>
        /// 取得預計入帳日
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private string GetAppropriationDateTime(Order order)
        {
            if (order.OrderStatusTypeId == (int)OrderStatusTypeCode.Paid)
            {
                var workDays = 0;

                if (order.PaymentTypeId == (int)PaymentTypeCode.ATM)
                    workDays = 7;
                if (order.PaymentTypeId == (int)PaymentTypeCode.Credit)
                    workDays = 10;

                return GetFinalDateTime(order.ReceiptDatetime.Value, workDays);
            }
            return null;
        }

        private string GetFinalDateTime(DateTime dateTime, int workday)
        {
            var dateTimeTW = TimeZoneFactory.GetTimeByZoneInfo(dateTime, timeZone);
            if (dateTimeTW.Hour >= 21) //超過21:00完成的款項，將於隔一天開始計算入款日
                dateTimeTW.AddDays(1);
            var dueDateTime = dateTimeTW.AddDays(workday).ToLongDateString();
            return dueDateTime;
        }

        /// <summary>
        /// 列出分潤明細與總金額
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        public Optional<List<SharedRewardRecordViewModel>> ResultList(long clientId, string orderInterval)
        {
            return logger.Transaction(() =>
            {
                var recordList = GetSharedRewardRecordListByClientId(clientId);
                recordList = recordList.Where(x => x.OrderInterval == orderInterval).ToList();

                //SharedRewardResultViewModel vm = new SharedRewardResultViewModel();
                //List<SharedRewardClient> clientList = new List<SharedRewardClient>();

                //var NoNeed = (int)SharedRewardStatusCode.NoNeed;

                //var query = orderDataAccess.QueryByCondition(x => x.OrderStatusTypeId == OrderStatusTypeCode.Paid && x.SharedRewardStatusId != NoNeed);


                //var sharedRewardList = sharedRewardDataAccess.QueryByCondition(x => true).ToList();
                //if (query != null)
                //{
                //    foreach (var order in query)
                //    {
                //        using (ClientServant servant = new ClientServant(user))
                //        {
                //            CalculateAllClientList(order, clientList);
                //        }
                //    }

                //    if (user.Layer != 0)
                //        clientList = clientList.FindAll(x => x.ClientId == clientId);

                //    if (user.Layer == 0)
                //        clientList = clientList.FindAll(x => x.ClientId != user.ClientId);

                //    vm.OrderList = clientList;
                //    vm.TotalMoney = GetTotalMoney(clientList);
                //    vm.UnTransferMoney = GetUnTransferMoney(clientList);
                //}
                return Optional<List<SharedRewardRecordViewModel>>.Ok(recordList);
            });
        }

        private List<SharedRewardRecordViewModel> GetSharedRewardRecordListByClientId(long clientId)
        {
            List<SharedRewardRecordViewModel> recordList = new List<SharedRewardRecordViewModel>();
            var query = sharedRewardRecordDataAccess.QueryByCondition(GetClientQuery(clientId, user.Layer));

            recordList = AutoMapperInstance.ConvertList<SharedRewardRecord, SharedRewardRecordViewModel>(query, (dbm, vm) =>
            {
                vm.Id = dbm.Id;
                vm.OrderId = dbm.OrderId;
                vm.OrderNo = dbm.OrderNo;
                vm.OrderAmount = dbm.OrderAmount;
                vm.ClientId = dbm.ClientId;
                vm.ClientName = dbm.Client.Name;
                vm.Amount = dbm.Amount;
                vm.SharedRewardStatusId = dbm.SharedRewardStatusId;
                vm.SharedRewardStatusName = dbm.SharedRewardStatus.TypeName;
                vm.DealerClientId = dbm.DealerClientId;
                vm.DealerClientName = GetClientName(dbm.DealerClientId); 
                vm.CreateDateTime = dbm.CreateDateTime;
                vm.UpdateDateTime = dbm.UpdateDateTime;
                vm.OrderInterval = dbm.OrderInterval;
                vm.AppropriationDateTime = GetAppropriationDateTime(dbm.Order);
                vm.AppointedClientId = dbm.Order.AppointedClientId;
                vm.AppointedClientName = GetClientName(dbm.Order.AppointedClientId);
            });

            return recordList;
        }

        public List<SharedRewardRecordViewModel> GetSharedFileContent(int years)
        {
            var recordList = GetSharedRewardRecordListByClientId(user.ClientId); //取得非管理者的所有分潤資料
            return recordList.Where(x => x.CreateDateTime.Year == years).ToList();
        }

        /// <summary>
        /// 列出分潤明細與總金額
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        public Optional<SharedRewardRecordInfoViewModel> GetSharedRewardRecordInfo(long clientId)
        {
            return logger.Transaction(() =>
            {
                SharedRewardRecordInfoViewModel vm = new SharedRewardRecordInfoViewModel();
                var recordList = GetSharedRewardRecordListByClientId(clientId);
                vm.TotalMoney = GetTotalMoney(recordList);
                vm.UnTransferMoney = GetUnTransferMoney(recordList);
                vm.RecordList = GenerateRecordInfoList(recordList);
                return Optional<SharedRewardRecordInfoViewModel>.Ok(vm);
            });
        }

        /// <summary>
        /// 產生各月份分潤資訊列表
        /// </summary>
        /// <param name="recordList"></param>
        /// <returns></returns>
        public List<MonthRecord> GenerateRecordInfoList(List<SharedRewardRecordViewModel> recordList)
        {
            List<MonthRecord> records = new List<MonthRecord>();
            var intervals = recordList.Select(x => x.OrderInterval).Distinct();

            foreach (var interval in intervals)
            {
                var intervalRecord = recordList.Where(x => x.OrderInterval == interval).ToList();
                records.Add(new MonthRecord()
                {
                    Interval = interval,
                    SharedAmount = GetTotalMoney(intervalRecord),
                    SharedNumber = intervalRecord.Count()
                });
            }
            return records;
        }

        private int GetTotalMoney(List<SharedRewardRecordViewModel> clientList)
        {
            int totalMoney = 0;

            foreach (var client in clientList)
            {
                totalMoney += GetAmount(client.Amount);
            }

            return totalMoney;
        }

        private int GetUnTransferMoney(List<SharedRewardRecordViewModel> recordList)
        {
            int unTransferMoney = 0;
            DateTime datetime = TimeZoneFactory.GetTimeByZoneInfo(DateTime.UtcNow, timeZone);

            foreach (var record in recordList)
            {
                var order = orderDataAccess.QueryByCondition(x => x.OrderNo == record.OrderNo).Single();
                var appropriationDateTime = GetAppropriationDateTime(order);
                if (Convert.ToDateTime(appropriationDateTime) >= datetime)
                    unTransferMoney += GetAmount(record.Amount);
            }
            return unTransferMoney;
        }

        /// <summary>
        /// 取得Client條件
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        private System.Linq.Expressions.Expression<Func<SharedRewardRecord, bool>> GetClientQuery(long clientId, int layer)
        {
            if (user.Layer == 0) //cocomen 管理者
            {
                return x => x.ClientId != clientId;
            }
            return x => x.ClientId == clientId;
        }

        /// <summary>
        /// 取得列表條件 條件包含 Town, City
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        private System.Linq.Expressions.Expression<Func<Order, bool>> GetQueryCondition(DateTime dueDateTime)
        {
            return x => x.OrderStatusTypeId == OrderStatusTypeCode.Paid //已付款
                && x.CreateDatetime <= dueDateTime //上個月20號以前
                && x.SharedRewardStatusId != SharedRewardStatusCode.Done //非已分潤
                && x.SharedRewardStatusId != SharedRewardStatusCode.NoNeed; //非無須分潤
        }

        private string GetClientName(long? clientId)
        {
            if (clientId != null)
            {
                var name = clientDataAccess.QueryByCondition(x => x.ClientId == clientId).Select(x => x.Name).Single();
                return name;
            }
            return "";
        }

        public void Dispose()
        {
            if (orderDataAccess != null)
            {
                orderDataAccess.Dispose();
            }
            if (sharedRewardDataAccess != null)
            {
                sharedRewardDataAccess.Dispose();
            }
            if (sharedRewardCommonInfoDataAccess != null)
            {
                sharedRewardCommonInfoDataAccess.Dispose();
            }
            if (sharedRewardFileLogDataAccess != null)
            {
                sharedRewardFileLogDataAccess.Dispose();
            }
            if (sharedRewardStatusDataAccess != null)
            {
                sharedRewardStatusDataAccess.Dispose();
            }
            if (clientDataAccess != null)
            {
                clientDataAccess.Dispose();
            }
            if (sharedRewardRecordDataAccess != null)
            {
                sharedRewardRecordDataAccess.Dispose();
            }

        }
    }
}
