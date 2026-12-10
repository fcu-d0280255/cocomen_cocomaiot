using System.Web.Http;
using Binodata.Web.Common.Services;
using Binodata.Web.Common.Models;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    /// <summary>
    /// TODO: 舊用戶換新手機,必須提供新舊手機號碼
    /// </summary>
    [ApiException]
    public class OTPLoginController : ApiController
    {
        [HttpGet]
        public IHttpActionResult Get(string phone, string otp)
        {
            var result = JwtWebService.OTPLogin(phone, otp);
            if (result)
                return CreateMember( phone, result.Value );
            else
                return Json(Api.Error(result.ErrorMessage));
        }

        private IHttpActionResult CreateMember(string phone, JwtLoginResult token)
        {
            ProfileServant.Create(phone);
            return Json( Api.OK(token) );
        }
    }
}

