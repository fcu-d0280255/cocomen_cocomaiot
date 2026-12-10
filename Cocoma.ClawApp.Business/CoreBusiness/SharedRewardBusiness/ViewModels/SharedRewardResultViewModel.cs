using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.SharedRewardBusiness.ViewModels
{
    public class SharedRewardResultViewModel
    {
        public int TotalMoney { get; set; }
        public int UnTransferMoney { get; set; }
        public List<SharedRewardClient> OrderList { get; set; }
    }
}
