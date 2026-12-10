using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels
{
    public class SerialNumberDetailListViewModel
    {
        public string Account { get; set; }
        public string Name { get; set; }
        public string SerialNumber { get; set; }
        public string PassWord { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }

}
