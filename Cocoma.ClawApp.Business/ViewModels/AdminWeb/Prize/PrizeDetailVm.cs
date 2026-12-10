using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb.Prize
{
    /// <summary>
    /// 贈品資料 Detail
    /// </summary>
    public class PrizeDetailVm
    {
        /// <summary>
        /// 贈品編號 GUID
        /// </summary>
        public Guid GUID { get; set; }

        /// <summary>
        /// 贈品名稱
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 可兌換數量
        /// </summary>
        public int Inventory { get; set; }

        /// <summary>
        /// 圖片 FileName
        /// </summary>
        public List<string> FileNameList { get; set; }
    }
}
