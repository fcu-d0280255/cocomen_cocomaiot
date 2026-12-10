using System.Web.Http;
using System.Transactions;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Models;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness.ViewModel;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class GetLvlController : ApiController
    {
        [Token]
        [ApiException]
        [HttpGet]
        public IHttpActionResult Get()
        {
            var user = new UserInfoModel(Request);
            var vm = ProfileServant.GetLvl(user.Phone);

            return Json(Api.OK(vm));
        }
    }
}