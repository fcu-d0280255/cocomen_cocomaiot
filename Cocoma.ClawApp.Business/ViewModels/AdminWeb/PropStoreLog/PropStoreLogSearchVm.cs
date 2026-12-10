using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb.PropStoreLog
{
    public class PropStoreLogSearchVm : SearchVm
    {
        /// <summary>
        /// 起始 交換時間 (放入比較早的時間)
        /// </summary>
        public DateTime? StartOrderDate { get; set; }

        /// <summary>
        /// End 交換時間 (放入比較晚的時間)
        /// </summary>
        public DateTime? EndOrderDate { get; set; }
    }
}
