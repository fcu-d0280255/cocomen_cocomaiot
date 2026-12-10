using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.CooperationVendorBusiness.ViewModels
{
    public class CooperationSiteViewModel
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Town { get; set; }
        public string Address { get; set; }
        public double? Longitude { get; set; }
        public double? Latitude { get; set; }
        public string BusinessHours { get; set; }
        public string Memo { get; set; }
        public string CreateDateTime { get; set; }
        public string UpdateDateTime { get; set; }
    }

    public class CooperationSite
    {
        public long LocationId { get; set; }
        public Guid? LocationGUID { get; set; }
        public string LocationCode { get; set; }
        public string City { get; set; }
        public string Town { get; set; }
        public string BusinessHours { get; set; }
        public string LocationAddress { get; set; }
        public double? Longitude { get; set; }
        public double? Latitude { get; set; }
        public string Memo { get; set; }
        public string Creator { get; set; }
        public DateTime? CreateDateTime { get; set; }
        public string Updator { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }
}
