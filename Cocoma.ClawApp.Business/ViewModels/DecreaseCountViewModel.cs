using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels
{
    /// <summary>
    /// 
    /// </summary>
    public class DecreaseCountViewModel
    {
        /// <summary>
        /// 溝通任務代碼
        /// </summary>
        public string CommunicationTaskId { get; set; }

        /// <summary>
        /// 扣除點數 數量
        /// </summary>
        public int PointNumber { get; set; }
    }
}
