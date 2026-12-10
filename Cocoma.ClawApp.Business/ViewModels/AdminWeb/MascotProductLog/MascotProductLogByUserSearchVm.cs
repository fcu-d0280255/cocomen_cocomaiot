using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotProductLog
{
    public class MascotProductLogByUserSearchVm : SearchVm
    {
        /// <summary>
        /// 起始 購買時間 (放入比較早的時間)
        /// </summary>
        public DateTime? StartOrderDate { get; set; }

        /// <summary>
        /// End 購買時間 (放入比較晚的時間)
        /// </summary>
        public DateTime? EndOrderDate { get; set; }
    }
}
