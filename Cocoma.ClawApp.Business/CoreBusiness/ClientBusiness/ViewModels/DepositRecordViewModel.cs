using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    public class DepositRecordViewModel
    {
        public string TaskId { get; set; }
        public string MemberAccount { get; set; }
        public int StatusId { get; set; }
        public String StatusName { get; set; }
        public string CreateDateTime { get; set; }
        public string UpdateDateTime { get; set; }
        public int Income { get; set; }
        public int Deposit { get; set; }
        public string AppAccount { get; set; }

    }
}
