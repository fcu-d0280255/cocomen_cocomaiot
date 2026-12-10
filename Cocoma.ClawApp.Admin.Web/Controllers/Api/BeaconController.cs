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
    /// Beacon管理
    /// </summary>
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class BeaconController : ApiController
    {
        private readonly IBeaconService _service;

        /// <summary>
        /// controller
        /// </summary>
        /// <param name="service">service</param>
        public BeaconController(IBeaconService service)
        {
            _service = service;
        }

        /// <summary>
        /// Beacon列表
        /// </summary>
        /// <param name="search">keyworkd</param>
        /// <returns></returns>
        [HttpGet]
        public PageResult<BeaconListVm> List([FromUri]SearchVm search)
        {
            return _service.GetList(search);
        }

        /// <summary>
        /// Create-Save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <returns></returns>
        [HttpPost]
        public Result<string> CreateSave(BeaconDetailVm vmD)
        {
            var httpContext = (System.Web.HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            return _service.GetCreateSave(vmD, userInfo.Account);
        }

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id">beacon id</param>
        /// <returns></returns>
        [HttpGet]
        public BeaconDetailVm Detail(Guid id)
        {
            return _service.GetDetail(id);
        }

        /// <summary>
        /// Edit-Save
        /// </summary>
        /// <param name="vmD"></param>
        /// <returns></returns>
        [HttpPost]
        public Result<string> EditSave(BeaconDetailVm vmD)
        {
            var httpContext = (System.Web.HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);            
            return _service.GetEditSave(vmD, userInfo.Account);
        }
    }
}
