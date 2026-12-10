using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotProductLog
{
    /// <summary>
    /// MascotProductLog Edit Vm
    /// </summary>
    public class MascotProductLogEditVm
    {
        //Log Id
        public Guid LogId { get; set; }

        /// <summary>
        /// 付款狀態代碼
        /// </summary>
        public int PayStatus { get; set; }
    }
}
