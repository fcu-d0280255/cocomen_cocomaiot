using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Constants
{
    public enum VirtualExchangeRecordTypeCode : int
    {
        [Description("遊戲兌換")]
        Game = 0,

        [Description("簽到活動")]
        Activity = 1,

        [Description("站內信")]
        Message = 2,

        [Description("QR條碼")]
        QRCord = 3,

        [Description("任務獎勵")]
        Task = 4,

        [Description("晶幣商城")]
        Mall
    }
}
