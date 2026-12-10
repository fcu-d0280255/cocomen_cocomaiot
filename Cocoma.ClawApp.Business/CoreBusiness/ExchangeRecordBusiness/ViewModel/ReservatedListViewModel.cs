using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel
{
    public class ReservatedListViewModel
    {
        public long Id { get; set; }
        public string Account { get; set; }
        public string Name { get; set; }
        public Guid Guid { get; set; }
        public string PrizeTitle { get; set; }
        public string PrizeName { get; set; }
        public string PrizeRule { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public DateTime? DueDAteTime { get; set; }
        public DateTime? ReservationTime { get; set; }
    }
}
