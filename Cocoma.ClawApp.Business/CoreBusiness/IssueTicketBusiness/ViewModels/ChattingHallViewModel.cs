using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.IssueTicketBusiness.ViewModels
{
    public class ChattingHallViewModel
    {
        public long Id { get; set; }
        public string Account { get; set; }
        public string Name { get; set; }
        public string Content { get; set; }
        public string InCharge { get; set; }
        public DateTime UserLastReplyDateTime { get; set; }
        public DateTime? PublicLastReplyDateTime { get; set; }
        public string Memo { get; set; }
        public int UnProcessedAmount { get; set; }
        public int ProcessingAmount { get; set; }
    }
}
