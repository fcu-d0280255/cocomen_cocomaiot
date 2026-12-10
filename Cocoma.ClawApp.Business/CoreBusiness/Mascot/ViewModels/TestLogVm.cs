using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mascot.ViewModels
{
    /// <summary>
    /// 開發紀錄用 Log
    /// </summary>
    public class TestLogVm
    {
        /// <summary>
        /// 標題
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 內容
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// 時間
        /// </summary>
        public DateTime CreateDateTime { get; set; }
    }
}
