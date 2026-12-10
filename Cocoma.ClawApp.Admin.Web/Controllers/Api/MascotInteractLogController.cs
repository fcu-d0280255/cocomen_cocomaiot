using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;

namespace Cocoma.ClawApp.Admin.Web.Controllers.Api
{
    /// <summary>
    /// 吉祥物使用者貢獻度記錄
    /// </summary>
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class MascotInteractLogController : ApiController
    {
        private readonly IMascotInteractLogService _service;

        /// <summary>
        /// controller
        /// </summary>
        /// <param name="service">service</param>
        public MascotInteractLogController(IMascotInteractLogService service)
        {
            _service = service;
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        [HttpGet]
        public PageResult<MascotInteractLogListVm> List([FromUri]SearchVm search)
        {
            return _service.GetList(search);
        }
    }
}
