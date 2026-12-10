using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.ReservationTimeBusiness.ViewModels
{
    public class ReservationSettingDateTimeCreateViewModel
    {
        public DateTime ReservationTime { get; set; }
        public long PlaceId { get; set; }
        public List<SelectListItem> PlaceList { get; set; }
        public ReservationSettingDateTimeCreateViewModel() {
            ReservationTime = TimeZoneFactory.GetTimeZoneNow("Taipei");
        }
    }
}
