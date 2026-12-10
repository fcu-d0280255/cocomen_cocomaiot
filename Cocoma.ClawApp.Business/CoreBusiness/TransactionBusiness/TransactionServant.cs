using System;
using System.Collections.Generic;
using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness.ViewModel;
using Cocoma.ClawApp.Business.DBBusiness;
using NLog;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.Extension;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.HomeBusiness.ViewModels;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.Member.Entities;
using System.Web.Mvc;
using Binodata.IoT.Library.Helper;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Cocoma.ClawApp.Business.Common;
using Cocoma.ClawApp.Business.CoreBusiness.Service;
using System.IO;
using System.Web;
using System.Web.Configuration;
using System.Transactions;
using Binodata.ClawDevice.Management.Business.Security;
using System.IO.Compression;
using System.Net.Mail;
using System.Net;

namespace Cocoma.ClawApp.Business.CoreBusiness.TransactionBusiness
{
    public class TransactionServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        private string filePath = WebConfigurationManager.AppSettings["ClientURL"];

        public TransactionServant(UserInfo userInfo)
        {
            user = userInfo;
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
        }
        public TransactionServant()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
        }

        public void Dispose()
        {
        }

        public int GetCurrencyId(int transactionId)
        {
            return TransactionRecord.First(m => m.TransactionId == transactionId).CurrencyId;
        }

        public Optional<string> Transfer(TransferViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                int transactionId = int.Parse(vm.TransactionId);
                int currencyId = GetCurrencyId(transactionId);

                //取得次數口袋以及Client 名稱
                var userClientPocList = ClientRecord.First<ClientPocectExtend>(m => m.ClientId == user.ClientId, (entity, tmp) =>
                {
                    tmp.ClientPocketList = entity.ClientPocket.ToList();//FirstOrDefault(m => m.CurrencyId == currencyId)
                    tmp.Name = entity.Name;
                });
                //本次移轉需使用的口袋
                var userClientPoc = userClientPocList.ClientPocketList.FirstOrDefault(m => m.CurrencyId == currencyId);

                //取得次數口袋以及Client 名稱
                var tragetClientPocList = ClientRecord.First<ClientPocectExtend>(m => m.Account == vm.Account, (entity, tmp) =>
                {
                    tmp.ClientPocketList = entity.ClientPocket.ToList();
                    tmp.Name = entity.Name;
                });
                //本次移轉需使用的口袋
                var targetClientPoc = tragetClientPocList.ClientPocketList.FirstOrDefault(m => m.CurrencyId == currencyId);

                if (userClientPocList.ClientPocketList.FirstOrDefault(m => m.CurrencyId == currencyId).Amount - vm.PockectAmount < 0)
                {
                    throw new Exception("The amount is not enough ");
                }

                //移轉扣次數
                ClientRecord.UpdateFirstEntity
                    (
                        m => m.ClientId == user.ClientId && m.ClientPocket.FirstOrDefault(e => e.CurrencyId == currencyId).Amount > 0,
                        entity =>
                        {
                            entity.ClientPocket.FirstOrDefault(m => m.CurrencyId == currencyId).Amount -= vm.PockectAmount;
                            entity.ClientPocket.FirstOrDefault(m => m.CurrencyId == currencyId).UpdateDateTime = DateTime.UtcNow;

                            entity.ClientPocketLog.Add(new ClientPocketLog { ClientId = userClientPoc.ClientId, PocketId = userClientPoc.PocketId, DecreaseAmount = vm.PockectAmount, CreateDateTime = DateTime.UtcNow, TransactionId = transactionId, Memo = tragetClientPocList.Name });
                        }
                    );
                //移轉收次數
                ClientRecord.UpdateFirstEntity
                    (
                        m => m.Account == vm.Account,
                        entity =>
                        {
                            entity.ClientPocket.FirstOrDefault(m => m.CurrencyId == currencyId).Amount += vm.PockectAmount;
                            entity.ClientPocket.FirstOrDefault(m => m.CurrencyId == currencyId).UpdateDateTime = DateTime.UtcNow;
                            entity.ClientPocketLog.Add(new ClientPocketLog { ClientId = targetClientPoc.ClientId, PocketId = targetClientPoc.PocketId, IncreaseAmount = vm.PockectAmount, CreateDateTime = DateTime.UtcNow, TransactionId = transactionId, Memo = userClientPocList.Name });
                        }
                    );
                return Optional<string>.Ok("Transaction has been done");
            });
        }

        public Optional<bool> DepositError(int deposit)
        {
            return logger.TryCatch(() =>
            {
                var result = false;
                int PurchaseType = (int)CurrencyType.PurchasePoint;
                var ClientDataAccess = new GenericDataAccess<Client>(unitofWork);
                Client client = ClientDataAccess.QueryByCondition(x => x.ClientId == user.ClientId).Single();
                var clientPurchaseDepositAmount = client.ClientPocket.FirstOrDefault(m => m.CurrencyId == PurchaseType);

                if (clientPurchaseDepositAmount != null && clientPurchaseDepositAmount.Amount >= deposit)
                {
                    result = true;
                }

                return Optional<bool>.Ok(result);
            });
        }

        public Optional<bool> CheckTransAccount(string account)
        {
            return logger.TryCatch(() =>
            {
                var result = true;

                var ClientDataAccess = new GenericDataAccess<Client>(unitofWork);
                Client client = ClientDataAccess.QueryByCondition(x => x.ClientId == user.ClientId).Single();
                Client transClient = ClientDataAccess.QueryByCondition(x => x.Account == account).Single();
                if (client.ClientType == ClientTypeCode.Dealer && transClient.ClientType == ClientTypeCode.Dealer)
                {
                    result = false;
                }

                return Optional<bool>.Ok(result);
            });
        }

        public Optional<string> GenerateDepositQRCode(CreateDepositQRCode vm)
        {
            return logger.TryCatch(() =>
            {
                var ClientDataAccess = new GenericDataAccess<Client>(unitofWork);
                Client client = ClientDataAccess.QueryByCondition(x => x.ClientId == user.ClientId).FirstOrDefault();
                //vm.Currency = client.ClientPocket.FirstOrDefault(m => m.CurrencyId != 3 && m.Amount > 0).CurrencyId;

                if (client.ClientType != 0)
                {
                    var result = DecreaseClientPocketAmount(vm, client);
                    if (!result)
                        return result;
                }
                AddDepositTask(vm, client);


                return Optional<string>.Ok("record has been inserted");
            });
        }

        public Optional<string> GenerateCoinQRCode(CreateCoinQRCode vm)
        {
            return logger.TryCatch(() =>
            {
                var ClientDataAccess = new GenericDataAccess<Client>(unitofWork);
                Client client = ClientDataAccess.QueryByCondition(x => x.ClientId == user.ClientId).Single();
                vm.Currency = (int)CurrencyType.CoinPoint;
                AddDepositTask(vm, client);
                //DecreaseClientPocketAmount(vm, client);

                return Optional<string>.Ok("record has been inserted");
            });
        }

        private Optional<string> DecreaseClientPocketAmount(CreateDepositQRCode vm, Client client)
        {
            int PurchaseType = (int)CurrencyType.PurchasePoint;
            var clientPocketDataAccess = new GenericDataAccess<ClientPocket>(unitofWork);
            var clientPocket = client.ClientPocket.Where(x => x.CurrencyId == PurchaseType).FirstOrDefault();
            int deposit = vm.Batch * vm.Deposit;
            if (clientPocket.Amount < deposit)
                return Optional<string>.Error("口袋次數不足");

            clientPocket.Amount -= deposit;
            clientPocketDataAccess.Update(clientPocket);

            return Optional<string>.Ok("");
        }

        private Optional<string> DecreaseClientPocketAmount(CreateCoinQRCode vm, Client client)
        {
            int PurchaseType = (int)CurrencyType.PurchasePoint;
            if (vm.Currency == PurchaseType)
            {
                UnitOfWorkFactory factory = new UnitOfWorkFactory();
                unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
                var clientPocketDataAccess = new GenericDataAccess<ClientPocket>(unitofWork);
                var clientPocket = client.ClientPocket.Where(x => x.CurrencyId == PurchaseType).FirstOrDefault();
                if (clientPocket.Amount < (vm.Deposit * vm.Batch))
                    return Optional<string>.Error("口袋次數不足");

                clientPocket.Amount -= (vm.Deposit * vm.Batch);

                clientPocketDataAccess.Update(clientPocket);
            }
            return Optional<string>.Ok("");
        }

        private void AddDepositTask(CreateDepositQRCode vm, Client client)
        {

            int ReviewStatus = GeneralConstType.GetAPPStatusTypeCode(APPstatusTypeName.Review);
            DateTime createTime = DateTime.UtcNow;

            int batch = vm.Batch;

            for (int i = 0; i < batch;)
            {
                List<DepositTask> list = new List<DepositTask>();
                UnitOfWorkFactory factory = new UnitOfWorkFactory();
                unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
                var DepositDataAccess = new GenericDataAccess<DepositTask>(unitofWork);
                for (int j = i; i < ((j + 100) < batch ? (j + 100) : batch);)
                {

                    DepositTask depositTask = AddDepositTask(vm, client, ReviewStatus, createTime);
                    list.Add(depositTask);
                    AddDepositTaskLog(ReviewStatus, depositTask);
                    i++;
                }
                DepositDataAccess.Add(list);
                DepositDataAccess.Dispose();
            }


        }

        private void AddDepositTask(CreateCoinQRCode vm, Client client)
        {

            int ReviewStatus = GeneralConstType.GetAPPStatusTypeCode(APPstatusTypeName.Review);
            DateTime createTime = DateTime.UtcNow;

            int batch = vm.Batch;

            for (int i = 0; i < batch;)
            {
                List<DepositTask> list = new List<DepositTask>();
                UnitOfWorkFactory factory = new UnitOfWorkFactory();
                unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
                var DepositDataAccess = new GenericDataAccess<DepositTask>(unitofWork);
                for (int j = i; i < ((j + 100) < batch ? (j + 100) : batch); i++)
                {
                    DepositTask depositTask = AddDepositTask(vm, client, ReviewStatus, createTime);
                    list.Add(depositTask);
                    AddDepositTaskLog(ReviewStatus, depositTask);
                }
                DepositDataAccess.Add(list);
                DepositDataAccess.Dispose();
            }

        }

        private DepositTask AddDepositTask(CreateCoinQRCode vm, Client client, int ReviewStatus, DateTime dateTime)
        {
            //var DepositDataAccess = new GenericDataAccess<DepositTask>(unitofWork);
            int SystemType = GeneralConstType.GetDepositTypeId(DepositTypeName.System);
            int DueTime = GeneralConstType.GetIniTableAmount(IniTableMemo.SystemDepositDueTime);

            DepositTask depositTask = new DepositTask();

            depositTask.TaskId = Guid.NewGuid().ToString();
            depositTask.TaskGUID = Guid.NewGuid();
            depositTask.DepositTypeId = SystemType;
            depositTask.StoreGUID = Guid.Parse(client.ClientGUID.ToString());
            depositTask.StatusId = ReviewStatus;
            depositTask.Deposit = vm.Deposit;
            depositTask.Updator = user.Account;
            depositTask.CreateDateTime = dateTime;
            depositTask.UpdateDateTime = DateTime.UtcNow;
            depositTask.DueDateTime = dateTime.AddDays(DueTime);
            depositTask.CurrencyId = (int)CurrencyType.CoinPoint;
            //DepositDataAccess.Add(depositTask);

            return depositTask;
        }


        private DepositTask AddDepositTask(CreateDepositQRCode vm, Client client, int ReviewStatus, DateTime dateTime)
        {
            //var DepositDataAccess = new GenericDataAccess<DepositTask>(unitofWork);
            int SystemType = GeneralConstType.GetDepositTypeId(DepositTypeName.System);
            int DueTime = GeneralConstType.GetIniTableAmount(IniTableMemo.SystemDepositDueTime);

            DepositTask depositTask = new DepositTask();

            depositTask.TaskId = Guid.NewGuid().ToString();
            depositTask.TaskGUID = Guid.NewGuid();
            depositTask.DepositTypeId = SystemType;
            depositTask.StoreGUID = Guid.Parse(client.ClientGUID.ToString());
            depositTask.StatusId = ReviewStatus;
            depositTask.Deposit = vm.Deposit;
            depositTask.Updator = user.Account;
            depositTask.CreateDateTime = dateTime;
            depositTask.UpdateDateTime = DateTime.UtcNow;
            depositTask.DueDateTime = dateTime.AddDays(DueTime);
            depositTask.CurrencyId = (int)CurrencyType.PurchasePoint;
            //DepositDataAccess.Add(depositTask);

            return depositTask;
        }

        private static void AddDepositTaskLog(int ReviewStatus, DepositTask depositTask)
        {
            DepositTaskLog depositTaskLog = new DepositTaskLog();

            depositTaskLog.LogId = Guid.NewGuid().ToString();
            depositTaskLog.StatusId = ReviewStatus;
            depositTaskLog.TaskId = depositTask.TaskId;
            depositTaskLog.CreateDateTime = DateTime.UtcNow;

            depositTask.DepositTaskLog.Add(depositTaskLog);
        }

        public Optional<string> Purchase(PurchaseViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                int transactionId = (int)TransactionType.Purchase;
                int currencyId = GetCurrencyId(transactionId);

                //取得次數口袋以及Client 名稱
                var userClientPocList = ClientRecord.First<ClientPocectExtend>(m => m.ClientId == user.ClientId, (entity, tmp) =>
                {
                    tmp.ClientPocketList = entity.ClientPocket.ToList();//FirstOrDefault(m => m.CurrencyId == currencyId)
                    tmp.Name = entity.Name;
                });
                //本次購買需使用的口袋
                var userClientPoc = userClientPocList.ClientPocketList.FirstOrDefault(m => m.CurrencyId == currencyId);


                /*
                 ToDo
                 還缺購買流程，目前直接補進購買次數
                 */

                //

                ClientRecord.UpdateFirstEntity
                    (
                        m => m.ClientId == user.ClientId,
                        entity =>
                        {
                            entity.ClientPocket.FirstOrDefault(m => m.CurrencyId == currencyId).Amount += vm.PockectAmount;
                            entity.ClientPocket.FirstOrDefault(m => m.CurrencyId == currencyId).UpdateDateTime = DateTime.UtcNow;

                            entity.ClientPocketLog.Add(new ClientPocketLog { ClientId = userClientPoc.ClientId, PocketId = userClientPoc.PocketId, IncreaseAmount = vm.PockectAmount, CreateDateTime = DateTime.UtcNow, TransactionId = transactionId });
                        }
                    );
                return Optional<string>.Ok("Purchase has been done");
            });
        }

        /// <summary>
        /// 驗證ViewModel
        /// </summary>
        /// <param name="mail">信箱</param>
        /// <param name="phone">電話</param>
        /// <returns></returns>
        public Optional<ModelStateDictionary> CheckViewModel(TransferViewModel vm)
        {
            return logger.CheckViewModel(modelState =>
            {
                var checkAccount = CheckTransAccount(vm.Account).Value;
                if (!checkAccount)
                {
                    modelState.AddModelError("ValidateException", "經銷商不可互相轉移次數");
                }

                int transactionId = int.Parse(vm.TransactionId);
                int currencyId = GetCurrencyId(transactionId);

                //取得次數口袋以及Client 名稱
                var userClientPocList = ClientRecord.First<ClientPocectExtend>(m => m.ClientId == user.ClientId, (entity, tmp) =>
                {
                    tmp.ClientPocketList = entity.ClientPocket.ToList();//FirstOrDefault(m => m.CurrencyId == currencyId)
                    tmp.Name = entity.Name;
                });
                //本次移轉需使用的口袋
                var userClientPoc = userClientPocList.ClientPocketList.FirstOrDefault(m => m.CurrencyId == currencyId);

                if (userClientPocList.ClientPocketList.FirstOrDefault(m => m.CurrencyId == currencyId).Amount - vm.PockectAmount < 0)
                {
                    modelState.AddModelError("ValidateException", "金額不足，請確認移轉次數");
                }
            });
        }

        public Optional<MemoryStream> GetQRCode(string text)
        {
            var encrypt = HttpContext.Current.Server.UrlEncode(text);
            //Optional<MemoryStream> result = QRCodeGenerator.GetQRCodeImage(text);
            string PageSwitchURL = filePath + encrypt;
            Optional<MemoryStream> result = QRCodeGenerator.GetQRCodeImage(PageSwitchURL);
            return result;
        }

        public MemoryStream GetQRCodeGuidByZip(Guid guid)
        {
            using (TransactionScope trans = new TransactionScope())
            {
                int index = 0;
                SymmetricEncryption servant = new SymmetricEncryption();
                string GetEncode = null;
                string title = null;
                List<Guid> list = new List<Guid>();

                var dateTime = DepositTaskRecord.Find<DepositTask>(x => x.TaskGUID == guid).Select(x => x.CreateDateTime).FirstOrDefault();
                var year = dateTime.Year;
                var month = dateTime.Month;
                var day = dateTime.Day;
                var hour = dateTime.Hour;
                var min = dateTime.Minute;
                var sec = dateTime.Second;

                var query = DepositTaskRecord.Find<DepositTask>(x =>
                x.CreateDateTime.Year == year
                && x.CreateDateTime.Month == month
                && x.CreateDateTime.Day == day
                && x.CreateDateTime.Hour == hour
                && x.CreateDateTime.Minute == min
                && x.CreateDateTime.Second == sec
                && x.StatusId == 0);

                string Memo = query.FirstOrDefault().CurrencyId == 1 || query.FirstOrDefault().CurrencyId == 2 || query.FirstOrDefault().CurrencyId == 4 ?
                "次數" + query.FirstOrDefault().Deposit + "次" : "晶幣" + query.FirstOrDefault().Deposit + "個";

                MemoryStream zipToOpen = new MemoryStream();
                using (var archive = new ZipArchive(zipToOpen, ZipArchiveMode.Create, true))
                {
                    foreach (var item in query)
                    {
                        list.Add((Guid)item.TaskGUID);

                        string filename = String.Format("{0}(QRCode)_{1}.jpg", title, index);
                        GetEncode = servant.Encrypt(item.TaskGUID.ToString());
                        var encrypt = HttpContext.Current.Server.UrlEncode(GetEncode);
                        string PageSwitchURL = filePath + encrypt;
                        Optional<MemoryStream> result = QRCodeGenerator.GetQRCodeImage(PageSwitchURL);
                        var zipArchiveEntry = archive.CreateEntry(filename, CompressionLevel.Fastest);
                        var data = result.Value.ToArray();
                        using (var zipStream = zipArchiveEntry.Open())
                        {
                            zipStream.Write(data, 0, data.Length);
                        }
                        index++;
                    }
                }
                GetQRCodeGuidToMail(list, Memo);
                trans.Complete();
                return zipToOpen;
            }

        }

        public void GetQRCodeGuidToMail(List<Guid> query, string Memo)
        {
            using (TransactionScope trans = new TransactionScope())
            {
                /**************產生加密過的TaskGUID*****************/
                SymmetricEncryption servant = new SymmetricEncryption();
                string GetEncode = null;
                string tempString = null;
                SmtpClient clientMail = new SmtpClient("smtp.gmail.com", 587);
                clientMail.EnableSsl = true;
                clientMail.Credentials = new NetworkCredential("gaussian1998@gmail.com", "cxnibfauxqwxaugi");
                /*("simon@cocomen-iot.com", "1q2w#E$R");*/
                /*************************************************/

                foreach (var item in query)
                {
                    /**************產生加密過的TaskGUID*****************/
                    GetEncode = servant.Encrypt(item.ToString());
                    var encrypt = HttpContext.Current.Server.UrlEncode(GetEncode);
                    tempString += filePath + encrypt + ",";
                    GetEncode = null;
                    /**************************************************/
                }
                //產生加密過的TaskGUID
                clientMail.Send("cocomentw@gmail.com", "cocomentw@gmail.com"
                   , "產生" + Memo + "QRcode提醒",
                   tempString);
                trans.Complete();
            }

        }
    }
}
