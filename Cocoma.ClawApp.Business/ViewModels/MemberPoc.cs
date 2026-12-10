
using Binodata.IoT.Library.Format.DateFormat;
using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.ViewModels
{
    public class MemberPoc
    {
        public string Source { get; set; }
        public int TotalDeposit { get; set; }
        public string UpdateDateTime { get {
                return TimeZoneFactory.GetTimeByZoneInfo(DateTime, "Taipei").Regular();
            }
        }
        public DateTime DateTime { get; set; }
    }
}
