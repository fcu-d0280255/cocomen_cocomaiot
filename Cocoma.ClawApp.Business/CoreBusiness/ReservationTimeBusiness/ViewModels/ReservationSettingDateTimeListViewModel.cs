using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ReservationTimeBusiness.ViewModels
{
    public class ReservationSettingDateTimeListViewModel
    {
        public long Id { get; set; }
        public DateTime ReservatitionTime { get; set; }
        public string PlaceName { get; set; }
        public bool IsPublish { get; set; }
        public string PublishString {
            get {
                if (IsPublish)
                    return "上架";
                else
                    return "下架";
            }
        }
    }
}
