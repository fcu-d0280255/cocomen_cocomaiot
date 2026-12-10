using Cocoma.ClawApp.Business.CoreBusiness.BingoManagementBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels
{
    public class MemberCoinPrizeDataViewModel
    {
        public Guid Guid { get; set; }
        public int AttributeId { get; set; }
        public bool IsBig { get; set; }
        public string PrizeName { get; set; }
    }
}
