using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.OrderBusiness.ViewModels
{
    public class PurchaseOrderUpdateStatusViewModel
    {
        public long LowerId { get; set; }
        [Required]
        [System.Web.Mvc.Remote("HasLowerOrderNo", "SharedRewardReport")]
        public string LowerOrderNo { get; set; }
        public long UpperId { get; set; }
        [Required]
        [System.Web.Mvc.Remote("HasUpperOrderNo", "SharedRewardReport")]
        public string UpperOrderNo { get; set; }
        [Required]
        public int Status { get; set; }
    }
}
