using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.PropStore;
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
    /// 商城道具項目管理
    /// </summary>
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class PropStoreController : ApiController
    {
        private readonly IPropStoreService _service;

        /// <summary>
        /// controller
        /// </summary>
        /// <param name="service">service</param>
        public PropStoreController(IPropStoreService service)
        {
            _service = service;
        }

        /// <summary>
        /// 道具列表
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        [HttpGet]
        public PageResult<PropStoreListVm> List([FromUri]SearchVm search)
        {
            return _service.GetList(search);
        }

        /// <summary>
        /// Create-Save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <returns></returns>
        [HttpPost]
        public Result<string> CreateSave(PropStoreDetailVm vmD)
        {
            var httpContext = (System.Web.HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            return _service.GetCreateSave(vmD, userInfo.Account);
        }

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id">prop id</param>
        /// <returns></returns>
        [HttpGet]
        public PropStoreDetailVm Detail(Guid id)
        {
            return _service.GetDetail(id);
        }

        /// <summary>
        /// Edit-Save
        /// </summary>
        /// <param name="vmD"></param>
        /// <returns></returns>
        [HttpPost]
        public Result<string> EditSave(PropStoreDetailVm vmD)
        {
            var httpContext = (System.Web.HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            return _service.GetEditSave(vmD, userInfo.Account);
        }
    }
}