using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels
{
    public class SerialNumberShortCutCreateViewModel
    {
        public List<SelectListItem> PrizeList { get; set; }
        public Guid PrizeGuid { get; set; }
        public string IosShortCut { get; set; }
        public string AndroidShortCut { get; set; }
    }
}
