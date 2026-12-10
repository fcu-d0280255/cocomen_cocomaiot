using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Page
{
    public class PrizeOrderRecordListView : AuthenticatedView
    {
        public List<Prize.PrizeOrderRecordList> Records { get; set; }
    }
}