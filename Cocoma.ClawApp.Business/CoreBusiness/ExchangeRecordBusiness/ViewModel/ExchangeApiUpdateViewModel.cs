using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel
{
    public class ExchangeApiUpdateViewModel
    {
        public Guid AwardRecordGuid { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string PostalCode { get; set; }
        public string ContactAddress { get; set; }
        public Guid PrizeId { get; set; }
        public bool IsSaveAddress { get; set; }
        public int Type { get; set; }
    }
}
