using Binodata.IoT.Library.Format.DateFormat;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel
{
    public class Photo
    {
        public long Id { get; set; }
        public string FileName { get; set; }
        public string Src { get; set; }
    }

    public class ExchangeDetailViewModel
    {
        public Guid Guid { get; set; }
        public string Account { get; set; }
        public string PrizeName { get; set; }
        public string PrizeTitle { get; set; }
        public string PrizeRuleType { get; set; }
        public string Status { get; set; }
        public string ShippingNo { get; set; }
        public DateTime? ShippingTime { get; set; }
        public string ShippingName { get; set; }
        public string ShippingContactPhone { get; set; }
        public string ShippingWebSite { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string PostalCode { get; set; }
        public string ContactAddress { get; set; }
        public IEnumerable<Photo> Photos { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }

        public IEnumerable<Tuple<int, string, string>> PrizeClassName
        {
            get
            {
                yield return new Tuple<int, string, string>(0, "小獎", "checked");
                yield return new Tuple<int, string, string>(1, "大獎", "");
            }
        }
    }
}
