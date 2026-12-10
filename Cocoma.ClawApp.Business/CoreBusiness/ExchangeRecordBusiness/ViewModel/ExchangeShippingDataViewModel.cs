using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel
{
    public class ExchangeShippingDataViewModel
    {  
        public Guid GUID { get; set; }
        public int Status { get; set; }
        public string ShippingName { get; set; }
        public string ShippingContactPhone { get; set; }
        public string ShippingWebSite { get; set; }
        public string ShippingNo { get; set; }
        public Nullable<System.DateTime> ShippingTime { get; set; }

        public ExchangeShippingDataViewModel()
        {
            ShippingTime = DateTime.UtcNow;
        }
    }
}
