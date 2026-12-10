using Cocoma.ClawApp.Business.CoreBusiness.MascotProduct;
using Cocoma.ClawApp.Business.CoreBusiness.MascotProduct.ViewModels;
using System;
using System.Web.Http;
using System.Collections.Generic;
using Cocoma.ClawApp.WebApi.Models;
using Cocoma.ClawApp.WebApi.Extensions;
using Cocoma.ClawApp.WebApi.Attribute;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    /// <summary>
    /// 吉祥物內購項目
    /// </summary>
    public class MascotProductController : ApiController
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [APPVersion]
        [Token]
        [ApiException]
        [HttpGet]
        public MascotResult<List<MascotProductListVm>> Index()
        {
            MascotProductServant servant = new MascotProductServant();

            string timeZone = this.GetClientTimeZone();

            return servant.GetList(timeZone);
        }
    }
}
