using System;
using System.Collections.Generic;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Model
{
    public class CocoMachineSiteListViewModel
    {
        public Guid LocationGUID { get; set; }
        public string Name { get; set; }
        public string LocationAddress { get; set; }
        public Nullable<double> Longitude { get; set; }
        public Nullable<double> Latitude { get; set; }
        public string LocationType { get; set; }
        public List<string> DeviceType { get; set; }
    }
}
