using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness.ViewModels
{
    public class ActivityPrizeListViewModel
    {
        public long Id { get; set; }
        public Guid GUID { get; set; }
        public string Type { get; set; }
        public string Currency { get; set; }
        public Guid PrizeGUID { get; set; }
        public string PrizeInfo { get; set; }
        public int Amount { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
    }
}
