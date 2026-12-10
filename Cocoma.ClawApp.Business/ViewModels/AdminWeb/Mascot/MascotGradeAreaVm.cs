using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb
{
    /// <summary>
    /// 吉祥物等級範圍
    /// </summary>
    public class MascotGradeAreaVm
    {
        /// <summary>
        /// 範圍編號
        /// </summary>
        public Guid AreaId { get; set; }

        /// <summary>
        /// 開始等級
        /// </summary>
        public int StartNumber { get; set; }

        /// <summary>
        /// 最後等級
        /// </summary>
        public int EndNumber { get; set; }

        /// <summary>
        /// 吉祥物等級範圍-圖片用
        /// </summary>
        public List<MascotGradeAreaPhotoVm> MascotGradeAreaPhoto { get; set; }
    }
}
