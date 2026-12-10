using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using Binodata.IoT.Library.Helper;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Format.DateFormat;
using Cocoma.Member.Entities;
using Cocoma.ClawApp.Business.Common;
using Cocoma.ClawApp.Business.Common.Web;
using Cocoma.ClawApp.Business.ViewModels.Web;
using Cocoma.ClawApp.Business.CoreBusiness.MascotProductLog.ViewModels;
using AutoMapper;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using System.Net;
using System.Text;
using Binodata.IoT.Library.NetWork.Http;
using System.IO;
using Newtonsoft.Json;

namespace Cocoma.ClawApp.Business.CoreBusiness.MascotProductLog
{
    public class MascotProductLogServant : IDisposable
    {
        private COCOMA_MEMBER_DBEntities DbModel;
        private Binodata.IoT.Cocoma.Entities.EF.BINODATA_IOT_COCOMAEntities iotDbModel;

        private const string AZURE_PICTURE_BASE_URL = "http://pic.cocomen-iot.com/upload/";

        public MascotProductLogServant()
        {
            initial();
        }

        private void initial()
        {
            DbModel = new COCOMA_MEMBER_DBEntities();
            iotDbModel = new Binodata.IoT.Cocoma.Entities.EF.BINODATA_IOT_COCOMAEntities();
        }

        /// <summary>
        /// 內購項目記錄-取得未確認訂單列表
        /// </summary>
        /// <param name="memberId">會員編號</param>
        /// <returns></returns>
        public MascotResult<List<MascotProductLogPurchaseVm>> IsConsumptionPurchaseSuccess(string appCode, long memberId)
        {
            var result = new MascotResult<List<MascotProductLogPurchaseVm>>();

            var data = DbModel.MascotProductLog.Where(x => x.MemberId.Equals(memberId) && x.AppCode.Equals(appCode) && !x.IsPurchaseFinish).Select(x => new MascotProductLogPurchaseVm
            {
                LogId = x.LogId,
                PurchaseToken = x.PurchaseToken
            });

            result.ResultCode = 0;
            result.ResultMessage = string.Empty;
            result.Valid = true;
            result.Value = data.ToList();
            return result;
        }

        /// <summary>
        /// 內購項目記錄-列表
        /// </summary>
        /// <param name="query">分頁參數</param>
        /// <param name="memberId">會員編號</param>
        /// <returns></returns>
        public MascotResult<PageResult<MascotProductLogVm>> GetLogList(QueryVm query, long memberId)
        {
            var result = new MascotResult<PageResult<MascotProductLogVm>>();

            var mascotProductData = DbModel.MascotProduct.Include(x => x.MascotPhoto).ToList();

            var data = DbModel.MascotProductLog
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedDate)
                .Where(x => x.IsEnabled && x.MemberId == memberId)
                .AsEnumerable()
                .Select(x => new MascotProductLogVm()
                {
                    LogId = x.LogId,
                    MemberId = x.MemberId,
                    MemberAccount = x.MemberAccount,
                    MemberName = x.MemberName,
                    OrderId = x.OrderId,
                    OrderDate = x.OrderDate.ToString("yyyyMMddHHmm"),
                    ProductId = x.ProductId,
                    Name = mascotProductData.Where(mp => mp.ProductId == x.ProductId).Select(mp => mp.Title).FirstOrDefault(),
                    Photo = mascotProductData.Where(mp => mp.ProductId == x.ProductId && mp.PhotoId.HasValue).Select(mp => new CodeNameVm()
                    {
                        Code = AZURE_PICTURE_BASE_URL + mp.MascotPhoto.ControllerName + "/" + mp.PhotoId.Value + mp.MascotPhoto.ExtensionName,
                        Name = mp.MascotPhoto.FileName
                    }).FirstOrDefault(),
                    Price = x.Price,
                    CurrencyCode = x.CurrencyCode,
                    PayStatus = x.PayStatus,
                    PayNote = x.PayNote,
                    AppCode = x.AppCode,
                    AppProductId = x.AppProductId
                });

            //test
            CheckPurchaseStatus("cocomen_level1_33point", "olnpflkeoccionackpmfflgg.AO-J1Oy0aBnI5UztbL1bORg3ERyGyR4QYOBKYHvlhJtD9cWP96ifLYWEF5LBlSjMlhgMYosd4YFhwKQgsm7D7nUybenJDs1LXpb3HEPFGOYcfUeqRTquFYzOTm1pRoB9VhiksOGkAnRx");

