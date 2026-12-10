using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.PropStoreLog;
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
    /// 商城道具交換紀錄
    /// </summary>
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class PropStoreLogController : ApiController
    {
        private readonly IPropStoreLogService _service;

        /// <summary>
        /// controller
        /// </summary>
        /// <param name="service">service</param>
        public PropStoreLogController(IPropStoreLogService service)
        {
            _service = service;
        }

        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        [HttpGet]
        public PageResult<PropStoreLogVm> List([FromUri]PropStoreLogSearchVm search)
        {
            return _service.GetList(search);
        }
    }
}