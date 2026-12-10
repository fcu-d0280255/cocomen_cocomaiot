using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.CoinManagementBusiness.ViewModels
{
    public class UpdateViewModel
    {
        public long Id { get; set; }
        [Required]
        public int PrizeId { get; set; }
        [Required]
        public int Value { get; set; }
        public int AttributeId { get; set; }
        public string PrizeInfo { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }

        public IEnumerable<SelectListItem> CoinPrizeList { get; set; }
    }
}