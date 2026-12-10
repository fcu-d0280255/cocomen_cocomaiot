
using Cocoma.Member.Entities;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.ViewModels
{
    public class GetDepositViewModel
    {
        public GetDepositViewModel()
        {
            MemberPoc = new List<MemberPoc>();
        }
        public int TotalDeposit { get; set; }
        public int SystemDeposit { get; set; }
        public int ConsuDeposit  { get; set; }
        public int SystemDepositUpper { get; set; }
        public List<MemberPoc> MemberPoc { get; set; }
    }
}
