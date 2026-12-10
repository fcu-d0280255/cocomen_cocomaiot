using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualPrizeBusiness.ViewModels
{
    public class VirtualPrizeUpdateAuditViewModel
    {
        public Guid GUID { get; set; }
        [Required]
        public int PrizeRuleId { get; set; }
        [Required]
        public bool IsAudit { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public bool IsBig { get; set; }

        public IEnumerable<SelectListItem> RuleList { get; set; }

    }
}
