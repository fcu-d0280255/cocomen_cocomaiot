using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Prize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Page
{
    public class PrizeSelfPickUpView : AuthenticatedView
    {
        public PrizeDetail Prize { get; set; }
        public PrizeOrderRecordList Record { get; set; }
    }
}