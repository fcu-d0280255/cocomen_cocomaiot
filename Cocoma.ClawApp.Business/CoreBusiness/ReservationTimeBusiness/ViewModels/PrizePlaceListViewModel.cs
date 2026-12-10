using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ReservationTimeBusiness.ViewModels
{
    public class PrizePlaceListViewModel
    {
        public long Id { get; set; }
        public Guid PrizeGuid { get; set; }
        public string PrizeTitle { get; set; }
        public string PrizeName { get; set; }
        public string PrizeRule { get; set; }
        public string PlaceName { get; set; }
        public bool IsPulish { get; set; }
        public string IsPulishString {
            get {
                if (IsPulish)
                    return "上架";
                else
                    return "下架";
            }
        }
    }
}
