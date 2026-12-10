using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel
{
    public class ManageUpdateRequestViewModel
    {
        public Guid GUID { get; set; }
        public int ExtraCoinCost { get; set; }
        public int RecycleDeposit { get; set; }
        public int RecycleCoin { get; set; }
        public int RecycleStatus { get; set; }
    }
}
