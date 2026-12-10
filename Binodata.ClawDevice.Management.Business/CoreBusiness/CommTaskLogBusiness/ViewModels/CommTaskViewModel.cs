using Binodata.IoT.Library.Format.DateFormat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.CommTaskLogBusiness.ViewModels
{
    public class CommTaskViewModel
    {
        public string TaskId { get; set; }

        public string MemberAccount { get; set; }

        public string DeviceMacAddress { get; set; }

        public string Status { set; get; }

        public string Command { get; set; }

        public string Result { get; set; }

        public DateTime CreateDateTime { get; set; }
        
        public List<CommonTaskLogViewModel> CommTaskLog { get; set; }

        public CommTaskViewModel()
        {
            CommTaskLog = new List<CommonTaskLogViewModel>();
        }

        public string CreateDateTimeStr
        {
            get
            {
                return DateTimeFormatExtension.ToYYYYMMDD(CreateDateTime);
            }
        }
    }
}
