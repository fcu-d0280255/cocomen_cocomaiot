using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels
{
    public class DepositSubViewModel
    {
        public int Income { get; set; }
        public int Deposit { get; set; }
        public Guid StoreGuid { get; set; }
    }
}
