using Binodata.IoT.Library.Helper;
using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.CommTaskBusiness.ViewModels
{
    public class CreateViewModel
    {
        public string TaskId { get; set; }
        public string MemberAccount { get; set; }
        public string DeviceMacAddress { get; set; }
        public int Status { get; set; }
        public int Command { get; set; }
        public string Result { get; set; }
        public DateTime CreateDateTime { get; set; }

        public Guid DeviceGuid { get; set; }

        public CreateViewModel(string account, Guid guid)
        {
            MemberAccount = account;
            DeviceGuid = guid;

            TaskId = DateTime.UtcNow.Ticks.ToString();
            Result = string.Empty;
            CreateDateTime = DateTime.UtcNow;
        }
    }
}
