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
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotProductLog;

namespace Cocoma.ClawApp.Admin.Web.Controllers.Api
{
    /// <summary>
    /// 吉祥物內購項目-訂單紀錄
    /// </summary>
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class MascotProductLogController : ApiController
    {
        private readonly IMascotProductLogService _service;

        /// <summary>
        /// controller
        /// </summary>
        /// <param name="service">service</param>
        public MascotProductLogController(IMascotProductLogService service)
        {
            _service = service;
        }

        /// <summary>
        /// 取得目前購買紀錄出現過的幣別
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public List<string> CurrencyCodeList()
        {
            return _service.GetCurrencyCodeList();
        }

        /// <summary>
        /// 付款狀態代號清單
        /// 付款狀態-0:未付款；1:已付款；2:付款失敗；3:已退款
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public List<MascotProductLogPayStatusVm> PayStatusList()
        {
            return _service.GetPayStatusList();
        }


        /// <summary>
        /// list by user
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        [HttpGet]
        public PageResult<MascotProductLogByUserVm> ListByUser([FromUri]MascotProductLogByUserSearchVm search)
        {
            return _service.GetListByUser(search);
        }

        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        [HttpGet]
        public PageResult<MascotProductLogVm> List([FromUri]MascotProductLogSearchVm search)
        {
            return _service.GetList(search);
        }

        /// <summary>
        /// 修改付款狀態
        /// </summary>
        /// <param name="logId">訂單編號</param>
        /// <param name="payStatus">狀態-0:未付款；1:已付款；2:付款失敗；3:已退款</param>
        /// <returns></returns>
        [HttpPost]
        public Result<string> CreateSave(MascotProductLogEditVm editVm)
        {
            var httpContext = (System.Web.HttpContextBase)Request.Properties["MS_HttpContext"];
            var userInfo = UserInfoService.Get(httpContext);
            return _service.GetUpdateSave(editVm.LogId, editVm.PayStatus, userInfo.Account);
        }
    }
}
