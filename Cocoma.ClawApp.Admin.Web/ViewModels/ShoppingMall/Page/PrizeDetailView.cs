using Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Page;
using Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Prize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Page
{
    public class PrizeDetailView : AuthenticatedView
    {
        public PrizeDetail Prize { get; set; }
    }
}