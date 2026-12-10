using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels
{
    public class DeviceLocationViewModel
    {
        public Guid? LocationGUID { get; set; }

        [DisplayName("店名")]
        public string LocationCode { get; set; }
        public string City { get; set; }
        public string Town { get; set; }

        [DisplayName("地址")]
        public string LocationAddress { get; set; }
        public Nullable<double> Longitude { get; set; }
        public Nullable<double> Latitude { get; set; }
        public string BusinessHours { get; set; }
        public string ManagerName { get; set; }
        public string Memo { get; set; }
        public DateTime? CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }
}
