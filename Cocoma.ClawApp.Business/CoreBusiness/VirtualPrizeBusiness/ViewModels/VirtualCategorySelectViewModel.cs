using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualPrizeBusiness.ViewModels
{
    public class VirtualCategorySelectViewModel
    {
        public List<SelectListItem> Prize { get; set; }
        public Dictionary<string, long> Status { get; set; }
        public Dictionary<string, int> InnerStatus { get; set; }
    }
}
