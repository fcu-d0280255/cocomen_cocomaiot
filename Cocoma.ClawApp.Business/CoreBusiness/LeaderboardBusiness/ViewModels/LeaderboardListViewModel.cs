using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.LeaderboardBusiness.ViewModels
{
    public class LeaderboardListViewModel
    {
        public int Type { get; set; }
        public string Periods { get; set; }
        public int Ranking { get; set; }
        public string Account { get; set; }
        public string FullAccount { get; set; }
        public string MemberName { get; set; }
        public string Value { get; set; }
        public string Process { get; set; }
        public string CreateDateTime { get; set; }
        public string Photo { get; set; }
    }
}
