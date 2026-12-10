using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.CooperationVendorBusiness.ViewModels
{
    public class DetailsViewModel
    {
        public Guid? LocationGUID { get; set; }
        public string LocationCode { get; set; }
        public string City { get; set; }
        public string Town { get; set; }
        public string LocationAddress { get; set; }
        public double? Longitude { get; set; }
        public double? Latitude { get; set; }
        public string BusinessHours { get; set; }
        public string Memo { get; set; }
        public DateTime? CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }
}
