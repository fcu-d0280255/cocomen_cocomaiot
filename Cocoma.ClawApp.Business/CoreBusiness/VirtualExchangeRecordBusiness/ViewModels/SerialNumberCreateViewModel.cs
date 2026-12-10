using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels
{
    public class SerialNumberCreateViewModel
    {
        public List<SelectListItem> Prize { get; set; }
        public Guid PrizeGuid { get; set; }
        public string SerialNumber { get; set; }
        public string PassWord { get; set; }
    }
}
