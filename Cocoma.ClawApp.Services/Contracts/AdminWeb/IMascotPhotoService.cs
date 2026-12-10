using System;
using System.Web;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Services.Common;

namespace Cocoma.ClawApp.Services.Contracts.AdminWeb
{
    /// <summary>
    /// 養成遊戲-圖片管理
    /// </summary>
    public interface IMascotPhotoService
    {
        /// <summary>
        /// 上傳
        /// </summary>
        /// <param name="file">檔案</param>
        /// <param name="controllerName">系統頁</param>
        /// <param name="userId">user account</param>
        /// <returns></returns>
        Result<string> GetUpload(HttpPostedFileBase file, string controllerName, string userId);

        /// <summary>
        /// 單筆
        /// </summary>
        /// <param name="id">guid編號</param>
        /// <returns></returns>
        Result<MascotPhotoVm> GetPhoto(Guid id);
    }
}
