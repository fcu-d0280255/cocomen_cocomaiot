using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MascotProductLog.ViewModels
{
    /// <summary>
    /// 吉祥物內購項目訂單-修改訂單狀態
    /// </summary>
    public class MascotProductLogEditVm
    {
        /// <summary>
        /// 訂單紀錄編號
        /// </summary>
        public Guid LogId { get; set; }

        /// <summary>
        /// 訂單編號
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// 狀態-0:未付款；1:已付款；2:付款失敗；3:已退款
        /// </summary>
        public int PayStatus { get; set; }

        /// <summary>
        /// 付款失敗時所回傳的記錄
        /// </summary>
        public string PayNote { get; set; }
    }
}
