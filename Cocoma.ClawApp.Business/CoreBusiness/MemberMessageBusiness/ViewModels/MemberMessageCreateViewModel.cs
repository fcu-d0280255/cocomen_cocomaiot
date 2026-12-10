using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberMessageBusiness.ViewModels
{
    public class MemberMessageCreateViewModel
    {
        public Guid GUID { get; set; }
        [Required]
        public string Account { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Content { get; set; }
        public string Url { get; set; }
        public bool IsRead { get; set; }
        public bool IsHidden { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public Guid ActivityPrizeGUID { get; set; }
        public IEnumerable<SelectListItem> ActivityPrizeList { get; set; }
        public IEnumerable<long> ThumbList { get; set; }

        public MemberMessageCreateViewModel()
        {
            GUID = Guid.NewGuid();
            Account = null;
            IsRead = false;
            IsHidden = false;
            CreateDateTime = DateTime.UtcNow;
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}
