using Binodata.ClawDevice.Management.Business.CoreBusiness.CommTaskLogBusiness.ViewModels;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels
{
    public class DetailDeviceViewModel
    {

        /// <summary>
        /// Guid
        /// </summary>
        public Guid DeviceGUID { get; set; }

        [DisplayName("合約編號")]
        public string DeviceContractNumber { get; set; }

        [DisplayName("網卡編號")]
        public string DeviceMacAddress { get; set; }

        [DisplayName("種類")]
        public string DeviceType { get; set; }

        [DisplayName("開通狀態")]
        public string ActivateStatusText { get; set; }

        [DisplayName("機台狀態")]
        public string UseStatusText { get; set; }

        /// <summary>
        /// 裝置
        /// </summary>
        [DisplayName("備註")]
        public string Memo { get; set; }

        [DisplayName("創立時間")]
        public DateTime CreateDateTime { get; set; }

        [DisplayName("更新時間")]
        public DateTime UpdateDateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DetailClientViewModel ClientViewModel { get; set; }

        public DeviceLocationViewModel LocationViewModel { get; set; }
        
        public DeviceStoreManager DeviceManagerViewModel { get; set; }

        public List<CommTaskViewModel> CommTasks { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string QRCodeText { get; set; }

        public DetailDeviceViewModel()
        {
            ClientViewModel = new DetailClientViewModel();
            LocationViewModel = new DeviceLocationViewModel();
            CommTasks = new List<CommTaskViewModel>();
        }
    }

    
}
