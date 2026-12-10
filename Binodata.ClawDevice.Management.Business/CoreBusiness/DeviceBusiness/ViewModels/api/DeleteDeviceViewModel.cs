using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels.api
{
    public class DeleteDeviceViewModel
    {
        public string Account { get; set; }

        public string TaskId { get; set; }

        public string LocationGUID { get; set; }

        public string DeviceGUID { get; set; }
    }
}
