using Binodata.IoT.Library.Format.DateFormat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ReservationTimeBusiness.ViewModels
{
    public class ReservationTimeListViewModel
    {
        public string PlaceName { get; set; }
        public string Address { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        public List<TimeList> TimeList { get; set; } 
    }
    public class TimeList
    {
        public long Id { get; set; }
        public DateTime SettingTime { get; set; }
        public string SettingTimeString {
            get {
                return SettingTime.Regular();
            }
        }
    }
}
