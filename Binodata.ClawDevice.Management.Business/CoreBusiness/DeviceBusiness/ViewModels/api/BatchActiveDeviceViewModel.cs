using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels.api
{
    public class BatchActiveDeviceViewModel
    {
        /// <summary>
        /// 
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// 任務 Task id
        /// </summary>
        public string TaskId { get; set; }

        public string LocationGUID { get; set; }

        public List<ActivateDeviceViewModel> Devices { get; set; }
    }
}
