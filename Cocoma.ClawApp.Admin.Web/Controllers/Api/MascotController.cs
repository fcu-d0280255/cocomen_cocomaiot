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
using NLog;

namespace Cocoma.ClawApp.Admin.Web.Controllers.Api
{
    /// <summary>
    /// 吉祥物管理
    /// </summary>
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class MascotController : ApiController
    {
        private readonly IMascotService _service;

        private Logger logger = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// controller
        /// </summary>
        /// <param name="service">service</param>
        public MascotController(IMascotService service)
        {
            _service = service;
        }

        /// <summary>
        /// 吉祥物列表
        /// </summary>
        /// <param name="search">keyworkd</param>
        /// <returns></returns>
        [HttpGet]
        public PageResult<MascotListVm> List([FromUri]SearchVm search)
        {
            return _service.GetList(search);
        }

        /// <summary>
        /// 建立吉祥物
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <returns></returns>
        [HttpPost]
        public Result<string> CreateSave(MascotDetailVm vmD)
        {
            var httpContext = (System.Web.HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            return _service.GetCreateSave(vmD, userInfo.Account);
        }

        /// <summary>
        /// 吉祥物明細
        /// </summary>
        /// <param name="id">beacon id</param>
        /// <returns></returns>
        [HttpGet]
        public MascotDetailVm Detail(Guid id)
        {
            return _service.GetDetail(id);
        }

        /// <summary>
        /// 編輯吉祥物
        /// </summary>
        /// <param name="vmD"></param>
        /// <returns></returns>
        [HttpPost]
        public Result<string> EditSave(MascotDetailVm vmD)
        {
            var httpContext = (System.Web.HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            return _service.GetEditSave(vmD, userInfo.Account);
        }

        /// <summary>
        /// 入店觸發機率與每日獲得次數
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public List<GuidNameVm> DayList()
        {
            return _service.GetMascotDayList();
        }

        /// <summary>
        /// 吉祥物-升級所需表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public List<GuidNameVm> GradeList()
        {
            return _service.GetMascotGradeList();
        }

        /// <summary>
        /// 獎品獲得率
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public List<GuidNameVm> InteractList()
        {
            return _service.GetInteractList();
        }
    }
}
