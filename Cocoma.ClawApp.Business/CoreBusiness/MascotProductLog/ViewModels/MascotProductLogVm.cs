using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MascotProductLog.ViewModels
{
    /// <summary>
    /// 內購項目紀錄-列表
    /// </summary>
    public class MascotProductLogVm
    {
        /// <summary>
        /// 訂單編號
        /// </summary>
        public Guid LogId { get; set; }

        /// <summary>
        /// 會員編號
        /// </summary>
        public long MemberId { get; set; }

        /// <summary>
        /// 會員帳號
        /// </summary>
        public string MemberAccount { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string MemberName { get; set; }

        /// <summary>
        /// 訂單編號
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// 購買時間
        /// </summary>
        public string OrderDate { get; set; }

        /// <summary>
        /// 商品項目編號
        /// </summary>
        public Guid ProductId { get; set; }

        /// <summary>
        /// 商品名稱
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商品圖片
        /// </summary>
        public CodeNameVm Photo { get; set; }

        /// <summary>
        /// 價格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 幣別
        /// </summary>
        public string CurrencyCode { get; set; }

        /// <summary>
        /// 交易狀態
        /// </summary>
        public int PayStatus { get; set; }

        /// <summary>
        /// 交易備註
        /// </summary>
        public string PayNote { get; set; }

        /// <summary>
        /// Google Play || AppStore
        /// </summary>
        public string AppCode { get; set; }

        /// <summary>
        /// Store商品編號
        /// </summary>
        public string AppProductId { get; set; }
    }
}
