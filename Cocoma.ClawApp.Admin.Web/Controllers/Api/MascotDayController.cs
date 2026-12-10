using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotDay;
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
    /// 入店觸發機率與每日獲得次數設定
    /// </summary>
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class MascotDayController : ApiController
    {
        private readonly IMascotDayService _service;

        /// <summary>
        /// controller
        /// </summary>
        /// <param name="service">service</param>
        public MascotDayController(IMascotDayService service)
        {
            _service = service;
        }

        /// <summary>
        /// MascotDay列表
        /// </summary>
        /// <param name="search">keyworkd</param>
        /// <returns></returns>
        [HttpGet]
        public PageResult<MascotDayListVm> List([FromUri]SearchVm search)
        {
            return _service.GetList(search);
        }

        /// <summary>
        /// Create-Save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <returns></returns>
        [HttpPost]
        public Result<string> CreateSave(MascotDayDetailVm vmD)
        {
            var httpContext = (System.Web.HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            return _service.GetCreateSave(vmD, userInfo.Account);
        }

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id">MascotDay Id</param>
        /// <returns></returns>
        [HttpGet]
        public MascotDayDetailVm Detail(Guid id)
        {
            return _service.GetDetail(id);
        }

        /// <summary>
        /// Edit-Save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <returns></returns>
        [HttpPost]
        public Result<string> EditSave(MascotDayDetailVm vmD)
        {
            var httpContext = (System.Web.HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            return _service.GetEditSave(vmD, userInfo.Account);
        }
    }
}
