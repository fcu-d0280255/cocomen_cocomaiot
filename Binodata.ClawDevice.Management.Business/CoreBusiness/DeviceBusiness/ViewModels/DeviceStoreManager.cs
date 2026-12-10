using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels
{
    public class DeviceStoreManager
    {
        [DisplayName("姓名")]
        public string Name { get; set; }

        [DisplayName("暱稱")]
        public string NickName { get; set; }

        [DisplayName("手機")]
        public string CellPhoneNumber { get; set; }

        [DisplayName("信箱")]
        public string Mail { get; set; }
    }
}
