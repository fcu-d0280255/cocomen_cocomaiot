using Binodata.IoT.Library.Format.DateFormat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.CoinBusiness.ViewModels
{
    public class CoinExchangeListViewModel
    {
        public Guid Guid { get; set; }
        public IEnumerable<string> PicUrl { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int ShippingType { get; set; }
        public bool IsBig { get; set; }
        public string Inventory { get; set; }
        public int AttributeId { get; set; }
        public bool CanReservate { get; set; } = false;
        public DateTime CreateDateTime { private get; set; }
        public string CreateTime
        {
            get
            {
                return CreateDateTime.Regular();
            }
        }


        public DateTime? UpdateDateTime { private get; set; }
        public string UpdateTime
        {
            get
            {
                return UpdateDateTime.Regular();
            }
        }
    }
}
