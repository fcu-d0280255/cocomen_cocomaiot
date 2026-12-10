using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel
{
    public class UsedUpdateByManagerViewModel
    {
        public Guid RecordGuid { get; set; }
        public int IsVirtual { get; set; }
        public string Code { get; set; }
    }
}
