using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mascot.ViewModels
{
    /// <summary>
    /// 會員商城道具列表
    /// </summary>
    public class MemberPropStoreVm
    {
        /// <summary>
        /// 商城道具
        /// </summary>
        public Guid PropId { get; set; }

        /// <summary>
        /// 道具名稱
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 目前數量
        /// </summary>
        public int Amount { get; set; }
    }
}
