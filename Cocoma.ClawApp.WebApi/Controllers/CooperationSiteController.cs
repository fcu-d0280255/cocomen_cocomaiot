using Cocoma.ClawApp.Business.CoreBusiness.CooperationSiteBusiness;
using System.Web.Http;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class CooperationSiteController : ApiController
    {
        [HttpGet]
        public IHttpActionResult Get()
        {
            return Json( CooperationVendorServant.IndexForApi() );
        }
    }
}
