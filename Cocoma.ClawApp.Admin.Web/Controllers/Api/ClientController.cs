using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.Client;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Cocoma.ClawApp.Admin.Web.Controllers.Api
{
    /// <summary>
    /// 供應商
    /// </summary>
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class ClientController : ApiController
    {
        private readonly IClientService _service;

        /// <summary>
        /// controller
        /// </summary>
        /// <param name="service">service</param>
        public ClientController(IClientService service)
        {
            _service = service;
        }

        /// <summary>
        /// 供應商 列表
        /// </summary>
        /// <param name="search">keyworkd</param>
        /// <returns></returns>
        [HttpGet]
        public PageResult<ClientListVm> List([FromUri]SearchVm search)
        {
            /*
            var httpContext = (System.Web.HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            */
            return _service.GetList(search);
        }

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id">MascotDay Id</param>
        /// <returns></returns>
        [HttpGet]
        public ClientDetailVm Detail(Guid id)
        {
            return _service.GetDetail(id);
        }
    }
}
