using System.Web.Http;
using Binodata.Web.Common.Services;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class RegisterOTPController : ApiController
    {
        [ApiException]
        [HttpGet]
        public IHttpActionResult Get(string phone)
        {
            var result = JwtWebService.RegisterOTP(phone);
            result.Value.OTP = string.Empty;
            //result.Value.KmsGID = JwtWebService.StatusStr(result.Value.KmsGID);
            if (result)
                return Json( Api.OK(result.Value) );
            else
                return Json( Api.Error(result.ErrorMessage) );
        }
    }
}
