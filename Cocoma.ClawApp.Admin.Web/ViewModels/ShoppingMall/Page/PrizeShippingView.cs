using Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Page;
using Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Prize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Page
{
    public class PrizeShippingView : AuthenticatedView
    {
        public PrizeShippingView()
        {
            this.Mode = EditorMode.ReadOnly;
        }

        public EditorMode Mode { get; set; }
        public PrizeDetail Prize { get; set; }
        public PrizeOrderRecordDetail Record { get; set; }
    }
}