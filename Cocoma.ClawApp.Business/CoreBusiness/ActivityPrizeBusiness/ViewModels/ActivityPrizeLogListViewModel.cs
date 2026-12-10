using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness.ViewModels
{
    public class ActivityPrizeLogListViewModel
    {
        public string LogId { get; set; }
        public string Account { get; set; }
        public string MemberName { get; set; }
        public string TitleName { get; set; }
        public string ActivityPrizeType { get; set; }
        public string ActivityPrizeName { get; set; }
        public DateTime CreateDateTime { get; set; }
        public int Amount { get; set; }
    }
}
