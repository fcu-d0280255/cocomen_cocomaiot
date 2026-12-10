using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.Common;
using Cocoma.Member.Entities;
using Binodata.IoT.Cocoma.Entities.EF;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotProductLog;

namespace Cocoma.ClawApp.Services.AdminWeb
{
    /// <summary>
    /// 吉祥物內購項目-訂單
    /// </summary>
    public class MascotProductLogService : BaseService<MascotProductLog>, IMascotProductLogService
    {
        /// <summary>
        /// service
        /// </summary>
        /// <param name="dbModel">dbmodel</param>
        public MascotProductLogService(COCOMA_MEMBER_DBEntities dbModel, BINODATA_IOT_COCOMAEntities iotDbModel)
            : base(dbModel, iotDbModel)
        {

        }

        /// <summary>
        /// 取得目前購買紀錄出現過的幣別
        /// </summary>
        /// <returns></returns>
        public List<string> GetCurrencyCodeList()
        {
            return DbModel.MascotProductLog
                .AsNoTracking()
                .OrderBy(x => x.CurrencyCode)
                .Select(x => x.CurrencyCode)
                .Distinct()
                .ToList();
        }

        /// <summary>
        /// 付款狀態-0:未付款；1:已付款；2:付款失敗；3:已退款
        /// </summary>
        /// <returns></returns>
        public List<MascotProductLogPayStatusVm> GetPayStatusList()
        {
            var payStatusList = new List<MascotProductLogPayStatusVm>();
            payStatusList.Add(new MascotProductLogPayStatusVm { PayStatusId = 0, Name = "未付款" });
            payStatusList.Add(new MascotProductLogPayStatusVm { PayStatusId = 1, Name = "已付款" });
            payStatusList.Add(new MascotProductLogPayStatusVm { PayStatusId = 2, Name = "付款失敗" });
            payStatusList.Add(new MascotProductLogPayStatusVm { PayStatusId = 3, Name = "已退款" });
            payStatusList.Add(new MascotProductLogPayStatusVm { PayStatusId = 4, Name = "付款異常" });
            return payStatusList;
        }

        /// <summary>
        /// list by user
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        public PageResult<MascotProductLogByUserVm> GetListByUser(MascotProductLogByUserSearchVm search)
        {
            var data = DbModel.MascotProductLog
                .AsNoTracking()
                .OrderByDescending(x => x.MemberId)
                .Where(x => x.IsEnabled);

            // search MascotProduct data
            if (!string.IsNullOrEmpty(search.KeyWord))
            {
                data = data.Where(x => x.MemberId.ToString().Contains(search.KeyWord)
                                    || x.MemberAccount.Contains(search.KeyWord)
                                    || x.MemberName.Contains(search.KeyWord)
                                    );
            }
            // search OrderDate
            if (search.StartOrderDate != null)
            {
                data = data.Where(x => x.OrderDate >= search.StartOrderDate);
            }
            // search OrderDate
            if (search.EndOrderDate != null)
            {
                data = data.Where(x => x.OrderDate <= search.EndOrderDate);
            }

            var memberData = data.GroupBy(x => x.MemberId, x => new
            {
                x.MemberAccount,
                x.MemberName,
                x.Price,
                x.CurrencyCode,
                x.PayStatus
            });

            var mascotProductLogByUserVmList = new List<MascotProductLogByUserVm>();
            foreach (var member in memberData)
            {
                var memberAccount = member.First().MemberAccount;
                var memberName = member.First().MemberName;
                var purchaseCount = member.Count();
                decimal? moneyAmount = 0;
                var successCount = 0;
                var cancelCount = 0;
                var failCount = 0;

                foreach (var purchase in member)
                {
                    if (moneyAmount != null)
                    {
                        if (purchase.CurrencyCode.Equals("TWD"))
                        {
                            moneyAmount += purchase.Price;
                        }
                        else
                        {
                            moneyAmount = null;
                        }
                    }

                    switch (purchase.PayStatus)
                    {
                        case 1:
                            successCount++;
                            break;

                        case 2:
                            failCount++;
                            break;

                        case 3:
                            cancelCount++;
                            break;
                    }
                }

                mascotProductLogByUserVmList.Add(new MascotProductLogByUserVm
                {
                    MemberId = member.Key,
                    MemberAccount = memberAccount,
                    MemberName = memberName,
                    PurchaseCount = purchaseCount,
                    MoneyAmount = moneyAmount,
                    SuccessCount = successCount,
                    CancelCount = cancelCount,
                    FailCount = failCount
                });
            }
            
            // sorting
            var result = QueryHelper.Sorting(mascotProductLogByUserVmList.AsQueryable(), search.Sorting, search.SortingDesc);

            // page result
            return QueryHelper.ToPageResult(result, search);
        }

        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        public PageResult<MascotProductLogVm> GetList(MascotProductLogSearchVm search)
        {
            var data = DbModel.MascotProductLog
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedDate)
                .Where(x => x.IsEnabled)
                .Select(x => new MascotProductLogVm()
                {
                    LogId = x.LogId,
                    MemberId = x.MemberId,
                    MemberAccount = x.MemberAccount,
                    MemberName = x.MemberName,
                    OrderId = x.OrderId,
                    OrderDate = x.OrderDate,
                    ProductId = x.ProductId,
                    Price = x.Price,
                    CurrencyCode = x.CurrencyCode,
                    PayStatus = x.PayStatus,
                    PayNote = x.PayNote,
                    AppCode = x.AppCode,
                    AppProductId = x.AppProductId
                });

