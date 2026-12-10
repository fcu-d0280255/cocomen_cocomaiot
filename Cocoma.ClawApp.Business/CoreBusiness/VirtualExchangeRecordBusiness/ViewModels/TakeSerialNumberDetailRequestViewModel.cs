using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels
{
    public class TakeSerialNumberDetailRequestViewModel
    {
        public Guid Guid { get; set; }
        public bool IsVirtual { get; set; }
    }
}
