using Binodata.IoT.Library.Format.DateFormat;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel
{
    public class AwardDetailViewModel
    {
        public Guid Guid { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public string Descripiton { get; set; }
        public string ExURL { get; set; }
        public int IsVirtual { get; set; }
        public string ThumbUrl { get; set; }
        public string CreateDateTime { get; set; }
        public string DueDateTime { get; set; }
        public bool Expired { get; set; }
        public string PrizeRuleTypeName { get; set; }//獲得方式
        public int Type { get; set; }//寄送方式
        public string TypeName { get; set; }
        public ClientDetailViewModel Client { get; set; }
        public int Status { get; set; }//出貨狀況
        public string StatusName { get; set; }
        public bool Used { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string ContactAddress { get; set; }
        public string PostalCode { get; set; }
        public ShippingDataViewModel ShippingData { get; set; }
        public int RecycleDeposit { get; set; }
        public int RecycleCoin { get; set; }
        public int RecycleStatus { get; set; }
        public bool CanRecycle { get; set; } = false;
        public bool IsRecycle { get; set; }
        public bool NeedManager { get; set; }
        public int IsReservation { get; set; } = 2;
        public ReservationDetail ReservationDetail { get; set; } = null;
    }

    public class ReservationDetail
    {
        public string StoreName { get; set; }
        public string Address { get; set; }
        public double? Longitude { get; set; }
        public double? Latitude { get; set; }
        public DateTime ReservationTime { get; set; }
        public string ReservationTimeString {
            get {
                return ReservationTime.Regular();
            }
        }
    }
}
