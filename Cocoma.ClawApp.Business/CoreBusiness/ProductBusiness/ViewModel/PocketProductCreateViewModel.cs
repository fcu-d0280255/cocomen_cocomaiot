using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ProductBusiness.ViewModel
{
    public class PocketProductCreateViewModel
    {
        [Required]
        public string Name { get; set; }
        [Range(1, 9999)]
        [Required]
        public int Amount { get; set; }
        [Range(1, 9999)]
        [Required]
        public int PocketPoint { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        [Required]
        public DateTime ExpireDateTime { get; set; }
        public bool DeleteFlag { get; set; }

        public PocketProductCreateViewModel()
        {
            CreateDateTime = DateTime.UtcNow;
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}
