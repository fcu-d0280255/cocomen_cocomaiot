using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels.api
{
    public class DeviceViewModel
    {
        public Guid DeviceGUID { get; set; }

        public string DeviceContractNumber { get; set; }
        public string DeviceMacAddress { get; set; }
        public int DeviceTypeId { get; set; }
        public string Memo { get; set; }
        public bool ActivateStatus { get; set; }
        public int UseStatusId { get; set; }
        public string Creator { get; set; }
        public System.DateTime CreateDateTime { get; set; }
        public string Updator { get; set; }
        public DateTime UpdateDateTime { get; set; }

        public Guid LocationGuid { get; set; }
    }
}
