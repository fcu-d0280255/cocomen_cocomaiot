using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Page
{
    public class PrizeOrderRecordHistoryView : AuthenticatedView
    {
        public List<Prize.PrizeOrderRecordList> Records { get; set; }
    }
}