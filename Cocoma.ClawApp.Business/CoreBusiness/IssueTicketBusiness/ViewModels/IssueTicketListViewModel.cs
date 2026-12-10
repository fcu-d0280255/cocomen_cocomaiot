using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.IssueTicketBusiness.ViewModels
{
    public class IssueTicketListViewModel
    {
        public long Id { get; set; }
        public string MemberAccount { get; set; }
        public string MemberName { get; set; }
        public string CategoryName { get; set; }
        public string Status { get; set; }
        public string InCharge { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public string Memo { get; set; }
    }
}
