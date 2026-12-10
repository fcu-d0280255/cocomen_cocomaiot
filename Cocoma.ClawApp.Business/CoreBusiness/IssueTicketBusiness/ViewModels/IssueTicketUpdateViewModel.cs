using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.IssueTicketBusiness.ViewModels
{
    public class IssueTicketUpdateViewModel
    {
        public long Id { get; set; }
        public string MemberAccount { get; set; }
        public string MemberName { get; set; }
        public string Mail { get; set; }
        public string CategoryName { get; set; }
        public string Content { get; set; }
        [Required(ErrorMessage = "處理狀態為必要值")]
        public int Status { get; set; }
        [Required(ErrorMessage = "負責人為必要值")]
        public string InCharge { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public string Memo { get; set; }
        public IssueTicketUpdateViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}
