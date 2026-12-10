using Cocoma.ClawApp.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Prize
{
    public class PrizeOrderRecordDetail
    {
        public string Id;
        public string PrizeName;
        public ExchangeStatusEnum Status;
        public int ReceivingWay;
        public ShippingList ShippingInfo;
    }
}