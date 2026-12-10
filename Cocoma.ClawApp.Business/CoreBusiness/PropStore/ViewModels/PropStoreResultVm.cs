using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.PropStore.ViewModels
{
    /// <summary>
    /// 商城道具回傳
    /// </summary>
    public class PropStoreResultVm
    {
        /// <summary>
        /// 遊戲次數
        /// </summary>
        public int GameCount { get; set; }

        /// <summary>
        /// 會員商城道具清單
        /// </summary>
        public IQueryable<PropStoreMemberVm> MemberPropStore { get; set; }
    }
}
