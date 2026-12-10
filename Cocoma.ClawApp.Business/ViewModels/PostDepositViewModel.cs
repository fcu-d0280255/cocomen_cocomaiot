
using Cocoma.Member.Entities;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.ViewModels
{
    public class PostDepositViewModel
    {
        public PostDepositViewModel()
        {
            MemberPoc = new List<MemberPoc>();
        }
        public int TotalDeposit { get; set; }
        public int SystemDeposit { get; set; }
        public int ConsuDeposit { get; set; }
        public int SystemDepositUpper { get; set; }
        public int CoinAmount { get; set; }
        public int TotalPage { get; set; }
        public int TotalNumber { get; set; }
        public List<MemberPoc> MemberPoc { get; set; }
    }
}
