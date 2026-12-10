using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.Mall.Catalog
{
    public class MallCatalogEditRequest
    {
        public string Id { get; set; }
        public string ParentId { get; set; }
        public string Name { get; set; }
    }
}
