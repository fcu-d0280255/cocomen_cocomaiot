using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberMessageBusiness.ViewModels
{
    public class MemberMessageListViewModel
    {
        public long Id { get; set; }
        public string Account { get; set; }
        public string Title { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public string ActivityPrizeTitle { get; set; }
    }
}
