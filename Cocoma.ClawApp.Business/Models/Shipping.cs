using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models
{
    public class Shipping : EntityBase
    {
        public string ShippingNo { get; set; }
        public DateTime? ShippingTime { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string PostalCode { get; set; }
        public string ContactAddress { get; set; }
    }
}
