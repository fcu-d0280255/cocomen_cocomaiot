using Binodata.IoT.Library.Helper;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    public class UpdateViewModel
    {
        public Guid ClientGUID { get; set; }

        [Required]
        [DisplayName("名稱")]
        [StringLength(20)]
        public string Name { get; set; }

        [DisplayName("簡稱")]
        public string ClientAliasesName { get; set; }

        public string City { get; set; }
        public string Town { get; set; }
        public string LocationAddress { get; set; }
        public double? Longitude { get; set; }
        public double? Latitude { get; set; }
        public string BusinessHours { get; set; }
        [DisplayName("手機")]
        [StringLength(15)]
        [Required(ErrorMessage = "手機為必要值")]
        public string Telephone { get; set; }
        public string Fax { get; set; }

        public DateTime? UpdateDateTime { get; set; }

        public string Updator { get; set; }

        public UpdateViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;

        }
    }
}
