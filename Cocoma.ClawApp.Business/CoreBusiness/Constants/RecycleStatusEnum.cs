using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Constants
{
    public enum RecycleCurrencyStatusEnum : int
    {
        [Description("無")]
        None = 0,

        [Description("次數")]
        Deposit = 1,

        [Description("晶幣")]
        Coin = 2,

        [Description("兩種")]
        Both = 3
    }
}
