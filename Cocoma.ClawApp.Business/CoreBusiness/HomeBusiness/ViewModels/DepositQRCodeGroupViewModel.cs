using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.HomeBusiness.ViewModels
{
    public class DepositQRCodeGroupViewModel
    {
        public int Deposit { get; set; }
        public Guid? Guid { get; set; }
        public int TotalBatch { get; set; }
        public int ChangedBatch { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? DueDateTime { get; set; }
    }
}