            result.ResultCode = 0;
            result.ResultMessage = string.Empty;
            result.Valid = true;
            result.Value = QueryHelper.ToPageResult(data.AsQueryable(), query);
            return result;
        }

        /// <summary>
        /// 訂單成立
        /// </summary>
        /// <param name="vmD">參數</param>
        /// <param name="memberId">會員編號</param>
        /// <returns></returns>
        public MascotResult<string> GetCreateSave(MascotProductLogCreateVm vmD, long memberId)
        {
            var result = new MascotResult<string>();
            try
            {
                var member = DbModel.Member.FirstOrDefault(m => m.MemberId == memberId);
                if (member == null)
                {
                    result.Valid = false;
                    result.ResultCode = -1;
                    result.ResultMessage = "查無目前使用者";
                    return result;
                }

                var data = new Member.Entities.MascotProductLog();
                data.LogId = Guid.NewGuid();
                data.MemberId = member.MemberId;
                data.MemberAccount = member.Account;
                data.MemberName = member.Name;
                data.OrderId = vmD.OrderId;
                data.OrderDate = DateTime.UtcNow.ToTaipeiTime();
                data.ProductId = vmD.ProductId;
                data.Price = vmD.Price;
                data.CurrencyCode = vmD.CurrencyCode;
                data.PayStatus = 0;
                data.PayNote = string.Empty;
                data.AppCode = vmD.AppCode;
                data.AppProductId = vmD.AppProductId;
                data.PurchaseToken = vmD.PurchaseToken;
                data.IsPurchaseFinish = false;
                data.CreatedBy = member.Name;
                data.CreatedDate = DateTime.UtcNow.ToTaipeiTime();
                data.UpdatedBy = member.Name;
                data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();
                data.IsEnabled = true;

                if (vmD.Price <= 0)
                {
                    data.PayStatus = 4;
                }

                member.MemberMarkDetail.DepositRecordRemind = true;
                DbModel.MascotProductLog.Add(data);
                DbModel.SaveChanges();



                if (vmD.Price > 0)
                {
                    if (CheckPurchaseStatus(vmD.AppProductId, vmD.PurchaseToken) || vmD.AppCode == "AppStore")
                    {
                        var product = DbModel.VIPPackInfo.FirstOrDefault(p => p.ProductId == vmD.ProductId);
                        if (product != null)
                        {
                            //VIP次數
                            var valid = CreateVIPUpgradeSave(product, member.MemberId);

                            if (!valid.Valid)
                            {
                                return valid;
                            }

                        }
                        else
                        {
                            // 增加次數
                            var createPocketAmount = GetCreatePocketAmountSave(member.MemberId, vmD.ProductId);
                            if (createPocketAmount.Valid)
                            {
                                GetCreateDepositTaskSave(createPocketAmount.Value);
                            }
                        }
                    }
                }

                result.Value = data.LogId.ToString();
                result.Valid = true;
                result.ResultCode = 0;
                result.ResultMessage = "訂單已成立";
            }
            catch (Exception e)
            {
                result.Valid = false;
                result.ResultCode = -1;
                result.ResultMessage = e.Message;
            }
            return result;
        }

