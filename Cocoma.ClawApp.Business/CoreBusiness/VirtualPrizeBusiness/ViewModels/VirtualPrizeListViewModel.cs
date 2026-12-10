using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.ViewModels.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualPrizeBusiness.ViewModels
{
    public class VirtualPrizeListViewModel
    {
        public long Id { get; set; }
        public Guid GUID { get; set; }
        public string ClientName { get; set; }
        public string Attribute { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Photo { get; set; }
        public int Inventory { get; set; }
        public bool IsAudit { get; set; }
        public bool Publish { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public DateTime DueDateTime { get; set; }
        public string PrizeRuleType { get; set; }
        public int KeepDays { get; set; }
        public int ShippingType { get; set; }
        public int RecycleDeposit { get; set; }
        public int RecycleCoin { get; set; }
        public int RecycleStatus { get; set; }
        public string RecycleStatusString {
            get {
                var item = EnumExtenstions.ToDescription((RecycleCurrencyStatusEnum)Enum.Parse(typeof(RecycleCurrencyStatusEnum), this.RecycleStatus.ToString()));
                return item;
            }
        }

        /// <summary>
        /// 計算屬性
        /// </summary>
        public String ShippingTypeName {
            get {
                if (ShippingType == 1)
                    return "自取";
                else if (ShippingType == 0)
                    return "宅配";
                else if (ShippingType == 4)
                    return "都可";
                else
                    return "錯誤資料!!!!";
            }
        }
    }
}
