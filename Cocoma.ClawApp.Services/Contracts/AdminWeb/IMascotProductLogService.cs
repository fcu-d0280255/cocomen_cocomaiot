using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotProductLog;
using Cocoma.ClawApp.Services.Common;

namespace Cocoma.ClawApp.Services.Contracts.AdminWeb
{
    /// <summary>
    /// 吉祥物內購項目-訂單
    /// </summary>
    public interface IMascotProductLogService
    {
        /// <summary>
        /// 取得目前購買紀錄出現過的幣別
        /// </summary>
        /// <returns></returns>
        List<string> GetCurrencyCodeList();

        /// <summary>
        /// 付款狀態-0:未付款；1:已付款；2:付款失敗；3:已退款
        /// </summary>
        /// <returns></returns>
        List<MascotProductLogPayStatusVm> GetPayStatusList();

        /// <summary>
        /// list by user
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        PageResult<MascotProductLogByUserVm> GetListByUser(MascotProductLogByUserSearchVm search);

        /// <summary>
        /// List
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        PageResult<MascotProductLogVm> GetList(MascotProductLogSearchVm search);

        /// <summary>
        /// 修改付款狀態
        /// </summary>
        /// <param name="logId">訂單編號</param>
        /// <param name="payStatus">狀態-0:未付款；1:已付款；2:付款失敗；3:已退款</param>
        /// <param name="userId">user account</param>
        /// <returns></returns>
        Result<string> GetUpdateSave(Guid logId, int payStatus, string userId);
    }
}
