using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MascotProductLog.ViewModels
{
    /// <summary>
    /// 吉祥物內購項目訂單-Detail
    /// </summary>
    public class MascotProductLogDetailVm
    {
        /// <summary>
        /// 訂單紀錄編號
        /// </summary>
        public Guid LogId { get; set; }

        /// <summary>
        /// 購買者編號
        /// </summary>
        public long MemberId { get; set; }

        /// <summary>
        /// 購買者帳號
        /// </summary>
        public string MemberAccount { get; set; }

        /// <summary>
        /// 購買者姓名
        /// </summary>
        public string MemberName { get; set; }

        /// <summary>
        /// 訂單編號
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// 購買時間
        /// </summary>
        public DateTime OrderDate { get; set; }

        /// <summary>
        /// 商品編號
        /// </summary>
        public Guid ProductId { get; set; }

        /// <summary>
        /// 價格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 幣別
        /// </summary>
        public string CurrencyCode { get; set; }

        /// <summary>
        /// 狀態-0:未付款；1:已付款；2:付款失敗；3:已退款
        /// </summary>
        public int PayStatus { get; set; }

        /// <summary>
        /// 付款失敗時所回傳的記錄
        /// </summary>
        public string PayNote { get; set; }

        /// <summary>
        /// GooglePlay、AppStore
        /// </summary>
        public string AppCode { get; set; }

        /// <summary>
        /// Store商品編號
        /// </summary>
        public string AppProductId { get; set; }
    }
}
