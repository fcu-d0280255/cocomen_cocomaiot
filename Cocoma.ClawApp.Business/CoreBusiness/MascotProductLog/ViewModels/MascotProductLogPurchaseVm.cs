using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MascotProductLog.ViewModels
{
    /// <summary>
    /// 內購項目紀錄-訂單訊息
    /// </summary>
    public class MascotProductLogPurchaseVm
    {
        /// <summary>
        /// 訂單編號
        /// </summary>
        public Guid LogId { get; set; }

        /// <summary>
        /// 購買紀錄的識別碼
        /// </summary>
        public string PurchaseToken { get; set; }
    }
}
