using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.ViewModels.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel
{
    public class RecycleBackListRespondViewModel
    {
        public string Account { get; set; }
        public string Name { get; set; }
        public string PrizeName { get; set; }
        public string PrizeTitle { get; set; }
        public int RecycleDeposit { get; set; }
        public int RecycleCoin { get; set; }
        public int RecycleStatus { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string RecycleStatusString {

            get {
                var item = EnumExtenstions.ToDescription((RecycleCurrencyStatusEnum)Enum.Parse(typeof(RecycleCurrencyStatusEnum), this.RecycleStatus.ToString()));
                return item;
            }
        }
            
    }
}
