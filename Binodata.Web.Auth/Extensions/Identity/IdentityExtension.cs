using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Collections.Generic;


using Binodata.Web.Auth;
using Binodata.Web.Auth.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;


namespace Binodata.Web.Extensions.Identity
{
    public static class IdentityExtension
    {
        public static ApplicationSignInManager SignInManager(this Controller thiz)
        {
            return thiz.HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
        }

        public static ApplicationUserManager UserManager(this Controller thiz)
        {
            return thiz.HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
        }
        
        public static IAuthenticationManager AuthenticationManager(this Controller thiz)
        {
            return thiz.HttpContext.GetOwinContext().Authentication;
        }

        public static IEnumerable<string> Roles(this ApplicationUser user)
        {
            return
                from role in RoleManager().Roles.ToList()
                from user_role in user.Roles.ToList()
                where role.Id == user_role.RoleId
                select role.Name;
        }

        public static void AddErrors(this Controller thiz, IdentityResult result)
        {
            foreach (var error in result.Errors)
                thiz.ModelState.AddModelError("", error);
        }

        public static RoleManager<IdentityRole> RoleManager()
        {
            return new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(DbContext()));
        }

        public static ApplicationDbContext DbContext()
        {
            return new ApplicationDbContext();
        }
    }
}