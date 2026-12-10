using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels
{
    public class VirtualExchangeRecordListViewModel
    {
        public string Title { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public IEnumerable<string> ThumbUrl { get; set; }
        public string CreateDateTime { get; set; }
        public string DueDateTime { get; set; }
        public string PrizeTypeName { get; set; }
        public Guid AwardRecordGuid { get; set; }
        public int AttributeId { get; set; }
        public ClientDetailViewModel Client { get; set; }
    }
}
