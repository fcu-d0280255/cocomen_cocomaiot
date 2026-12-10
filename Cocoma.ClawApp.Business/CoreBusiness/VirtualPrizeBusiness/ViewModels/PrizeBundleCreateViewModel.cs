using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualPrizeBusiness.ViewModels
{
    public class PrizeBundleCreateViewModel
    {
        public string Title { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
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
    }
}
