using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.ViewModels.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel
{
    public class ManageEditRespondViewModel
    {
        public Guid GUID { get; set; }
        public int PrizeRuleId { get; set; }
        public string PrizeRuleString { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public int ExtraCoinCost { get; set; }
        public int RecycleDeposit { get; set; }
        public int RecycleCoin { get; set; }
        public int RecycleStatus { get; set; }
        public List<SelectListItem> RecycleStatusList {
            get {
                var items = typeof(RecycleCurrencyStatusEnum).ToDictionary().Select(m => new SelectListItem()
                {
                    Text = m.Value,
                    Value = m.Key.ToString()
                }).ToList();

                return items;
            }
        }
    }
}
