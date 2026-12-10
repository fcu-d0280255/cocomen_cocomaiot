using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.OrderBusiness.ViewModels
{
    public class PurchaseOrderUpdateOneStatusViewModel
    {
        [Required]
        public string OrderNo { get; set; }
        [Required]
        public int Status { get; set; }
    }
}
