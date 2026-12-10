using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ReservationTimeBusiness.ViewModels
{
    public class ReservationPlaceListViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }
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
