using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel
{
    public class ExchangeRecordListViewModel
    {
        public string PrizeName { get; set; }
        public string Status { get; set; }
        public string ShippingNo { get; set; }
        public string ShippingTime { get; set; }
        public string ShippingName { get; set; }
        public string ShippingContactPhone { get; set; }
        public string ShippingWebSite { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string PostalCode { get; set; }
        public string ContactAddress { get; set; }
        public string ThumbUrl { get; set; }
        public string CreateTime { get; set; }
        public string PrizeTypeName { get; set; }
        public Guid AwardRecordGuid { get; set; }
        public int AttributeId { get; set; }
        public int Type { get; set; }
    }
}
