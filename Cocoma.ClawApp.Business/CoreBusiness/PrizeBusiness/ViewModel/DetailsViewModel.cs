
using System;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel
{
    
    public class DetailsViewModel : AbstractDetails
    {
        public Guid GUID { get; set; }
        public string PrizeRuleCondition { get; set; }
        public string Description { get; set; }
        public override int Inventory {  get; set; }
        public override int Attribute {  get; set; }
        public override bool Publish {  get; set; }
        public override bool IsBig {  get; set; }
        public IEnumerable<Photo> Photos { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public int ShippingType { get; set; }
        public int KeepDays { get; set; }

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
                else if (ShippingType == 5)
                    return "序號";
                else
                    return "錯誤資料!!!!";
            }
        }
    }
}
