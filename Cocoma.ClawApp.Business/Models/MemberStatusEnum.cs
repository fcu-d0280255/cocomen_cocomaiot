using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models
{
    [Flags]
    public enum MemberStatusEnum
    {
        [Description("未設定")]
        None = -1,

        [Description("一般")]
        Normal = 0,

        [Description("進階")]
        Premium,

        [Description("停權")]
        Disabled,
    }
}
