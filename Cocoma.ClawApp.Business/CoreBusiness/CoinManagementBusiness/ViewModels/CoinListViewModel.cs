using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.CoinManagementBusiness.ViewModels
{
    public class CoinListViewModel
    {
        public long Id { get; set; }
        public string PrizeInfo { get; set; }
        public int Value { get; set; }
        public bool IsBig { get; set; }
        public string BigName
        {
            get
            {
                return IsBig ? "出獎" : "不出獎";
            }
        }
        public double Percentage { get; set; }
        public DateTime UpdateDateTime { get; set; }

    }
}
