using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Constants
{
    public enum InnerExchangeStatusEnum : int
    {
        [Description("無狀態")]
        Status0 = 0,

        [Description("出貨A")]
        Status1 = 1,

        [Description("出貨B")]
        Status2 = 2,

        [Description("出貨C")]
        Status3 = 3,
    }
}
