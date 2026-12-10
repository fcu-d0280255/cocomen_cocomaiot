using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels.api
{
    public class AddDeviceViewModel
    {
        public string TaskId { get; set; }

        public string DeviceContractNumber { get; set; }

        public Guid DeviceGUID { get; set; }

        public int DeviceTypeId { get; set; }

        public string Memo { get; set; }

        public bool ActivateStatus { get; set; }

        public int UseStatusId { get; set; }

        public string DeviceMacAddress { get; set; }

        public string Creator { get; set; }

        public System.DateTime CreateDateTime { get; set; }

        public string Updator { get; set; }

        public DateTime UpdateDateTime { get; set; }

        public Guid LocationGUID { get; set; }
        
        public AddDeviceViewModel()
        {
            DeviceGUID = Guid.NewGuid();
            CreateDateTime = DateTime.UtcNow;
            UpdateDateTime = DateTime.UtcNow;
            ActivateStatus = false; //新增 預設為 不啟用
            UseStatusId = 0; //新增 預設為 正常
        }
    }
}
