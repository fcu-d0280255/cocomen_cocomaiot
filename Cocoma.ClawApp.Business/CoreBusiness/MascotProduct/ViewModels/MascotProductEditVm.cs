using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MascotProduct.ViewModels
{
    /// <summary>
    /// 吉祥物內購項目-付款狀態
    /// </summary>
    public class MascotProductEditVm
    {
        /// <summary>
        /// 紀錄編號
        /// </summary>
        public Guid LogId { get; set; }

        /// <summary>
        /// 訂單編號
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// 付款狀態
        /// </summary>
        public int PayStatus { get; set; }
    }
}
