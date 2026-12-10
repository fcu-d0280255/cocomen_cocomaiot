using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ReservationTimeBusiness.ViewModels
{
    public class ReservationRecordListViewModel
    {
        public Guid Guid { get; set; }
        public string Account { get; set; }
        public string Name { get; set; }
        public string PrizeName { get; set; }
        public string PrizeTitle { get; set; }
        public string PrizeRule { get; set; }
        public bool PrizeStatus { get; set; }
        public string PlaceName { get; set; }
        public DateTime ReservationTime { get; set; }
    }
}
