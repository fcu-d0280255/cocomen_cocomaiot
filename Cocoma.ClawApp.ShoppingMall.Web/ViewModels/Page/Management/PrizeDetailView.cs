using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Prize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Page.Management
{
    public class PrizeDetailView
    {
        public List<MallCatalog> PrizeCatalogs { get; set; }

        public PrizeDetail PrizeDetail { get; set; }
    }
}