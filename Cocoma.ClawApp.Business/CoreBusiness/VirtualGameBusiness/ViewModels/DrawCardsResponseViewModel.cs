using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualGameBusiness.ViewModels
{
    public class DrawCardsResponseViewModel
    {
        public String[] Balls { get; set; }
        public int Amount { get; set; }
        public int MemberDeposit { get; set; }
        public int MemberCoin { get; set; }
    }
}
