using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Binodata.ClawDevice.Management.Web.Models.Device
{
    /// <summary>
    /// 
    /// </summary>
    public class ActivateDeviceRespViewModel
    {
        /// <summary>
        /// device id
        /// </summary>
        public int DeviceId { get; set; }

        /// <summary>
        /// Mac address
        /// </summary>
        public string DeviceMacAddress { get; set; }

        /// <summary>
        /// 開通狀態
        /// </summary>
        public bool ActivateStatus { get; set; }
    }
}