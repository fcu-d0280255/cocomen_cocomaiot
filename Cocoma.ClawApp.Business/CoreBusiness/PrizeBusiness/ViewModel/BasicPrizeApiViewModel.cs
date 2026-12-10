using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel
{
    public class BasicPrizeApiViewModel
    {
        public Guid Guid { get; set; }
        public IEnumerable<string> PicUrl { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsExchange { get; set; }
        public int ShippingType { get; set; }
        public int Inventory { get; set; }
        public int AttributeId { get; set; }
        public int CoinCost { get; set; }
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
