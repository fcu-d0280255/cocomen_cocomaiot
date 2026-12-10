using Binodata.ClawApp.Attribute;
using Binodata.Web.Common.Configure;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotGiftPrize;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace Cocoma.ClawApp.Admin.Web.Controllers.Api
{
    /// <summary>
    /// 隨機贈品管理
    /// </summary>
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class MascotGiftPrizeController : ApiController
    {
        private readonly IMascotGiftPrizeService _service;

        /// <summary>
        /// controller
        /// </summary>
        /// <param name="service">service</param>
        public MascotGiftPrizeController(IMascotGiftPrizeService service)
        {
            _service = service;
        }

        /// <summary>
        /// 取得目前機率總合，排除IsEnable = false && IsPublish = false
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public int GetGiftRateAmount()
        {
            return _service.GetGiftRateAmount();
        }

        /// <summary>
        /// 隨機贈品 列表
        /// </summary>
        /// <param name="search">keyworkd</param>
        /// <returns></returns>
        [HttpGet]
        public PageResult<MascotGiftPrizeListVm> List([FromUri]SearchVm search)
        {
            /*
            var httpContext = (System.Web.HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            */
            return _service.GetList(search);
        }

        /// <summary>
        /// 實體獎項 Detail
        /// </summary>
        /// <param name="id">MascotDay Id</param>
        /// <returns></returns>
        [HttpGet]
        public MascotGiftPrizeDetailVm Detail(Guid id)
        {
            return _service.GetDetail(id);
        }

        /// <summary>
        /// 虛擬獎項 Detail
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public MascotGiftVirtualPrizeDetailVm VirtualDetail(Guid id)
        {
            return _service.GetVirtualDetail(id);
        }

        /// <summary>
        /// 建立 實體獎項
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <returns></returns>
        [HttpPost]
        public Result<string> CreateSave(MascotGiftPrizeDetailVm vmD)
        {
            var httpContext = (HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            return _service.GetCreateSave(vmD, userInfo.Account);
        }

        /// <summary>
        /// 建立 虛擬獎項
        /// </summary>
        /// <param name="vmD"></param>
        /// <returns></returns>
        [HttpPost]
        public Result<string> VirtualCreateSave(MascotGiftVirtualPrizeDetailVm vmD)
        {
            var httpContext = (HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            return _service.GetVirtualCreateSave(vmD, userInfo.Account);
        }

        /// <summary>
        /// 編輯實體獎項
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <returns></returns>
        [HttpPost]
        public Result<string> EditSave(MascotGiftPrizeDetailVm vmD)
        {
            var httpContext = (HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            return _service.GetEditSave(vmD, userInfo.Account);
        }

        /// <summary>
        /// 編輯虛擬獎項
        /// </summary>
        /// <param name="vmD"></param>
        /// <returns></returns>
        [HttpPost]
        public Result<string> VirtualEditSave(MascotGiftVirtualPrizeDetailVm vmD)
        {
            var httpContext = (HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            return _service.GetVirtualEditSave(vmD, userInfo.Account);
        }
    }
}
