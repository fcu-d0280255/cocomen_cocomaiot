using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels
{
    /// <summary>
    /// Device Index Web View Model
    /// </summary>
    public class DeviceWebViewModel
    {
        /// <summary>
        /// Guid
        /// </summary>
        public Guid DeviceGUID { get; set; }

        [DisplayName("合約編號")]
        public string DeviceContractNumber { get; set; }
        
        [DisplayName("種類")]
        public string DeviceType { get; set; }

        [DisplayName("店名")]
        public string LocationName { get; set; }

        [DisplayName("主機管理者")]
        public string DeviceManager { get; set; }

        [DisplayName("營業者")]
        public string Client { get; set; }

        [DisplayName("開通狀態")]
        public string ActivateStatusText { get; set; }

        [DisplayName("機台狀態")]
        public string UseStatusText { get; set; }

        
        
    }
}
