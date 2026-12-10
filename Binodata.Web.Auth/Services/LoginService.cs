
using Binodata.Web.Auth.Models;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.Models;
using Binodata.Web.Extensions.Identity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Binodata.Web.Auth.Services
{
    public static class LoginService
    {
        public static async Task<string> Login(this Controller thiz, LoginModel model)
        {
            ApplicationUser user = await thiz.UserManager().FindAsync(model.Account, model.Password);
            if (user == null)
                return WebOptional.Error("Login: 404");
            else if (user.EmailConfirmed == false)
                return WebOptional.Error("Login: 403");
            else
                return new LoginResult { UserId = user.Id, Account = user.UserName, NickName = user.NickName, Roles = user.Roles().ToArray() }.Stringify();
        }
    }
}