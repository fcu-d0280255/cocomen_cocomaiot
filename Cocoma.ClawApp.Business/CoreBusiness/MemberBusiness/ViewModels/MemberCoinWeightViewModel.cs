using Cocoma.ClawApp.Business.CoreBusiness.BingoManagementBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.CoinManagementBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels
{
    public class MemberCoinWeightViewModel : RandomObject
    {
        public long PrizeId { get; set; }
        public int AttributeId { get; set; }
    }
}
