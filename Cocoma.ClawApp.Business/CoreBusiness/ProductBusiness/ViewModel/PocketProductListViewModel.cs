using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ProductBusiness.ViewModel
{
    public class PocketProductListViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int Amount { get; set; }
        public int PocketPoint { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public DateTime ExpireDateTime { get; set; }
        public bool DeleteFlag { get; set; }
    }
}
