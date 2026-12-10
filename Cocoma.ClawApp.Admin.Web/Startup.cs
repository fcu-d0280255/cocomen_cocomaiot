using Microsoft.Owin;
using Owin;
using System.Web.Http;

[assembly: OwinStartupAttribute(typeof(Cocoma.ClawApp.Admin.Web.Startup))]
namespace Cocoma.ClawApp.Admin.Web
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            var config = new HttpConfiguration();

            AutofacConfig.Bootstrapper(app, config);
            ConfigureAuth(app);
        }
    }
}