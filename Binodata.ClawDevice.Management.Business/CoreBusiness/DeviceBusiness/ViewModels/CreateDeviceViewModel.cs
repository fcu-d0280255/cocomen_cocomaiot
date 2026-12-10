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
    public class CreateDeviceViewModel
    {
        public Guid DeviceGUID { get; set; }

        [DisplayName("合約編號")]
        public string DeviceContractNumber { get; set; }

        [DisplayName("裝置種類")]
        public int DeviceTypeId { get; set; }

        [DisplayName("備註")]
        public string Memo { get; set; }
        public bool ActivateStatus { get; set; }
        public int UseStatusId { get; set; }
        public string SoftwareUpdateVersionId { get; set; }
        public string Creator { get; set; }
        public System.DateTime CreateDateTime { get; set; }
        public string Updator { get; set; }
        public DateTime UpdateDateTime { get; set; }

        [DisplayName("地點")]
        public Guid LocationGuid { get; set; }
        
        public IEnumerable<SelectListItem> LocationList { get; set; }

        [DisplayName("營業者")]
        public string ClientGuid { get; set; }

        public IEnumerable<SelectListItem> ClientList { get; set; }

        public IEnumerable<SelectListItem> DeviceTypeList { get; set; }
      
        public CreateDeviceViewModel()
        {
            DeviceGUID = Guid.NewGuid();
            CreateDateTime = DateTime.UtcNow;
            UpdateDateTime = DateTime.UtcNow;
            ActivateStatus = false; //新增 預設為 不啟用
            UseStatusId = 0; //新增 預設為 正常
        }

        
    }
}
