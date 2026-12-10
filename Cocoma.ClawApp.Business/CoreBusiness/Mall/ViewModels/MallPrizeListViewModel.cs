using Cocoma.ClawApp.Business.Models;
using Cocoma.ClawApp.Business.Models.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mall.ViewModels
{
    public class MallPrizeListViewModel
    {
        public List<MallPrize> PrizeList { get; set; }
        public List<MallCatalog> CatalogList { get; set; }
        public string CatalogId { get; set; }
        public string CatalogName { get; set; }
        public int TotalPage { get; set; }
        public int TotalNumber { get; set; }
    }
    
    public class MallPrize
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
