using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb.Prize
{
    /// <summary>
    /// 贈品資料 List
    /// </summary>
    public class PrizeListVm
    {
        /// <summary>
        /// 贈品編號 GUID
        /// </summary>
        public Guid GUID { get; set; }

        /// <summary>
        /// 贈品名稱
        /// </summary>
        public string Name { get; set; }
    }
}
