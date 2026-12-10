using System.Web.Http;
using Binodata.ClawDevice.Management.Business.CoreBusiness.HelperBusiness;
using Binodata.ClawDevice.Management.Web.ViewModel.Account;
using Binodata.MetaTech.Common.Services;
using Binodata.Common.Services;
using Binodata.ClawDevice.Management.Web.Attribute;

namespace Binodata.ClawDevice.Management.Web.Controllers.Api
{
    public class CommLoginController : ApiController
    {
        [HttpPost]
        public IHttpActionResult Post([FromBody]LoginViewModel model)
        {
            var result = AuthenticationService.Login(model.Account, model.Password);
            if ( result )
                return Json( ApiHelper.OK(AccountService.Encryto(result.Value)) );
            else
                return Json( ApiHelper.Error(result.ErrorMessage) );
        }

        /*[CommAuthorize(Roles = "管理者,主機管理者")]
        [HttpGet]
        public IHttpActionResult Test()
        {
            return Json( AccountService.Decrypto("gT4vNnlpty7xz/kQjvxpw4WL2KYNUo6YRLGiZ7ZQt5Pq0r4N9c7vOAZlnqUEmVjiQIKOIeWIgKKSwMymlP7Dpe4DyPboubH+YWRCOsksCiN3YAGQM5fhJ7x9q3xqjVn8LD1wfsQ+sQrI3J7C/x/4sFA/kt1ZUf+shQZsHTIbQXXbkb8VyU5iGRA9AnBMfxBfvPiTdBBCj44ZqPG1MUgRTceVRUxJf7yXswxbF4AreFS56g6c+9ipF4W3uCB8UYDJOfkmcgiyDWrERtvcTq9ZeA==") );
        }*/
    }
}
