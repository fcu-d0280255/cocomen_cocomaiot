using Cocoma.ClawApp.Business.Models;
using Cocoma.ClawApp.Business.Models.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Prize
{
    public class PrizeOrderRecordList
    {
        public string Id;
        public string PrizeName;
        public ExchangeStatusEnum Status;
        public ReceivingWayEnum ReceivingWay;
    }
}
