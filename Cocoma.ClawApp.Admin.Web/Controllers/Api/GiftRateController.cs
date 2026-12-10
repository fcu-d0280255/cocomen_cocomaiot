using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Security;

namespace Cocoma.ClawApp.Admin.Web.Controllers.Api
{
    /// <summary>
    /// 獎品獲得率管理
    /// </summary>
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class GiftRateController : ApiController
    {
        private readonly IGiftRateService _service;

        /// <summary>
        /// controller
        /// </summary>
        /// <param name="service">service</param>
        public GiftRateController(IGiftRateService service)
        {
            _service = service;
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="search">keyworkd</param>
        /// <returns></returns>
        [HttpGet]
        public PageResult<GiftRateListVm> List([FromUri]SearchVm search)
        {
            return _service.GetList(search);
        }

        /// <summary>
        /// Detail-Create用
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public GiftRateDetailVm Detail()
        {
            return _service.GetDetail();
        }

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id">Interact編號</param>
        /// <returns></returns>
        [HttpGet]
        public GiftRateDetailVm Detail(Guid id)
        {            
            return _service.GetDetail(id);
        }

        /// <summary>
        /// 異動獎品獲得率
        /// </summary>
        [HttpPost]
        public Result<string> CreateSave(GiftRateDetailVm vmS)
        {
            var httpContext = (System.Web.HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            return _service.GetCreateSave(vmS, userInfo.Account);
        }

        /// <summary>
        /// 異動獎品獲得率
        /// </summary>
        [HttpPost]
        public Result<string> EditSave(GiftRateDetailVm vmS)
        {
            var httpContext = (System.Web.HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            return _service.GetEditSave(vmS, userInfo.Account);
        }
    }
}