        public MascotResult<string> CreateVIPUpgradeSave(VIPPackInfo sample, long memberId)
        {
            var result = new MascotResult<string>();
            try
            {
                var product = DbModel.MascotProduct.FirstOrDefault(p => p.ProductId == sample.ProductId);
                if (product == null)
                {
                    result.Valid = false;
                    result.ResultCode = -1;
                    result.ResultMessage = "查無內購項目";
                    return result;
                }

                var member = DbModel.Member.FirstOrDefault(m => m.MemberId == memberId);
                if (member == null)
                {
                    result.Valid = false;
                    result.ResultCode = -1;
                    result.ResultMessage = "查無目前使用者";
                    return result;
                }

                var createdatetime = DateTime.UtcNow.ToTaipeiTime();
                var taskguid = Guid.NewGuid();
                var availabledatetime = createdatetime;
                var check = false;

                //判斷是否還有vip資格
                if (DbModel.VIPDepositTask.Any(t => t.AvailableDateTime > createdatetime && t.Account == member.Account))
                {
                    //有vip資格
                    availabledatetime = DbModel.VIPDepositTask.Where(t => t.Account == member.Account).OrderByDescending(t => t.AvailableDateTime).FirstOrDefault().AvailableDateTime.AddDays(1);
                }
                else
                {
                    //判斷vip資格是否在最後一天
                    if (DbModel.VIPDepositTask.Any(t => t.Account == member.Account
                    && t.AvailableDateTime.Year == createdatetime.Year
                    && t.AvailableDateTime.Month == createdatetime.Month
                    && t.AvailableDateTime.Day == createdatetime.Day))
                    {
                        //vip資格在最後一天，並在當天購買新vip，所以順延一天
                        availabledatetime = createdatetime.AddDays(1);
                    }
                    else
                    {
                        check = true;
                        var pocket = DbModel.MemberPocket.Where(m => m.MemberId == member.MemberId && m.CurrencyId == (int)CurrencyType.SystemPoint).FirstOrDefault();
                        var originalamount = pocket.Amount;
                        if (pocket.Amount < product.PocketAmount)
                        {
                            pocket.Amount = product.PocketAmount;
                            pocket.UpdateDateTime = DateTime.UtcNow.ToTaipeiTime();
                            DbModel.MemberPocketLog.Add(new MemberPocketLog
                            {
                                PocketId = pocket.PocketId,
                                MemberId = member.MemberId,
                                IncreaseAmount = product.PocketAmount - originalamount,
                                TransactionId = (int)TransactionType.VirtualGameStorePoint,
                                Memo = "內購VIP(補滿水位次數)",
                                CreateDateTime = DateTime.UtcNow
                            });
                            DbModel.SaveChanges();
                        }

                    }
                }

                for (int i = 0; i < 30; i++)
                {
                    DbModel.VIPDepositTask.Add(new VIPDepositTask
                    {
                        Id = Guid.NewGuid(),
                        TaskGuid = taskguid,
                        Account = member.Account,
                        Status = check,
                        MackUpStatus = false,
                        Deposit = product.PocketAmount,
                        ProductId = product.ProductId,
                        CreateDateTime = createdatetime,
                        UpdateDateTime = createdatetime,
                        AvailableDateTime = availabledatetime
                    });
                    check = false;
                    availabledatetime = availabledatetime.AddDays(1);
                    DbModel.SaveChanges();
                }

                result.Value = taskguid.ToString();
                result.Valid = true;
                result.ResultCode = 0;
                result.ResultMessage = "任務已成立";

            }
            catch (Exception e)
            {
                result.Valid = false;
                result.ResultCode = -1;
                result.ResultMessage = e.Message;
            }
            return result;
        }

        /// <summary>
        /// 訂單成立後，增加次數
        /// </summary>
        /// <param name="memberId">會員編號</param>
        /// <param name="productId">內購項目編號</param>
        /// <returns></returns>
        public MascotResult<MemberPocketVm> GetCreatePocketAmountSave(long memberId, Guid productId)
        {
            var result = new MascotResult<MemberPocketVm>();
            try
            {
                var memberPocket = new MemberPocketVm();

                // 會員管理
                var member = DbModel.Member.FirstOrDefault(m => m.MemberId == memberId);
                if (member == null)
                {
                    result.Valid = false;
                    result.ResultCode = -1;
                    result.ResultMessage = "查無目前使用者";
                    return result;
                }

                // 內購項目
                var mascotProductData = DbModel.MascotProduct.Find(productId);
                if (mascotProductData == null)
                {
                    result.Valid = false;
                    result.ResultCode = -1;
                    result.ResultMessage = "查無內購項目";
                    return result;
                }

                // 次數
                var data = DbModel.MemberPocket.Where(x => x.MemberId == memberId && x.CurrencyId == 4).FirstOrDefault();
                if (data != null)
                {
                    data.Amount += mascotProductData.PocketAmount;
                    data.UpdateDateTime = DateTime.UtcNow.ToTaipeiTime();

                    DbModel.SaveChanges();
                }
                else
                {
                    var memberPocketData = new MemberPocket();
                    memberPocketData.MemberId = memberId;
                    memberPocketData.CurrencyId = 4;
                    memberPocketData.Amount = mascotProductData.PocketAmount;
                    memberPocketData.CreateDateTime = DateTime.UtcNow.ToTaipeiTime();
                    memberPocketData.UpdateDateTime = DateTime.UtcNow.ToTaipeiTime();

                    DbModel.MemberPocket.Add(memberPocketData);
                    DbModel.SaveChanges();
                }

                memberPocket.MemberAccount = member.Account;
                memberPocket.MemberName = member.Name;
                memberPocket.Amount = mascotProductData.PocketAmount;

                result.Value = memberPocket;

                result.Valid = true;
                result.ResultCode = 0;
            }
            catch (Exception e)
            {
                result.Valid = false;
                result.ResultCode = -1;
                result.ResultMessage = e.Message;
            }
            return result;
        }

