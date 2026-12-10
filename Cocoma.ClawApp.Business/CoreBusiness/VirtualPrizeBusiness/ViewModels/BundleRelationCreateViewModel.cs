using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualPrizeBusiness.ViewModels
{
    public class BundleRelationCreateViewModel
    {
        public long BundleId { get; set; }
        public Guid PrizeGuid { get; set; }
        public DateTime CreateDateTime {
            get {
                return DateTime.UtcNow;
            }
        }
        public DateTime UpdateDateTime {
            get {
                return DateTime.UtcNow;
            }
        }
        public List<SelectListItem> PrizeList { get; set; }
    }
}
