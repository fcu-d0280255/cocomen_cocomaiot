using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels.api
{
    public class ActivateDeviceViewModel
    {
        /// <summary>
        /// 任務 Task id
        /// </summary>
        public string TaskId { get; set; }


        public string Account { get; set; }
        /// <summary>
        /// device id
        /// </summary>
        public string DeviceGuid { get; set; }


        public string LocationGUID { get; set; }

        /// <summary>
        /// mac 
        /// </summary>
        public string DeviceMacAddress { get; set; }
        
        /// <summary>
        /// Activate status
        /// </summary>
        public bool ActivateStatus { get; set; }
    }
}