        /// <summary>
        /// 增加次數記錄
        /// </summary>
        /// <param name="vmD">pocketId、會員編號、數量</param>
        /// <returns></returns>
        public MascotResult<string> GetCreateDepositTaskSave(MemberPocketVm vmD)
        {
            var result = new MascotResult<string>();
            try
            {
                var clientData = DbModel.Client.Find(1);

                var data = new DepositTask();
                data.TaskId = DateTime.UtcNow.Ticks.ToString();
                data.TaskGUID = Guid.NewGuid();
                data.DepositTypeId = 0;
                data.MemberAccount = vmD.MemberAccount;
                data.StoreGUID = clientData.ClientGUID.Value;
                data.StatusId = 1;
                data.Deposit = vmD.Amount;
                data.Updator = vmD.MemberName;
                data.CreateDateTime = DateTime.UtcNow.ToTaipeiTime();
                data.UpdateDateTime = DateTime.UtcNow.ToTaipeiTime();
                data.CurrencyId = 4;

                DbModel.DepositTask.Add(data);
                DbModel.SaveChanges();

                result.Valid = true;
                result.ResultCode = 0;
            }
            catch (Exception e)
            {
                result.ResultMessage = e.Message;
            }
            return result;
        }

        /// <summary>
        /// 更新付款確認狀態
        /// </summary>
        /// <param name="logId">訂單紀錄編號</param>
        /// <returns></returns>
        public MascotResult<string> ConsumptionPurchase(Guid logId)
        {
            var result = new MascotResult<string>();
            try
            {
                var data = DbModel.MascotProductLog.Find(logId);
                if (data != null)
                {
                    data.IsPurchaseFinish = true;

                    DbModel.SaveChanges();

                    result.Value = data.LogId.ToString();
                    result.Valid = true;
                    result.ResultCode = 0;
                    result.ResultMessage = "付款確認已更新";
                }
                else
                {
                    result.Valid = false;
                    result.ResultCode = -1;
                    result.ResultMessage = "查無此訂單";
                    return result;
                }
            }
            catch (Exception e)
            {
                result.Valid = false;
                result.ResultCode = -1;
                result.ResultMessage = e.Message;
            }
            return result;
        }

