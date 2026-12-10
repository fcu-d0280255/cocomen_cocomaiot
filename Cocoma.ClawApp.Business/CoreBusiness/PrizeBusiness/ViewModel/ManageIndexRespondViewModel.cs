using Cocoma.ClawApp.Business.ViewModels.Mall;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel
{
    public class ManageIndexRespondViewModel
    {
        public int Id { get; set; }
        public Guid GUID { get; set; }
        public int PrizeRuleId { get; set; }
        public string PrizeRuleString { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public int ExtraCoinCost { get; set; }
        public int RecycleDeposit { get; set; }
        public int RecycleCoin { get; set; }
        public int RecycleStatus { get; set; }
        public bool Publish { get; set; }
        public string PublishString {
            get {
                if (Publish)
                    return "上架";
                else
                    return "下架";
            }
        }
        public string RecycleStatusString {
            get {
                var item = EnumExtenstions.ToDescription((RecycleCurrencyStatusEnum)Enum.Parse(typeof(RecycleCurrencyStatusEnum), this.RecycleStatus.ToString()));
                return item;
            }
        }
    }
}