            // search MascotProduct data
            if (!string.IsNullOrEmpty(search.KeyWord))
            {
                data = data.Where(x => x.MemberAccount.Contains(search.KeyWord)
                                    || x.MemberName.Contains(search.KeyWord)
                                    || x.OrderId.Contains(search.KeyWord)
                                    || x.AppCode.Contains(search.KeyWord)
                                    || x.AppProductId.Contains(search.KeyWord)
                                    );
            }
            // search OrderDate
            if(search.StartOrderDate != null)
            {
                data = data.Where(x => x.OrderDate >= search.StartOrderDate);
            }
            // search OrderDate
            if(search.EndOrderDate != null)
            {
                data = data.Where(x => x.OrderDate <= search.EndOrderDate);
            }
            // search 幣別
            if (!string.IsNullOrWhiteSpace(search.CurrencyCode))
            {
                data = data.Where(x => x.CurrencyCode.Equals(search.CurrencyCode));
            }
            // search 付款狀況
            if(search.PayStatus != null)
            {
                data = data.Where(x => x.PayStatus == search.PayStatus);
            }
            // search Store別
            if (!string.IsNullOrWhiteSpace(search.AppCode))
            {
                data = data.Where(x => x.AppCode.Equals(search.AppCode));
            }

            // sorting
            data = QueryHelper.Sorting(data.AsQueryable(), search.Sorting, search.SortingDesc);

            // page result
            return QueryHelper.ToPageResult(data.AsQueryable(), search);
        }

        /// <summary>
        /// 修改付款狀態
        /// </summary>
        /// <param name="logId">訂單編號</param>
        /// <param name="payStatus">狀態-0:未付款；1:已付款；2:付款失敗；3:已退款</param>
        /// <param name="userId">user account</param>
        /// <returns></returns>
        public Result<string> GetUpdateSave(Guid logId, int payStatus, string userId)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                var data = DbModel.MascotProductLog.Find(logId);
                if (data != null)
                {
                    data.PayStatus = payStatus;
                    data.UpdatedBy = userId;
                    data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();

                    DbModel.SaveChanges();

                    result.Success = true;
                    result.Id = data.LogId.ToString();
                }
            }
            catch (Exception e)
            {
                result.Message = e.Message;
            }
            return result;
        }
    }
}