        public bool CheckPurchaseStatus(string productid, string purchasetoken)
        {
            if(purchasetoken == null)
            {
                return false;
            }
            string result = "";
            string get_access_token_url = "https://accounts.google.com/o/oauth2/token";
            HttpWebRequest request = HttpWebRequest.Create(get_access_token_url) as HttpWebRequest;
            request.Timeout = 90 * 3000;
            request.Method = "Post";
            request.ContentType = "application/x-www-form-urlencoded";
            string postData = "grant_type=refresh_token&client_id=439706327880-feik1djrp8p8a2o871da5v3u8q9umobt.apps.googleusercontent.com&client_secret=TW3hM35gIuHil9Uy-xTW6O3Y&refresh_token=1//0ej6ngpBimP0CCgYIARAAGA4SNwF-L9Irqyp_3IZbUF3T5CBGKb3rJTcfFuEemLNYbMPi1zwg-BTBkMhYMutt70eefSnB5gYwEjY";
            byte[] dataStream = Encoding.UTF8.GetBytes(postData);
            request.ContentLength = dataStream.Length;
            using (Stream reqStream = request.GetRequestStream())
            {
                reqStream.Write(dataStream, 0, dataStream.Length);
            }

            using (WebResponse response = request.GetResponse())
            {
                StreamReader sr = new StreamReader(response.GetResponseStream());
                result = sr.ReadToEnd();
                sr.Close();
            }
            GetAccessToken accesstokenresult = JsonConvert.DeserializeObject<GetAccessToken>(result);

            string get_purchase_status_url = String.Format("https://www.googleapis.com/androidpublisher/v3/applications/com.bino.cocoma/purchases/products/{0}/tokens/{1}?access_token={2}", productid, purchasetoken.Trim(), accesstokenresult.access_token);
            request = HttpWebRequest.Create(get_purchase_status_url) as HttpWebRequest;
            request.Timeout = 90 * 3000;
            request.Method = "Get";
            request.ContentType = "application/x-www-form-urlencoded";
            using (WebResponse response = request.GetResponse())
            {
                StreamReader sr = new StreamReader(response.GetResponseStream());
                result = sr.ReadToEnd();
                sr.Close();
            }
            PurchaseStatus checkpurchasestatusresult = JsonConvert.DeserializeObject<PurchaseStatus>(result);

            if (checkpurchasestatusresult.acknowledgementState == 1 && checkpurchasestatusresult.consumptionState == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public class GetAccessToken
        {
            public string access_token { get; set; }
            public int expires_in { get; set; }
            public string scope { get; set; }
            public string token_type { get; set; }
        }

        public class PurchaseStatus
        {
            public string kind { get; set; }
            public long purchaseTimeMillis { get; set; }
            public int purchaseState { get; set; }
            public int consumptionState { get; set; }
            public string developerPayload { get; set; }
            public string orderId { get; set; }
            public int purchaseType { get; set; }
            public int acknowledgementState { get; set; }
        }
        ///// <summary>
        ///// 修改訂單狀態
        ///// </summary>
        ///// <param name="vmD">參數：LogId、</param>
        ///// <param name="memberId">會員編號</param>
        ///// <returns></returns>
        //public MascotResult<string> GetEditSave(MascotProductLogEditVm vmD, long memberId)
        //{
        //    var result = new MascotResult<string>();
        //    try
        //    {
        //        var member = DbModel.Member.FirstOrDefault(m => m.MemberId == memberId);
        //        if (member == null)
        //        {
        //            result.Valid = false;
        //            result.ResultCode = -1;
        //            result.ResultMessage = "查無目前使用者";
        //            return result;
        //        }

        //        var data = DbModel.MascotProductLog.Find(vmD.LogId);
        //        if (data != null)
        //        {
        //            data.OrderId = vmD.OrderId;
        //            data.PayStatus = vmD.PayStatus;
        //            data.PayNote = vmD.PayNote;
        //            data.UpdatedBy = member.Name;
        //            data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();

        //            DbModel.SaveChanges();

        //            result.Value = data.LogId.ToString();
        //            result.Valid = true;
        //            result.ResultCode = 0;
        //            result.ResultMessage = "付款狀態，已更新完成";
        //        }
        //        else
        //        {
        //            result.Valid = false;
        //            result.ResultCode = -1;
        //            result.ResultMessage = "查無此訂單，請重新操作";
        //            return result;
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        result.Valid = false;
        //        result.ResultCode = -1;
        //        result.ResultMessage = e.Message;
        //    }
        //    return result;
        //}

        /// <summary>
        /// 取得會員資料
        /// </summary>
        /// <param name="phone">phone</param>
        /// <returns></returns>
        public Member.Entities.Member GetMemberByAccount(string phone)
        {
            return DbModel.Member.FirstOrDefault(m => m.Account == phone);
        }

        #region IDisposable Support

        private bool disposedValue = false; // 偵測多餘的呼叫

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: 處置受控狀態 (受控物件)。
                }

                DbModel.Dispose();
                DbModel = null;
                // TODO: 釋放非受控資源 (非受控物件) 並覆寫下方的完成項。
                // TODO: 將大型欄位設為 null。

                disposedValue = true;
            }
        }

        // TODO: 僅當上方的 Dispose(bool disposing) 具有會釋放非受控資源的程式碼時，才覆寫完成項。
        ~MascotProductLogServant()
        {
            // 請勿變更這個程式碼。請將清除程式碼放入上方的 Dispose(bool disposing) 中。
            Dispose(false);
        }

        // 加入這個程式碼的目的在正確實作可處置的模式。
        public void Dispose()
        {
            // 請勿變更這個程式碼。請將清除程式碼放入上方的 Dispose(bool disposing) 中。
            Dispose(true);
            // TODO: 如果上方的完成項已被覆寫，即取消下行的註解狀態。
            GC.SuppressFinalize(this);
        }
        #endregion        
    }


}
