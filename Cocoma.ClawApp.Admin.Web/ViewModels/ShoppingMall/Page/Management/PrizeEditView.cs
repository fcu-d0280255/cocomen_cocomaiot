using Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Prize;
using Cocoma.ClawApp.Business.Models;
using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall.Prize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Page.Management
{
    public class PrizeEditView
    {
        public PrizeEditView()
        {
            this.DefaultCatalog = "請選擇";
            this.PrizeCatalogs = new List<MallCatalog>();
        }

        public string Id
        {
            get
            {
                return this.Prize != null ? this.Prize.Id :
                       this.PrizeDetail != null ? this.PrizeDetail.Id : string.Empty;
            }
        }

        public List<SelectListItem> RestrictedReceivingWayItems
        {
            get
            {
                var list =
                  typeof(ReceivingWayEnum).ToDictionary()
                                          .Select(m => new SelectListItem()
                                          {
                                              Text = m.Value,
                                              Value = m.Key.ToString(),
                                              Selected =
                                              this.Prize != null ?
                                              m.Key == (int)this.Prize.RestrictedReceivingWay :
                                              false
                                          })
                                          .ToList();

                return list;
            }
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
                                             Disabled = this.PrizeCatalogs.Any(n => n.Id == m.Id)
                                         })
                                         .ToList();

                return items;
            }
        }

        public PrizeEditRequest Prize { get; set; }

        public List<PrizePhoto> PrizePhotos { get; set; }

        public List<MallCatalog> PrizeCatalogs { get; set; }

        public PrizeDetail PrizeDetail { get; set; }
    }
}