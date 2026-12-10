using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel
{
    public class ExchangeIndexViewModel
    {
        public long Id { get; set; }
        public long MemberId { get; set; }
        public Guid? MemberGuid { get; set; }
        public Guid GUID { get; set; }
        public string Account { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string PostalCode { get; set; }
        public string ContactAddress { get; set; }
        public string PrizeTitle { get; set; }
        public string PrizeName { get; set; }
        public string PrizeType { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public int MemberCumNum { get; set; }
        public string Type { get; set; }
        public bool ischeck { get; set; }
        public int MarkStatus { get; set; }
        public string MarkStatusName { get; set; }
        public string MarkMemo { get; set; }
    }
}
