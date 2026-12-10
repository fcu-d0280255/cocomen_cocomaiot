using Binodata.IoT.Library.Format.DateFormat;
using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel
{
    public class UsedUpdateByManagerResponseViewModel
    {
        public string PrizeName { get; set; }
        public string ManagerName { get; set; }
        public string ClientName { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public string UsedDateTime {
            get {
                return TimeZoneFactory.GetTimeByZoneInfo(UpdateDateTime, "Taipei").Regular();
            }
        }
    }
}
