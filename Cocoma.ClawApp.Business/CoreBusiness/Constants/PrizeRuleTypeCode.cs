using Cocoma.ClawApp.Business.DBBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Cocoma.ClawApp.Business.CoreBusiness.Constants
{
    public enum PrizeRuleTypeCode : int
    {
        //彩球
        SingleBall = 1,
        //賓果
        Bingo = 2,
        //晶幣
        Coin = 3,
        //樂透
        Lottery = 4,
        //四星彩
        FourStar = 5,

        [Description("互動獎勵")]
        Mascot = 6,

        [Description("晶幣商城")]
        Mall = 7,

        [Description("遊戲兌換")]
        Game,

        [Description("簽到活動")]
        Activity,

        [Description("站內信")]
        Message,

        [Description("QR條碼")]
        QRCord,

        // Mascot
        [Description("任務獎勵")]
        Task,
    }
}
