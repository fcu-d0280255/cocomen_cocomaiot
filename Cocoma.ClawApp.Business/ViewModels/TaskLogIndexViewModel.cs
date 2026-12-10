using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.ViewModels
{
    public class CommTaskIndexViewModel
    {
        public string TaskId { get; set; }
        public string MemberAccount { get; set; }
        public string DeviceMacAddress { get; set; }
        public string Status { get; set; }
        public string Command { get; set; }
        public string Result { get; set; }
        public string timeZone { get; set; }
        public DateTime CreateDateTime
        {
            get
            {
                return TimeZoneFactory.GetTimeByZoneInfo(CreateUTCDateTime, timeZone);
            }
        }

        public DateTime CreateUTCDateTime { get; set; }

        public List<CommTaskLogIndexViewModel> CommTaskLog { get; set; }
    }

    public class CommTaskLogIndexViewModel
    {
        public string LogId { get; set; }
        public string TaskId { get; set; }
        public string Status { get; set; }
        public string timeZone { get; set; }
        public DateTime CreateDateTime
        {
            get
            {
                return TimeZoneFactory.GetTimeByZoneInfo(CreateUTCDateTime, timeZone);
            }
        }
        public DateTime CreateUTCDateTime { get; set; }

    }
}



