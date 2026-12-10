using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels
{
    public class MemberCoinExchangeViewModel
    {
        public int Coin { get; set; }
        public Guid PrizeGuid { get; set; }
        public int AttributeId { get; set; }
        public Guid AwardRecordGuid { get; set; }
        public int IsVirtual { get; set; }
    }
}
