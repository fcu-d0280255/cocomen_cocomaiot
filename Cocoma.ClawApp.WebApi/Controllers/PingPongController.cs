using System.Linq;
using System.Web.Http;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class PingPongController : ApiController
    {
        [Token]
        [ApiException]
        [HttpGet]
        public IHttpActionResult Get()
        {
            object phone;
            Request.Properties.TryGetValue("phone", out phone);

            string token = Request.Headers.GetValues("token").FirstOrDefault();

            return Json(Api.OK( new { phone=phone, token=token } ));
        }
    }
}



