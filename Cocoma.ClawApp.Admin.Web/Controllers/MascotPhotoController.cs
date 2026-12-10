using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    /// <summary>
    /// 圖片管理
    /// </summary>
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class MascotPhotoController : Controller
    {
        private readonly IMascotPhotoService _service;

        /// <summary>
        /// controller
        /// </summary>
        /// <param name="service">service</param>
        public MascotPhotoController(IMascotPhotoService service)
        {
            _service = service;
        }

        /// <summary>
        /// 上傳
        /// </summary>
        /// <param name="file">檔案</param>
        /// <param name="controllerName">來源</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Upload(HttpPostedFileBase file, string controllerName)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            var data = _service.GetUpload(file, controllerName, userInfo.Account);
            return Json(data);
        }

        /// <summary>
        /// 單筆
        /// </summary>
        /// <param name="id">guid</param>
        /// <returns></returns>
        public ActionResult Detail(Guid id)
        {
            var data = _service.GetPhoto(id);
            if (data.Success)
            {
                return File(data.Data.FileStream, data.Data.ContentType, data.Data.FileName);
            }
            return null;
        }
    }
}