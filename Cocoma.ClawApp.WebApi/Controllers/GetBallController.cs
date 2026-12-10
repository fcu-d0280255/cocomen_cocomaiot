using System.Web.Http;
using System.Transactions;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Models;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness.ViewModel;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class GetBallController : ApiController
    {
        [Route("api/GetBall")]
        [Token]
        [ApiException]
        [HttpGet]
        public IHttpActionResult Get()
        {
            var user = new UserInfoModel(Request);
            var vm = ProfileServant.GetBall(user.Phone);

            return Json(Api.OK(vm));
        }

        [ActionName("NewGetBall")]
        [Token]
        [ApiException]
        [HttpGet]
        public IHttpActionResult NewGet()
        {
            var user = new UserInfoModel(Request);
            var vm = ProfileServant.NewGetBall(user.Phone);

            return Json(Api.OK(vm));
        }

        [ActionName("PurchaseBallPocketUpper")]
        [Token]
        [ApiException]
        [HttpGet]
        public IHttpActionResult PurchaseBallPocketUpper()
        {
            var user = new UserInfoModel(Request);
            using(ProfileServant servant = new ProfileServant())
            {
                var result = servant.PurchaseBallPocketUpper(user.Phone);
                return Json(Api.OK(result));
            }
        }
    }
}