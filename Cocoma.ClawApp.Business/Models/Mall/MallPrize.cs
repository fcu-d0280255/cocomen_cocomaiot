using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models.Mall
{
    public class MallPrize : Prize
    {
        public MallPrize() : base()
        {
            this.ThumbnailIndex = -1;
            this.Catalogs = new List<MallCatalog>();
        }

        /// <summary>
        /// 價格
        /// </summary>
        public int Price { get; set; }

        /// <summary>
        /// 晶幣運費
        /// </summary>
        public int ExtraFee { get; set; }

        /// <summary>
        /// 次數運費
        /// </summary>
        public int ShippingDepositFee { get; set; }

        /// <summary>
        /// 晶幣服務費
        /// </summary>
        public int CoinServiceCharge { get; set; }

        /// <summary>
        /// 次數服務費
        /// </summary>
        public int DepositServiceCharge { get; set; }

        /// <summary>
        /// 規格描述
        /// </summary>
        public string Specification { get; set; }

        /// <summary>
        /// 縮圖
        /// </summary>
        public int ThumbnailIndex { get; set; }

        /// <summary>
        /// 限制商品取得方式
        /// </summary>
        public ReceivingWayEnum RestrictedReceivingWay { get; set; }

        /// <summary>
        /// 獲得獎勵後，N天後過期
        /// </summary>
        public int ExpirationDays { get; set; }

        public List<MallCatalog> Catalogs { get; set; }

        public DateTime? DueDate { get; set; }

        public string ClientId { get; set; }

        public long SortWeight { get; set; }
    }
}
