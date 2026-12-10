using System;
using System.Collections.Generic;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Model
{
    public class CocoMachineSiteViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Town { get; set; }
        public string City { get; set; }
        public string LocationAddress { get; set; }
        public Nullable<double> Longitude { get; set; }
        public Nullable<double> Latitude { get; set; }
        public string BusinessHours { get; set; }
        public string Telephone { get; set; }
        public string LocationType { get; set; }
        public List<string> DeviceType { get; set; }
        public List<string> PicSrc { get; set; }
        public string Memo { get; set; }
    }

    public class CocoMachineSite
    {
        public Guid? LocationGUID { get; set; }
        public string Telephone { get; set; }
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
        public long LocationId { get; set; }
        public string DeviceType { get; set; }
    }
}
