//using Binodata.ClawDevice.Management.Business.Attribute;
using System;
using System.ComponentModel.DataAnnotations;

namespace Cocoma.ClawApp.Business.CoreBusiness.CooperationVendorBusiness.ViewModels
{

    public class EditViewModel
    {
        public long LocationId { get; set; }
        public Guid? LocationGUID { get; set; }
        [Required]
        public string LocationCode { get; set; }
        public string City { get; set; }
        public string Town { get; set; }
        [Required]
        public string LocationAddress { get; set; }
        //[Longitude]
        public double? Longitude { get; set; }
        //[Latitude]
        public double? Latitude { get; set; }
        public string BusinessHours { get; set; }

        public string Memo { get; set; }
    }
}
