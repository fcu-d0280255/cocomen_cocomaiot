using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels
{
    public class VirtualExchangeRecordWebListViewModel
    {
        public long Id { get; set; }
        public Guid Guid { get; set; }
        public long MemberId { get; set; }
        public string Account { get; set; }
        public string Name { get; set; }
        public long PrizeId { get; set; }
        public string PrizeTitle { get; set; }
        public string PrizeName { get; set; }
        public DateTime? CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public DateTime? DueDateTime { get; set; }
        public string Status { get; set; }
        public string ClientName { get; set; }
        public string Type { get; set; }
    }
}
