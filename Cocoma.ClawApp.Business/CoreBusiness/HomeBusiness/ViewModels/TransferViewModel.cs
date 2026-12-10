
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.HomeBusiness.ViewModels
{
    public class TransferViewModel
    {
        [Required]
        public string Account { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int PockectAmount { get; set; }

        public string TransactionId { get; set; }
    }
}
