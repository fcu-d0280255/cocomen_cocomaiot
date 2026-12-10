using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.CooperationVendorBusiness.ViewModels
{
    public class IndexViewModel
    {
        public Guid? LocationGUID { get; set; }
        public string LocationCode { get; set; }
        public string City { get; set; }
        public string Town { get; set; }
        public DateTime? CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }
}
