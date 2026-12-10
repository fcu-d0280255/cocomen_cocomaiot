using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models.Mall
{
    public class MallPrizeCatalogRelationship
    {
        public string CatalogId { get; set; }
        public string PrizeId { get; set; }

        public MallCatalog Catalog { get; set; }
        public MallPrize Prize { get; set; }
    }
}
