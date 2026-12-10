using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels
{
    public class PostCoinViewModel
    {
        public PostCoinViewModel()
        {
            Record = new List<MemberPoc>();
        }
        public int TotalDeposit { get; set; }
        public int TotalCoin { get; set; }
        public int TotalPage { get; set; }
        public int TotalNumber { get; set; }
        public List<MemberPoc> Record { get; set; }
       
    }
}
