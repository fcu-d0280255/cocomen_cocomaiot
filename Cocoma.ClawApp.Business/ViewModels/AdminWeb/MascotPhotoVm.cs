using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb
{
    /// <summary>
    /// 養成遊戲-圖片管理
    /// </summary>
    public class MascotPhotoVm
    {
        /// <summary>
        /// 照片唯一ID
        /// </summary>
        public Guid PhotoId { get; set; }

        /// <summary>
        /// 上傳檔名
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// 副檔名，start with dot
        /// </summary>
        public string ExtensionName { get; set; }

        /// <summary>
        /// 照片大小
        /// </summary>
        public long FileSize { get; set; }

        /// <summary>
        /// 照片類型
        /// </summary>
        public string ContentType { get; set; }

        /// <summary>
        /// 檔案
        /// </summary>
        public Stream FileStream { get; set; }
    }
}
