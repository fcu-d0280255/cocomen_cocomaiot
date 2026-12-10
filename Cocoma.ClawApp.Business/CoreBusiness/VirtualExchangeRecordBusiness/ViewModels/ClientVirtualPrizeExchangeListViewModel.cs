using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels
{
    public class ClientVirtualPrizeExchangeListViewModel
    {
        public string MemberAccount { get; set; }
        public string PrizeName { get; set; }
        public string Status { get; set; }
        public IEnumerable<string> ThumbUrl { get; set; }
        public string CreateDateTime { get; set; }
        public string UpdateDateTime { get; set; }
        public string DueDateTime { get; set; }
        public string PrizeTypeName { get; set; }
        public Guid AwardRecordGuid { get; set; }
        public int AttributeId { get; set; }
    }
}
