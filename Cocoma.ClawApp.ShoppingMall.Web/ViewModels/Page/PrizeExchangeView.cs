using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Prize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Page
{
    public class PrizeExchangeView : AuthenticatedView
    {
        public PrizeExchangeView()
        {
            this.ReceivingWay = typeof(ReceivingWayEnum).ToDictionary(new List<Enum>() { ReceivingWayEnum.All })
                                                        .Select(m => new SelectListItem() { Text = m.Value, Value = m.Key.ToString() });
        }

        public string PrizeId
        {
            get { return this.Prize != null ? this.Prize.Id : string.Empty; }
        }
        public bool IsVoucher
        {
            get { return this.Prize != null ? this.Prize.IsVoucher : false; }
        }

        public PrizeDetail Prize { get; set; }
        public IEnumerable<SelectListItem> ReceivingWay { get; set; }
        public ShippingRequest ShippingInfo { get; set; }
    }
}