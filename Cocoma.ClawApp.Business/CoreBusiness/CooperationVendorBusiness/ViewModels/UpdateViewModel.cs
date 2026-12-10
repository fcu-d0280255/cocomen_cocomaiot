using Binodata.IoT.Library.Helper;
using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.CooperationVendorBusiness.ViewModels
{
    public class UpdateViewModel
    {
        public string LocationCode { get; set; }
        public string City { get; set; }
        public string Town { get; set; }
        public string LocationAddress { get; set; }
        public double? Longitude { get; set; }
        public double? Latitude { get; set; }
        public string BusinessHours { get; set; }
        public string Memo { get; set; }

        public DateTime? UpdateDateTime { get; set; }

        public UpdateViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}
