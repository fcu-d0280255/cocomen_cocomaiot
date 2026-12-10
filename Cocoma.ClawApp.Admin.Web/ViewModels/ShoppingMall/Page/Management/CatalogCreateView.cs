using Cocoma.ClawApp.Business.Models.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Page.Management
{
    public class CatalogCreateView
    {
        public CatalogCreateView()
        {
            this.DefaultCatalog = "請選擇";
            this.Catalogs = new List<MallCatalog>();
        }

        public string DefaultCatalog { get; set; }

        public List<MallCatalog> Catalogs { get; set; }

        public List<SelectListItem> CatalogItems
        {
            get
            {
                if (this.Catalogs == null)
                    new List<SelectListItem>();

                var items = this.Catalogs.OrderBy(m => m.NameCache)
                                         .Select(m => new SelectListItem()
                                         {
                                             Text = m.NameCache,
                                             Value = m.Id,
                                         })
                                         .ToList();

                return items;
            }
        }

        public MallCatalog NewCatalog { get; set; }
    }
}