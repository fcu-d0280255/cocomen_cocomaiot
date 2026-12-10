using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness.ViewModels
{
    public class ActivityPrizeCreateRuleViewModel
    {
        public int TitleId { get; set; }
        public int ActivityPrizeId { get; set; }
        public int Count { get; set; }

        public IEnumerable<SelectListItem> TitleList { get; set; }
        public IEnumerable<SelectListItem> ActivityPrizeList { get; set; }
    }
}
