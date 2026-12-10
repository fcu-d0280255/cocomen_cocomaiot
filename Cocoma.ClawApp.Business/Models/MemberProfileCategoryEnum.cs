using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models
{
    [Flags]
    public enum MemberProfileCategoryEnum : int
    {
        None,
        CurrencyPocket,
        BallPocket,

        All = CurrencyPocket | BallPocket
    }
}
