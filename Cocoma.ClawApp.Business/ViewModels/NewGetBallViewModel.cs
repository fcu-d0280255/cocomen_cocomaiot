
using System;
using System.Collections.Generic;


namespace Cocoma.ClawApp.Business.ViewModels
{
    public class NewGetBallViewModel
    {
        public int Lvl { get; set; }

        public int BallUpper { get; set; }

        public int CumNum { get; set; }

        public String[] Balls { get; set; }

        public int NextLvlReq { get; set; }

        public int Coin { get; set; }

        public int CumBall { get; set; }

        public string PurchaseNextUpper { get; set; }
        public int RemoveBallAccNum { get; set; } = 30;
    }
}
