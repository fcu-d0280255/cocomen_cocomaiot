using Binodata.ClawDevice.Management.Business.Security;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels
{
    public class VirtualExchangeQRCreateViewModel
    {
        public IEnumerable<SelectListItem> VirtualPrizeList { get; set; }
        public Guid VirtualPrizeGUID { get; set; }
        public int Batch { get; set; }
        public DateTime DueDateTime { get; set; }

        public VirtualExchangeQRCreateViewModel()
        {
            DueDateTime = DateTime.UtcNow;
        }
    }
}
