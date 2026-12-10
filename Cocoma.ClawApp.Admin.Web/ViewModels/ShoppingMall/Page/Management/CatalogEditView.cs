using Cocoma.ClawApp.Business.Models.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Page.Management
{
    public class CatalogEditView
    {
        public CatalogEditView()
        {
            this.Mode = EditorMode.Edit;
            this.DefaultCatalog = "請選擇";
            this.Catalogs = new List<MallCatalog>();
        }

        public EditorMode Mode { get; set; }

        public string DefaultCatalog { get; set; }

        public List<MallCatalog> Catalogs { get; set; }

        public List<SelectListItem> CatalogItems
        {
            get
            {
                if (this.Catalogs == null)
                    new List<SelectListItem>();

                var items = this.Catalogs.Except(this.Catalog != null ? new List<MallCatalog>() { this.Catalog } : new List<MallCatalog>())
                                         .OrderBy(m => m.NameCache)
                                         .Select(m => new SelectListItem()
                                         {
                                             Text = m.NameCache,
                                             Value = m.Id,
                                             Disabled = (this.Catalog != null && this.Catalog.Parent != null && m.Id == this.Catalog.Parent.Id)
                                         })
                                         .ToList();

                return items;
            }
        }

        public MallCatalog Catalog { get; set; }
    }
}