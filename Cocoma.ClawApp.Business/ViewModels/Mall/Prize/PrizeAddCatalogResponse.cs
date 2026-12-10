using Cocoma.ClawApp.Business.Models.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.Mall.Prize
{
    public class PrizeAddCatalogResponse
    {
        public MallCatalog Catalog { get; set; }
        public MallPrize Prize { get; set; }
        public MallPrizeCatalogRelationship Relationship { get; set; }
    }
}
