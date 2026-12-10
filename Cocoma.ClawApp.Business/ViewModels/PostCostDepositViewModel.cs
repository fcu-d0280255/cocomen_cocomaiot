using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels
{
    public class PostCostDepositViewModel
    {
        public PostCostDepositViewModel()
        {
            MemberPoc = new List<MemberPoc>();
        }
        public int TotalDeposit { get; set; }
        public int SystemDeposit { get; set; }
        public int ConsuDeposit { get; set; }
        public int SystemDepositUpper { get; set; }
        public int TotalPage { get; set; }
        public int TotalNumber { get; set; }
        public List<MemberPoc> MemberPoc { get; set; }
    }
}
