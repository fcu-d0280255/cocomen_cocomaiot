using System;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness.ViewModel
{
    public class DetailsViewModel
    {
        public Guid MemberGuid { get; set; }
        public string Account { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public string MarkStatusName { get; set; }
        public string MarkMemo { get; set; }
        public DateTime? BirthDay { get; set; }
        public int SystemPoint { get; set; }
        public int? PurchasePoint { get; set; } = 0;
        public int CoinPoint { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public List<ExchangeRecords> ExchangeRecordList { get; set; }

        public class ExchangeRecords
        { 
            public string ContactName { get; set; }
            public string ContactPhone { get; set; }
            public string PostalCode { get; set; }
            public string ContactAddress { get; set; }
        }

    }
}
