using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Cocoma.ClawApp.Business.Models
{
    public class MemberProfile
    {
        public MemberProfile()
        {
            this.CurrencyPocket = new MemberCurrencyPocket();
            this.BallPocket = new MemberBallPocket();
        }

        public MemberCurrencyPocket CurrencyPocket { get; set; }
        public MemberBallPocket BallPocket { get; set; }
    }
}