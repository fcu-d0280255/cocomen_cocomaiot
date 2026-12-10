using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using Cocoma.ClawApp.WebApi.Attribute;
using System.Web.Http;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class PublishPrizeListController : ApiController
    {
        [ApiException]
        [HttpPost]
        public IHttpActionResult Post()
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                var result = servant.PublishIndex();
                return Json(Api.OK(result.Value));
            }
        }
    }
}
