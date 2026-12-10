using System.Web.Http;
using System.Transactions;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Models;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness.ViewModel;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class RemoveBallController : ApiController
    {
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult Post([FromBody]RemoveBallViewModel vm)
        {
            var user = new UserInfoModel(Request);
            using (TransactionScope scope = new TransactionScope())
            {
                var getBall = ProfileServant.CostBallPocket(user.Phone, vm.Balls);
                scope.Complete();
                return Json(Api.OK(getBall));
            }
        }

        [Token]
        [ApiException]
        [HttpGet]
        public IHttpActionResult Test()
        {
            ProfileServant.CostBallPocket("0928657289", new int[] { 1, 3 });
            return Json(Api.OK( new {} ));
        }
    }
}
