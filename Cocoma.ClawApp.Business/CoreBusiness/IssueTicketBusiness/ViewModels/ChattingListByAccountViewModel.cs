
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.IssueTicketBusiness.ViewModels
{
    public class ChattingListByAccountViewModel
    {
        public List<ChattingDetail> Details { get; set; }
        public string Account { get; set; }
        public string Name { get; set; }
        public long MemberId { get; set; }
        public Guid MemberGuid { get; set; }
        public bool UnproccessedStatusCheck { get; set; }
        public bool ProccessingStatusCheck { get; set; }
        public int TotalPage { get; set; }
        public int CurrentPage { get; set; }
    }

    public class ChattingDetail
    {
        public Guid GUID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string StatusName { get; set; }
        public string InCharge { get; set; }
        public string Url { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public Guid? ActivityPrizeGUID { get; set; }
        public List<Photo> Photos { get; set; }
        public int Source { get; set; }
    }
    
}
