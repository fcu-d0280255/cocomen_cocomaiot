using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels
{
    public class UpdateDeviceViewModel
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


        [DisplayName("更新時間")]
        public DateTime UpdateDateTime { get; set; }

        [DisplayName("營業者")]
        public string ClientName { get; set; }

        public DeviceLocationViewModel LocationViewModel { get; set; }

        [DisplayName("營業者")]
        public string ClientGuid { get; set; }

        public IEnumerable<SelectListItem> ClientList { get; set; }

        public UpdateDeviceViewModel()
        {
            this.UpdateDateTime = DateTime.UtcNow;
        }

    }
}
