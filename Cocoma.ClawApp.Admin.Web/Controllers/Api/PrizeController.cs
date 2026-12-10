using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.Prize;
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
    /// 贈品資料
    /// </summary>
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class PrizeController : ApiController
    {
        private readonly IPrizeService _service;

        /// <summary>
        /// controller
        /// </summary>
        /// <param name="service">service</param>
        public PrizeController(IPrizeService service)
        {
            _service = service;
        }

        /// <summary>
        /// 贈品資料 列表
        /// </summary>
        /// <param name="search">keyworkd</param>
        /// <returns></returns>
        [HttpGet]
        public PageResult<PrizeListVm> List([FromUri]SearchVm search)
        {
            return _service.GetList(search);
        }

        /// <summary>
        /// 贈品資料 Detail
        /// </summary>
        /// <param name="id">贈品編號 GUID</param>
        /// <returns></returns>
        [HttpGet]
        public PrizeDetailVm Detail(Guid id)
        {
            return _service.GetDetail(id);
        }
    }
}
