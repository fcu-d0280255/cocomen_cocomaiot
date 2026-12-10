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
    /// 店家管理
    /// </summary>
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class StoreLocationController : ApiController
    {
        private readonly IStoreLocationService _service;

        /// <summary>
        /// controller
        /// </summary>
        /// <param name="service">service</param>
        public StoreLocationController(IStoreLocationService service)
        {
            _service = service;
        }

        /// <summary>
        /// 店家列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public List<StoreLocationVm> List()
        {
            return _service.GetList();
        }

        /// <summary>
        /// 店家列表
        /// </summary>
        /// <param name="id">mascotId</param>
        /// <returns></returns>
        [HttpGet]
        public List<StoreLocationVm> MascotList(Guid? id = null)
        {
            return _service.GetMascotList(id);
        }

        /// <summary>
        /// 店家資訊
        /// </summary>
        /// <param name="id">guid key</param>
        /// <returns></returns>
        [HttpGet]
        public StoreLocationVm Detail(Guid id)
        {
            return _service.GetDetail(id);
        }
    }
}
