using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    public class ClientDepositRecordViewModel
    {
        public string Name { get; set; }
        public long Amount { get; set; }
        public string Category { get; set; }
        public string Account { get; set; }
        public List<DepositRecordViewModel> DepositRecords { get; set; }

        public ClientDepositRecordViewModel()
        {
            this.DepositRecords = new List<DepositRecordViewModel>();
        }
    }
}
