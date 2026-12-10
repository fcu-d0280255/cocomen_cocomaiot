using Binodata.IoT.Library.Format.DateFormat;
using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels
{
    public class TakeSerialNumberDetailResponseViewModel
    {
        public string PrizeName { get; set; }
        public string PrizeTitle { get; set; }
        public List<string> ThumUrl { get; set; }
        public string SerialNumber { get; set; }
        public string PassWord { get; set; }
        public string IosShortCut { get; set; }
        public string AndoirdShortCut { get; set; }
        public DateTime UpdateDateTime { private get; set; }
        public string UpdateTimeString {
            get {
                return TimeZoneFactory.GetTimeByZoneInfo(UpdateDateTime, "Taipei").Regular();
            }
        }
    }
}
