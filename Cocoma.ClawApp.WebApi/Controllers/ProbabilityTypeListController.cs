using System.Web.Http;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using Cocoma.ClawApp.WebApi.Attribute;


namespace Cocoma.ClawApp.WebApi.Controllers
{
    /// <summary>
    /// 機率型GameType == 1
    /// </summary>
    public class ProbabilityTypeListController : ApiController
    {
        [ApiException]
        [HttpPost]
        public IHttpActionResult Post()
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                var result = servant.ProbabilityTypeIndex();
                return Json(Api.OK(result));
            }
        }
    }
}
