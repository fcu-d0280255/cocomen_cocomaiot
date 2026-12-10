using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Binodata.ClawDevice.Management.Web.Startup))]
namespace Binodata.ClawDevice.Management.Web
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
