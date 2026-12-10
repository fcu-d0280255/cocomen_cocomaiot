using System.Web.Http;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness.ViewModel;
using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class UpdateBallByNumberController : ApiController
    {
        [ApiException]
        [HttpPost]
        public IHttpActionResult Post([FromBody] UpdateNumberViewModel vm)
        {
            BallServant.Update(vm);
            return Json( Api.OK(vm) );
        }
    }
}
