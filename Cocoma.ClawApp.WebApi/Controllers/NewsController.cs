

using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Models;
using System.Web.Http;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class NewsController : ApiController
    {
        /// <summary>
        /// 最新消息列表
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("List")]
        [HttpGet]
        public IHttpActionResult List()
        {
            NewsServant servant = new NewsServant();

            var result = servant.List(true);

            return Json(Api.OK(result));
        }

        //for official website api
        [ActionName("NewsList")]
        [HttpGet]
        public IHttpActionResult NewsList()
        {
            NewsServant servant = new NewsServant();

            var result = servant.List(true);

            return Json(Api.OK(result.Value));
        }

    }
}