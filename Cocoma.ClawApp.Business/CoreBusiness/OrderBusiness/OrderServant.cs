using System;
using System.Collections.Generic;
using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness.ViewModel;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.Model;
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
using Cocoma.ClawApp.Business.CoreBusiness.OrderBusiness.ViewModels;
using System.Linq.Expressions;
using Binodata.Libary.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.SharedRewardBusiness;

namespace Cocoma.ClawApp.Business.CoreBusiness.OrderBusiness
{
    public class OrderServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private UserInfo user = null;
        private GenericDataAccess<Order> dataAccess = null;
        private GenericDataAccess<Client> clientDataAccess = null;
        private GenericDataAccess<PaymentType> paymentTypeDataAccess = null;
        private GenericDataAccess<OrderStatusType> orderStatusTypeDataAccess = null;
        private GenericDataAccess<SharedRewardStatus> sharedRewardStatusDataAccess = null;
        private GenericDataAccess<ClientPocket> clientPocketDataAccess = null;
        private GenericDataAccess<ClientPocketLog> clientPocketLogDataAccess = null;
        private GenericDataAccess<SharedRewardRecord> sharedRewardRecordDataAccess = null;
        private static string timeZone = null;
        private IUnitOfWork unitofWork = null;

        private MapperConfiguration config;

        public OrderServant()
        {
            InitDataAccess();
            InitMapperConfig();
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }

