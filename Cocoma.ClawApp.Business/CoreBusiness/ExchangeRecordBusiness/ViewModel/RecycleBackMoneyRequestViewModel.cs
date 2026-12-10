using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel
{
    public class RecycleBackMoneyRequestViewModel
    {
        public Guid RecordGuid { get; set; }
        public int IsVirtual { get; set; }
    }
}
