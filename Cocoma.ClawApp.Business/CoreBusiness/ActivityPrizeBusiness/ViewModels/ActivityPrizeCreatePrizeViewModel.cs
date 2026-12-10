using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness.ViewModels
{
    public class ActivityPrizeCreatePrizeViewModel
    {
        public Guid GUID { get; set; }
        public int CurrencyId { get; set; }
        public Guid PrizeGUID { get; set; }
        public int Amount { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }

        public string TypeName { get; set; }
        public IEnumerable<SelectListItem> CurrencyList { get; set; }
        public IEnumerable<SelectListItem> PrizeList { get; set; }
    }
}
