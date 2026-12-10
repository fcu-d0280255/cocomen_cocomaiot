using Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Prize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Page
{
    public class PrizeSelfPickUpView : AuthenticatedView
    {
        public PrizeDetail Prize { get; set; }
        public PrizeOrderRecordList Record { get; set; }
    }
}