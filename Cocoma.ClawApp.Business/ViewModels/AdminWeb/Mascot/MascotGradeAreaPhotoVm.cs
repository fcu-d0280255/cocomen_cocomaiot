using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb
{
    /// <summary>
    /// 吉祥物等級範圍-圖片用
    /// </summary>
    public class MascotGradeAreaPhotoVm
    {
        /// <summary>
        /// 1:待機畫面；2:互動後
        /// </summary>
        public int TypeId { get; set; }

        /// <summary>
        /// 圖片編號
        /// </summary>
        public Guid PhotoId { get; set; }
    }
}
