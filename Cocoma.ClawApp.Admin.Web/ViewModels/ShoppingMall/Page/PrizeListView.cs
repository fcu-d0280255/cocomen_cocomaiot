using Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Prize;
using Cocoma.ClawApp.Business.Models.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Page
{
    public class PrizeListView : AuthenticatedView
    {
        public PrizeListView()
        {
            this.Catalogs = new List<MallCatalog>();
            this.Prizes = new List<PrizeList>();
        }

        public MallCatalog QueryingCatalog { get; set; }
        public List<MallCatalog> Catalogs { get; set; }
        public List<PrizeList> Prizes { get; set; }

        public string CatalogPath
        {
            get
            {
                if (this.QueryingCatalog == null && this.Catalogs.Count == 0)
                    return string.Empty;
                else if (this.QueryingCatalog != null && this.Catalogs.Count == 0)
                    return this.QueryingCatalog.NameCache;

                var catalog = this.Catalogs.First();
                if (catalog.Parent == null)
                    return string.Empty;

                return catalog.NameCache.Replace(catalog.Name, string.Empty);
            }
        }

        public string CatalogIdPath
        {
            get
            {
                if (this.QueryingCatalog == null && this.Catalogs.Count == 0)
                    return string.Empty;
                else if (this.QueryingCatalog != null && this.Catalogs.Count == 0)
                    return this.QueryingCatalog.IdCache;

                var catalog = this.Catalogs.First();
                if (catalog.Parent == null)
                    return string.Empty;

                return catalog.IdCache.Replace(catalog.Id, string.Empty);
            }
        }
    }
}