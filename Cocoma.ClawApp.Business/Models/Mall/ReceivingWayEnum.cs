using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models.Mall
{
    [Flags]
    public enum ReceivingWayEnum : int
    {
        [Description("未選取")]
        None,

        [Description("自取")]
        SelfPickUp,

        [Description("寄送")]
        Shipping,

        [Description("皆可")]
        All = SelfPickUp | Shipping
    }
}
