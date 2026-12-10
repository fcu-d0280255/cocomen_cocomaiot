using Cocoma.ClawApp.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Prize
{
    public class PrizeList
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Thumbnail { get; set; }
        public string Specification { get; set; }
        public int Price { get; set; }
        public List<PrizePhoto> Photos { get; set; }
        public bool IsVoucher { get; set; }
    }
}
