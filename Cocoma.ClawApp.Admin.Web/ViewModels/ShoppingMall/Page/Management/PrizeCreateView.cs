using Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Prize;
using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall.Prize;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Page.Management
{
    public class PrizeCreateView
    {
        public PrizeCreateView()
        {
            this.DefaultCatalog = "請選擇";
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
                    return new List<SelectListItem>();

                var items = this.Catalogs.OrderBy(m => m.NameCache)
                                         .Select(m => new SelectListItem()
                                         {
                                             Text = m.NameCache,
                                             Value = m.Id,
                                             Selected = this.Prize != null ?
                                             m.Id == this.Prize.CatalogId : false
                                         })
                                         .ToList();

                return items;
            }
        }

        public List<SelectListItem> ClientItems { get; set; }

        public PrizeCreateRequest Prize { get; set; }

        public PrizeDetail PrizeDetail { get; set; }
    }
}