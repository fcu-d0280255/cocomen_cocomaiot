using System.Web.Http;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class BallByNumberController : ApiController
    {
        [ApiException]
        [HttpGet]
        public IHttpActionResult Post()
        {
             return Json( Api.OK(BallServant.IndexByNumber()) );
        }
    }
}


