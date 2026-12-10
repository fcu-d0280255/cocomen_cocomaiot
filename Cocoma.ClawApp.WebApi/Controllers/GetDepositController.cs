using System.Web.Http;
using System.Transactions;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Models;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness.ViewModel;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness;
using Cocoma.ClawApp.WebApi.Extensions;
using Cocoma.ClawApp.Business.ViewModels;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class GetDepositController : ApiController
    {
        [Route("api/GetDeposit")]
        [Token]
        [ApiException]
        [HttpGet]
        public IHttpActionResult Get()
        {
            var user = new UserInfoModel(Request);
            MemberServant servant =new MemberServant();

            string timeZone = this.GetClientTimeZone();

            var vm = servant.GetDeposit(user.Phone, timeZone);

            return Json(Api.OK(vm));
        }

        [ActionName("PostDeposit")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult PostDeposit([FromBody]GetPageViewModel vms)
        {
            var user = new UserInfoModel(Request);
            MemberServant servant = new MemberServant();

            string timeZone = this.GetClientTimeZone();

            var vm = servant.PostDeposit(user.Phone, timeZone, vms);

            return Json(Api.OK(vm));
        }

        [ActionName("PostCostDeposit")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult PostCostDeposit([FromBody]GetPageViewModel vms)
        {
            var user = new UserInfoModel(Request);
            MemberServant servant = new MemberServant();

            string timeZone = this.GetClientTimeZone();

            var vm = servant.PostCostDeposit(user.Phone, timeZone, vms);

            return Json(Api.OK(vm));
        }

        [ActionName("PostCoin")]
        [Token]
        [HttpPost]
        public IHttpActionResult PostCoin([FromBody]GetPageViewModel vms)
        {
            var user = new UserInfoModel(Request);
            using (MemberServant servant = new MemberServant())
            {
                var vm = servant.PostCoin(user.Phone, vms);
                return Json(Api.OK(vm));
            }
        }
    }
}