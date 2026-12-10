using Binodata.Web.Auth.Models;
using Binodata.Web.Common.Configure;
using Binodata.Web.Extensions.Identity;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security.DataProtection;
using Owin;

[assembly: OwinStartupAttribute(typeof(Binodata.Web.Auth.Startup))]
namespace Binodata.Web.Auth
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
            CreateDefaultData();
        }

        private void CreateDefaultData()
        {
            CreateRoles();

            CreateSA( "binodata", "sean@binodata.com");
        }

        private void CreateRoles()
        {
            foreach (string role in IWebConfigure.Roles())
                CreateRoleIfNotExist(role);
        }

        private void CreateRoleIfNotExist(string name)
        {
            RoleManager<IdentityRole> roleManager = IdentityExtension.RoleManager();
            if ( roleManager.RoleExists(name)==false )
                roleManager.Create(new IdentityRole() { Name = name });
        }

        private void CreateSA(string account, string email)
        {
            if ( UserManager().FindByName(account) == null )
                CreateConfirmedSA(account,email);
        }

        private void CreateConfirmedSA(string account, string email)
        {
            ApplicationUser user = new ApplicationUser { UserName = account, Email = email };
            if ( UserManager().Create(user, "123456").Succeeded )
                ConfirmeSA( user.Id );
        }

        private void ConfirmeSA(string userId)
        {
            UserManager<ApplicationUser> userManager = UserManager();

            userManager.AddToRole( userId, "sa");
            userManager.ConfirmEmail( userId, userManager.GenerateEmailConfirmationToken(userId));
        }
        
        private UserManager<ApplicationUser> UserManager()
        {
            UserManager<ApplicationUser> result = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>( IdentityExtension.DbContext() ));

            result.UserTokenProvider = TokenProvider();
            return result;
        }

        private IUserTokenProvider<ApplicationUser,string> TokenProvider()
        {
            IDataProtector DataProtector = new DpapiDataProtectionProvider("AuthServer").Create("EmailConfirmation");
            return new DataProtectorTokenProvider<ApplicationUser>( DataProtector );
        }
    }
}
