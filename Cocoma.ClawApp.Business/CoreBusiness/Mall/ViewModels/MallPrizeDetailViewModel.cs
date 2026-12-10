using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mall.ViewModels
{
    public class MallPrizeDetailViewModel
    {
        public string Id { get; set; }

        /// <summary>
        /// 名稱
        /// </summary>
        public string Name { get; set; }

        public string Description { get; set; }

        /// <summary>
        /// 可兌換數量
        /// </summary>
        public int Inventory { get; set; }

        /// <summary>
        /// 是否以兌換卷方式發布
        /// </summary>
        public bool IsVoucher { get; set; }

        /// <summary>
        /// 圖片編號
        /// </summary>
        public List<Photo> Photos { get; set; }

        /// <summary>
        /// 公開
        /// </summary>
        public bool IsPublic { get; set; }

        /// <summary>
        /// 價格
        /// </summary>
        public int Price { get; set; }

        /// <summary>
        /// 額外費用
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

        public string Specification { get; set; }

        public int ThumbnailIndex { get; set; }

        /// <summary>
        /// 限制商品取得方式
        /// </summary>
        public ReceivingWayEnum RestrictedReceivingWay { get; set; }

        /// <summary>
        /// 獲得獎勵後，N天後過期
        /// </summary>
        public int ExpirationDays { get; set; }

        public MallCatalog Catalog { get; set; }

        public ExchangeTypeName ShippingType {
            get {
                return
                RestrictedReceivingWay == ReceivingWayEnum.SelfPickUp ?
                ExchangeTypeName.PickUpYouself :
                RestrictedReceivingWay == ReceivingWayEnum.Shipping ?
                ExchangeTypeName.Delivery :
                RestrictedReceivingWay == ReceivingWayEnum.All ?
                ExchangeTypeName.Both :
                ExchangeTypeName.Both;
            }
        }
    }
}

