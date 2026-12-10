using Cocoma.ClawApp.Business.Common.Web;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel
{
    public class AwardRecordListViewModel
    {
        public Guid AwardRecordGuid { get; set; }
        public string Name { get; set; }
        public int IsVirtual { get; set; }
        public string ThumbUrl { get; set; }
        public string DueDateTime { get; set; }
        public bool Expired { get; set; }
        public string PrizeRuleTypeName { get; set; }//獲得方式
        public int Type { get; set; }//寄送方式
        public string ExchangeTypeName { get; set; }
        public int Status { get; set; }//出貨狀況
        public string StatusName { get; set; }
        public bool Used { get; set; }
        public bool Completed { get; set; }
        public bool IsRecycle { get; set; }
        public int IsReservation { get; set; } = 2;
    }
}
