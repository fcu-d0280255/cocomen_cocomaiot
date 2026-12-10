using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.LeaderboardBusiness.ViewModels
{
    public class LeaderboardMemberInfoViewModel
    {
        public string Account { get; set; }
        public string MemberName { get; set; }
        public int CumNum { get; set; }
        public int ExchangeNum { get; set; }
        public int SuccessNum { get; set; }
        public int FailNum { get; set; }
        public string SearchDateTime { get; set; }
        public string Photo { get; set; }
        public int Level { get; set; }
        public int StoreDeposit { get; set; }
    }
}