        public OrderServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            InitMapperConfig();
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<Order>(unitofWork);
            clientDataAccess = new GenericDataAccess<Client>(unitofWork);
            paymentTypeDataAccess = new GenericDataAccess<PaymentType>(unitofWork);
            orderStatusTypeDataAccess = new GenericDataAccess<OrderStatusType>(unitofWork);
            sharedRewardStatusDataAccess = new GenericDataAccess<SharedRewardStatus>(unitofWork);
            clientPocketDataAccess = new GenericDataAccess<ClientPocket>(unitofWork);
            clientPocketLogDataAccess = new GenericDataAccess<ClientPocketLog>(unitofWork);
            sharedRewardRecordDataAccess = new GenericDataAccess<SharedRewardRecord>(unitofWork);
        }

        private void InitMapperConfig()
        {
            config = new MapperConfiguration(cfg =>
            {

            });
        }

        public Optional<List<PurchaseOrderListViewModel>> List(long clientid)
        {
            return logger.Transaction(() =>
            {
                var specialStoreClientType = GeneralConstType.GetClientTypeCode(AccountTypeName.SpecialStore);

                IQueryable<Order> query = dataAccess.QueryByCondition(x => true && x.PaymentTypeId != null).OrderByDescending(x => x.CreateDatetime);

                List<PurchaseOrderListViewModel> vms = new List<PurchaseOrderListViewModel>();

                if (query != null)
                {
                    var client = clientDataAccess.QueryByCondition(x => x.ClientId == clientid).Single();
                    if (client.ClientType == specialStoreClientType) //特約商
                    {
                        query = query.Where(x => x.AppointedClientId == clientid);
                    }
                    vms = AutoMapperInstance.ConvertModel<List<Order>, List<PurchaseOrderListViewModel>>(query.ToList());
                    vms = AutoMapperInstance.ConvertList<Order, PurchaseOrderListViewModel>(query, (dbm, vm) =>
                    {
                        vm.ClientAccount = GetClientAccount(dbm.AppointedClientId);
                        vm.ClientId = dbm.AppointedClientId;
                        vm.ClientName = GetClientName(dbm.AppointedClientId);
                        vm.PaymentType = (dbm.PaymentTypeId == null ? null : dbm.PaymentType.TypeName);
                        vm.OrderStatusType = dbm.OrderStatusType.TypeName;
                        vm.CreateDatetime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDatetime, timeZone);
                        vm.SharedRewardStatus = dbm.SharedRewardStatus.TypeName;
                        vm.DealerClientId = dbm.DealerClientId;
                        vm.DealerClientName = GetClientName(dbm.DealerClientId);
                        vm.UpperLayerDealerClientId = GetParentClientId(dbm.DealerClientId);
                        vm.UpperLayerDealerClientName = GetParentClientName(dbm.DealerClientId);
                        vm.AppropriationDateTime = GetAppropriationDateTime(dbm);
                        vm.HasInvoice = CheckInvoiceStatus(dbm);
                        vm.InvoiceMemo = dbm.InvoiceMemo;
                    });
                }
                return Optional<List<PurchaseOrderListViewModel>>.Ok(vms);
            });
        }

        private string CheckInvoiceStatus(Order order)
        {
            if (order.OrderStatusTypeId==OrderStatusTypeCode.Paid)
            {
                return order.InvoiceMemo != null ? "已開立" : "未開立";
            }
            return "無須開立";
        }

        /// <summary>
        /// 列出已付款但未分潤的訂單
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        public Optional<List<PurchaseOrderListViewModel>> ReportList()
        {
            return logger.Transaction(() =>
            {
                IQueryable<Order> query = dataAccess.QueryByCondition(ReportListFilter());

                List<PurchaseOrderListViewModel> vms = new List<PurchaseOrderListViewModel>();

                if (query != null)
                {
                    vms = AutoMapperInstance.ConvertModel<List<Order>, List<PurchaseOrderListViewModel>>(query.ToList());
                    vms = AutoMapperInstance.ConvertList<Order, PurchaseOrderListViewModel>(query, (dbm, vm) =>
                    {
                        vm.ClientAccount = GetClientAccount(dbm.AppointedClientId);
                        vm.ClientName = GetClientName(dbm.AppointedClientId);
                        vm.PaymentType = (dbm.PaymentTypeId == null ? null : dbm.PaymentType.TypeName);
                        vm.OrderStatusType = dbm.OrderStatusType.TypeName;
                        vm.CreateDatetime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDatetime, timeZone);
                        vm.SharedRewardStatus = dbm.SharedRewardStatus.TypeName;
                        vm.DealerClientName = GetClientName(dbm.DealerClientId);
                        vm.UpperLayerDealerClientName = GetParentClientName(dbm.DealerClientId);
                        vm.AppropriationDateTime = GetAppropriationDateTime(dbm);
                    });
                }
                return Optional<List<PurchaseOrderListViewModel>>.Ok(vms);
            });
        }

        /// <summary>
        /// 建立特約商購買點數之訂單
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Optional<OrderInfo> CreateOrder(string id)
        {
            return logger.Transaction(() =>
            {
                int productId = int.Parse(id);
                Product product = null;
                string email = string.Empty;

                using (ProductServant productServant = new ProductServant(user))
                {
                    product = productServant.GetProduct(productId);
                }

                SpGatewayService spGatewayService = new SpGatewayService();
                var number = ClientNumberServant.CreateNumber("OrderNo");
                string orderNo = TimeZoneFactory.GetTimeZoneNow(timeZone).ToString("yyyyMMdd") + number.Value.ToString().PadLeft(4, '0');
                using (ClientServant servant = new ClientServant(user))
                {
                    email = servant.GetClientEmailByClientId(user.ClientId);
                }
                var retunModel = spGatewayService.CreateOrder(orderNo, email, product);

                InsertOrder(retunModel);

                return Optional<OrderInfo>.Ok(retunModel);
            });
        }

        private void InsertOrder(OrderInfo model)
        {
            Order vm = new Order();
            vm.OrderNo = model.MerchantOrderNo;
            vm.Amount = model.Amt;
            vm.CreateDatetime = DateTime.UtcNow;
            vm.AppointedClientId = user.ClientId;
            vm.ProductName = model.ProductName;
            vm.OrderStatusTypeId = OrderStatusTypeCode.Unpaid;
            vm.SharedRewardStatusId = SharedRewardStatusCode.NoNeed;//預設不分潤
            vm.ProductId = model.ProductId;
            dataAccess.Add(vm);

        }

        private Order GenerateSharedRewardStatus(Order vm)
        {
            using (ClientServant servant = new ClientServant())
            {
                if (servant.HasDealerClient(vm.AppointedClientId))
                {
                    vm.DealerClientId = servant.clientGetUpperLayerDealerClientId(vm.AppointedClientId); //取出特約商所屬的經銷商
                    vm.SharedRewardStatusId = SharedRewardStatusCode.NonDone;
                }
                else
                {
                    vm.SharedRewardStatusId = SharedRewardStatusCode.NoNeed; //上層是珂珂瑪總部，故無須分潤
                }
                return vm;
            }
        }



        /// <summary>
        /// 更新已付款訂單結果 (信用卡觸發 & api觸發)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public Optional<OrderResultViewModel> UpdateOrderByResult(TradeInfoResponse model)
        {
            return logger.Transaction(() =>
            {
                var order = dataAccess.QueryByCondition(x => x.OrderNo == model.Result.MerchantOrderNo).Single();

                order.TradeNo = model.Result.TradeNo;
                order.PaymentTypeId = GeneralConstType.GetPaymentTypeListId(model.Result.PaymentType);
                order.ReceiptDatetime = TimeZoneFactory.GetUtcTimeByZoneInfo(DateTime.Parse(model.Result.PayTime), "Taipei");

                if (model.Status == "SUCCESS")
                {
                    order.OrderStatusTypeId = (int)OrderStatusTypeCode.Paid;
                    order = GenerateSharedRewardStatus(order); //修改分潤狀態

                    AutoGenerateClientPocket(order);
                }
                else
                {
                    order.OrderStatusTypeId = (int)OrderStatusTypeCode.Fail;     //回傳狀態：交易失敗
                }
                var result = AutoMapperInstance.ConvertModel<Order, OrderResultViewModel>(order);
                result.PaymentType = GetPaymentType(order.PaymentTypeId);
                result.OrderStatusType = GetOrderStatusType(order.OrderStatusTypeId);
                result.ReceiptDatetime = TimeZoneFactory.GetTimeByZoneInfo(order.ReceiptDatetime, "Taipei");
                result.Status = (model.Status == "SUCCESS" ? "交易成功" : "交易失敗");
                dataAccess.Update(order);
                return Optional<OrderResultViewModel>.Ok(result);
            });
        }

        /// <summary>
        /// 交易成功時，自動送出次數
        /// </summary>
        /// <param name="order"></param>
        private void AutoGenerateClientPocket(Order order)
        {
            using (ProductServant productServant = new ProductServant())
            {
                if (!CheckPocketLogExist(order.OrderNo))
                {
                    var clientPocket = order.Client.ClientPocket.Where(x => x.CurrencyId == (int)CurrencyType.PurchasePoint).Single();

                    var product = productServant.GetProduct(order.ProductId.Value);
                    clientPocket.Amount += product.PocketPoint;
                    clientPocketDataAccess.Update(clientPocket);

                    var pocketLog = GeneratePocketLogModel(clientPocket, product, order.OrderNo);
                    clientPocketLogDataAccess.Add(pocketLog);
                }
            }
        }

        /// <summary>
        /// 判斷是否已增加過次數
        /// 增加過為true 未增加為false
        /// 避免重複得到次數
        /// </summary>
        /// <returns></returns>
        private bool CheckPocketLogExist(string orderNo)
        {
            var memoStr = string.Format("訂單編號{0}", orderNo);
            var log = clientPocketLogDataAccess.QueryByCondition(x => x.Memo == memoStr).SingleOrDefault();
            return log == null ? false : true;
        }

        private ClientPocketLog GeneratePocketLogModel(ClientPocket clientPocket, Product product, string orderNo)
        {
            return new ClientPocketLog()
            {
                PocketId = clientPocket.PocketId,
                ClientId = clientPocket.ClientId,
                IncreaseAmount = product.PocketPoint,
                TransactionId = (int)TransactionType.Purchase,
                Memo = "訂單編號" + orderNo,
                CreateDateTime = DateTime.UtcNow
            };
        }

        /// <summary>
        /// VACC為ATM 轉帳(非即時交易付款)
        /// 完成取號後，將結果導回商店設定的 CustomerURL 頁面。
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public Optional<OrderResultViewModel> UpdateOrderByVACC(TradeInfoResponse model)
        {
            return logger.Transaction(() =>
            {
                var order = dataAccess.QueryByCondition(x => x.OrderNo == model.Result.MerchantOrderNo).Single();

                order.PaymentTypeId = GeneralConstType.GetPaymentTypeListId(model.Result.PaymentType);

                if (model.Status == "SUCCESS")
                {
                    order.OrderStatusTypeId = OrderStatusTypeCode.Pending;     //回傳狀態：待轉帳
                    order.TradeNo = model.Result.TradeNo;     //智付通交易序號
                    order.ExpireDatetime = TimeZoneFactory.GetUtcTimeByZoneInfo(DateTime.Parse(model.Result.ExpireDate), "Taipei");     //繳費截止日期
                    order.BankCode = model.Result.BankCode;     //金融機構代碼
                    order.CodeNo = model.Result.CodeNo;     //繳費代碼
                    order.ReceiptDatetime = DateTime.UtcNow;
                    order = GenerateSharedRewardStatus(order); //修改分潤狀態

                    AutoGenerateClientPocket(order);
                }
                else
                {
                    order.OrderStatusTypeId = OrderStatusTypeCode.Fail;     //回傳狀態：交易失敗
                }

                var result = AutoMapperInstance.ConvertModel<Order, OrderResultViewModel>(order);
                result.PaymentType = GetPaymentType(order.PaymentTypeId);
                result.OrderStatusType = GetOrderStatusType(order.OrderStatusTypeId);
                result.ExpireDatetime = TimeZoneFactory.GetTimeByZoneInfo(order.ExpireDatetime, "Taipei");
                result.Status = (model.Status == "SUCCESS" ? "交易成功" : "交易失敗");
                dataAccess.Update(order);
                return Optional<OrderResultViewModel>.Ok(result);
            });
        }

        public Optional<PurchaseOrderDetailViewModel> Detail(string orderNo)
        {
            return logger.Transaction(() =>
            {
                Order order = dataAccess.QueryByCondition(x => x.OrderNo == orderNo).Single();

                var vm = AutoMapperInstance.ConvertModel<Order, PurchaseOrderDetailViewModel>(order);
                vm.ClientAccount = GetClientAccount(order.AppointedClientId);
                vm.ClientName = GetClientName(order.AppointedClientId);
                vm.PaymentType = (order.PaymentTypeId == null ? null : order.PaymentType.TypeName);
                vm.OrderStatusType = order.OrderStatusType.TypeName;
                vm.CreateDatetime = TimeZoneFactory.GetTimeByZoneInfo(order.CreateDatetime, timeZone);
                if (order.ExpireDatetime != null)
                    vm.ExpireDatetime = TimeZoneFactory.GetTimeByZoneInfo(order.ExpireDatetime.Value, timeZone);
                vm.ReceiptDatetime = TimeZoneFactory.GetTimeByZoneInfo(order.ReceiptDatetime.Value, timeZone);
                vm.DealerClientAccount = GetClientAccount(order.DealerClientId);
                vm.DealerClientName = GetClientName(order.DealerClientId);
                vm.UpperLayerDealerClientAccount = GetParentClientAccount(order.DealerClientId);
                vm.UpperLayerDealerClientName = GetParentClientName(order.DealerClientId);
                vm.SharedRewardStatus = order.SharedRewardStatus.TypeName;
                vm.InvoiceMemo = order.InvoiceMemo;
                return Optional<PurchaseOrderDetailViewModel>.Ok(vm);
            });
        }

        public Dictionary<string, long> StatusList()
        {
            Dictionary<string, long> statusDic = new Dictionary<string, long>();
            var statusList = sharedRewardStatusDataAccess.QueryByCondition(x => true).ToList();
            foreach (var status in statusList)
            {
                statusDic.Add(status.TypeName, status.Id);
            }
            return statusDic;
        }

        /// <summary>
        /// 更新範圍內已付款但未分潤的訂單
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        public Optional<string> UpdateStatus(PurchaseOrderUpdateStatusViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                vm.LowerId = GetOrderId(vm.LowerOrderNo);
                vm.UpperId = GetOrderId(vm.UpperOrderNo);

                var result = dataAccess.QueryByCondition(OrderListFilter(vm)).ToList();

                for (int i = 0; i < result.Count(); i++)
                {
                    result[i].SharedRewardStatusId = vm.Status;
                    UpdateSharedRewardStatus(result[i], vm.Status);
                }

                dataAccess.Update(result);

                return Optional<string>.Ok("success");
            });
        }

        public Optional<PurchaseOrderUpdateOneStatusViewModel> UpdateOneStatus(string orderNo)
        {
            return logger.Transaction<PurchaseOrderUpdateOneStatusViewModel>(() =>
            {
                PurchaseOrderUpdateOneStatusViewModel vm = new PurchaseOrderUpdateOneStatusViewModel();
                var order = dataAccess.QueryByCondition(x => x.OrderNo == orderNo).SingleOrDefault();
                if (order != null)
                {
                    vm = AutoMapperInstance.ConvertModel<Order, PurchaseOrderUpdateOneStatusViewModel>(order);
                    return Optional<PurchaseOrderUpdateOneStatusViewModel>.Ok(vm);
                }
                return Optional<PurchaseOrderUpdateOneStatusViewModel>.Error("查無此訂單");
            });
        }

        public Optional<string> UpdateOneStatus(PurchaseOrderUpdateOneStatusViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                var order = dataAccess.QueryByCondition(x => x.OrderNo == vm.OrderNo).SingleOrDefault();
                if (order != null)
                {
                    order.SharedRewardStatusId = vm.Status;
                    dataAccess.Update(order);

                    UpdateSharedRewardStatus(order, vm.Status);

                    return Optional<string>.Ok("success");
                }
                return Optional<string>.Error("查無此訂單");
            });
        }

        private void UpdateSharedRewardStatus(Order order, int status)
        {
            List<SharedRewardRecord> records = new List<SharedRewardRecord>();
            records = GetSharedRecordList(order, status, records);

            foreach (var record in records)
            {
                record.SharedRewardStatusId = status;
                record.UpdateDateTime = DateTime.UtcNow;
            }
            sharedRewardRecordDataAccess.Update(records);
        }

        private List<SharedRewardRecord> GetSharedRecordList(Order order, int status, List<SharedRewardRecord> records)
        {
            if (status == SharedRewardStatusCode.Done || status == SharedRewardStatusCode.ALLFail) //分潤完成 或 皆失敗
            {
                records = sharedRewardRecordDataAccess.QueryByCondition(x => x.OrderNo == order.OrderNo).ToList();
            }

            if (status == SharedRewardStatusCode.UpperFail) //上層失敗
            {
                using (ClientServant s = new ClientServant())
                {
                    var UpperLayerDealerClientId = s.clientGetUpperLayerDealerClientId(order.DealerClientId.Value);
                    records = sharedRewardRecordDataAccess.QueryByCondition(x => x.OrderNo == order.OrderNo && x.ClientId == UpperLayerDealerClientId).ToList();
                }
            }

            if (status == SharedRewardStatusCode.DealerFail) //下層失敗
            {
                records = sharedRewardRecordDataAccess.QueryByCondition(x => x.OrderNo == order.OrderNo && x.ClientId == order.DealerClientId).ToList();
            }

            return records;
        }
        
        /// <summary>
        /// 取出範圍內已付款但未分潤的訂單
        /// </summary>
        /// <returns></returns>
        private Expression<Func<Order, Boolean>> OrderListFilter(PurchaseOrderUpdateStatusViewModel vm)
        {
            var nonDone = (int)SharedRewardStatusCode.NonDone; //未分潤
            var paid = (int)OrderStatusTypeCode.Paid; //已付款
            return x => x.Id >= vm.LowerId & x.Id <= vm.UpperId & x.SharedRewardStatusId == nonDone & x.OrderStatusTypeId == paid;
        }

        /// <summary>
        /// 取出所有已付款但須分潤的訂單
        /// </summary>
        /// <returns></returns>
        private Expression<Func<Order, Boolean>> ReportListFilter()
        {
            using (SharedRewardServant servant = new SharedRewardServant())
            {
                var dueDateTime = servant.GetDueDateTime(); //這個月20號為訂單截止日
                var Done = (int)SharedRewardStatusCode.Done; //已分潤
                var NoNeed = (int)SharedRewardStatusCode.NoNeed; //無須分潤
                var paid = (int)OrderStatusTypeCode.Paid; //已付款
                return x => true & x.PaymentTypeId != null && x.OrderStatusTypeId == paid
                && x.SharedRewardStatusId != Done && x.SharedRewardStatusId != NoNeed
                && x.CreateDatetime <= dueDateTime;
            }
        }

        /// <summary>
        /// 驗證訂單編號是否存在
        /// </summary>
        /// <param name="orderNo">訂單編號</param>
        /// <returns></returns>
        public VOptional<bool> HasOrderNo(string orderNo)
        {
            var order = dataAccess.QueryByCondition(m => m.OrderNo == orderNo).SingleOrDefault();
            bool result = (order != null ? true : false);
            return VOptional<bool>.Ok(result);
        }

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

        private long GetOrderId(string orderNo)
        {
            var order = dataAccess.QueryByCondition(x => x.OrderNo == orderNo).Single();
            return order.Id;
        }

        private string GetParentClientName(long? clientId)
        {
            var client = clientDataAccess.QueryByCondition(x => x.ClientId == clientId).SingleOrDefault();
            if (client != null)
                return GetClientName(client.ParentClientId);
            return null;
        }

        private long? GetParentClientId(long? clientId)
        {
            var client = clientDataAccess.QueryByCondition(x => x.ClientId == clientId).SingleOrDefault();
            if (client != null)
                return client.ParentClientId;
            return null;
        }
        private string GetParentClientAccount(long? clientId)
        {
            var client = clientDataAccess.QueryByCondition(x => x.ClientId == clientId).SingleOrDefault();
            if (client != null)
                return GetClientAccount(client.ParentClientId.Value);
            return null;
        }

        private string GetClientAccount(long? clientId)
        {
            var client = clientDataAccess.QueryByCondition(x => x.ClientId == clientId).SingleOrDefault();
            if (client != null)
                return client.Account;
            return null;
        }

        private string GetClientName(long? clientId)
        {
            var client = clientDataAccess.QueryByCondition(x => x.ClientId == clientId).SingleOrDefault();
            if (client != null)
                return client.Name;
            return null;
        }

        private string GetPaymentType(int? typeId)
        {
            var type = paymentTypeDataAccess.QueryByCondition(x => x.Id == typeId).SingleOrDefault();
            if (type != null)
                return type.TypeName;
            return null;
        }

        private string GetOrderStatusType(int? typeId)
        {
            var type = orderStatusTypeDataAccess.QueryByCondition(x => x.Id == typeId).SingleOrDefault();
            if (type != null)
                return type.TypeName;
            return null;
        }


        public Optional<PurchaseOrderInvoiceViewModel> CreateInvoice(string orderNo)
        {
            return logger.Transaction<PurchaseOrderInvoiceViewModel>(() =>
            {
                PurchaseOrderInvoiceViewModel vm = new PurchaseOrderInvoiceViewModel();
                var order = dataAccess.QueryByCondition(x => x.OrderNo == orderNo).SingleOrDefault();
                if (order != null)
                {
                    vm.OrderNo = order.OrderNo;
                    vm.InvoiceMemo = order.InvoiceMemo;
                    return Optional<PurchaseOrderInvoiceViewModel>.Ok(vm);
                }
                return Optional<PurchaseOrderInvoiceViewModel>.Error("Order not found");

            });
        }


        public Optional<string> CreateInvoice(PurchaseOrderInvoiceViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                var order = dataAccess.QueryByCondition(x => x.OrderNo == vm.OrderNo).SingleOrDefault();
                if (order != null)
                {
                    order.InvoiceMemo = vm.InvoiceMemo;
                    dataAccess.Update(order);
                    return Optional<string>.Ok("Success");
                }
                return Optional<string>.Error("Order not found");
            });
        }

        public void Dispose()
        {
            if (dataAccess != null)
            {
                dataAccess.Dispose();
            }
            if (clientDataAccess != null)
            {
                clientDataAccess.Dispose();
            }
            if (paymentTypeDataAccess != null)
            {
                paymentTypeDataAccess.Dispose();
            }
            if (orderStatusTypeDataAccess != null)
            {
                orderStatusTypeDataAccess.Dispose();
            }
            if (sharedRewardStatusDataAccess != null)
            {
                sharedRewardStatusDataAccess.Dispose();
            }
            if (clientPocketDataAccess != null)
            {
                clientPocketDataAccess.Dispose();
            }
            if (clientPocketLogDataAccess != null)
            {
                clientPocketLogDataAccess.Dispose();
            }
            if (sharedRewardRecordDataAccess != null)
            {
                sharedRewardRecordDataAccess.Dispose();
            }
        }
    }
}
