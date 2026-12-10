using Binodata.IoT.Library.Format.DateFormat;
using System;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.CommTaskLogBusiness.ViewModels
{
    public class CommonTaskLogViewModel
    {
        public string LogId { get; set; }

        public string TaskId { get; set; }

        public string Status { get; set; }

        public DateTime CreateDateTime { get; set; }

        public string CreateDateTimeStr
        {
            get
            {
                return DateTimeFormatExtension.ToYYYYMMDD(CreateDateTime);
            }
        }
    }
}