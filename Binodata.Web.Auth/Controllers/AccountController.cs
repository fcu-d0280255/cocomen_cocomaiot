using System.Web.Mvc;
using System.Threading.Tasks;

using Microsoft.AspNet.Identity.Owin;

using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.Models;
using Binodata.Libary.Utility;
using Binodata.Web.Auth.Services;

namespace Binodata.Web.Auth.Controllers
{
    public class AccountController : Controller
    {
        [HttpPost]
        public async Task<ActionResult> Login(WebOptional optional)
        {
            VOptional<LoginModel> model = optional.Get<LoginModel>();
            if (model)
                return Content( await this.Login(model.Value) );
            else
                return Content( WebOptional.Error(model.ErrorMessage) );
        }
    }
}