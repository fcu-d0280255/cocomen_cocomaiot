using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MascotProductLog.ViewModels
{
    /// <summary>
    /// 會員口袋
    /// </summary>
    public class MemberPocketVm
    {
        /// <summary>
        /// 會員帳號
        /// </summary>
        public string MemberAccount { get; set; }

        /// <summary>
        /// 會員姓名
        /// </summary>
        public string MemberName { get; set; }

        /// <summary>
        /// 數量
        /// </summary>
        public int Amount { get; set; }
    }
}
