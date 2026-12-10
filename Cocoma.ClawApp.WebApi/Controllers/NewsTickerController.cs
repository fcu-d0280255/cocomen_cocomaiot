using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.NewsTickerBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.NewsTickerBusiness.ViewModels;
using Cocoma.ClawApp.WebApi.Attribute;
using System.Web.Http;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class NewsTickerController : ApiController
    {
        /// <summary>
        /// APP推播
        /// </summary>
        [ActionName("Post")]
        [ApiException]
        [HttpPost]
        [Token]
        [CheckMember]
        public IHttpActionResult Post([FromBody]NewsTickerApiViewModel value)
        {
            NewsTickerServant servant = new NewsTickerServant();

            var result = servant.List(value);

            return Json(Api.OK(result.Value));
        }
    }
}