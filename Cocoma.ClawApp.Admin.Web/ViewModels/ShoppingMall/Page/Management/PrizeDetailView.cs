using Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Prize;
using Cocoma.ClawApp.Business.Models.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Page.Management
{
    public class PrizeDetailView
    {
        public List<MallCatalog> PrizeCatalogs { get; set; }

        public PrizeDetail PrizeDetail { get; set; }
    }
}