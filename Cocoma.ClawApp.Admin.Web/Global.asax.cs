using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Cocoma.ClawApp.Admin.Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        /// <summary>
        /// NLog 記錄
        /// </summary>
        //private Logger logger = LogManager.GetCurrentClassLogger();

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            GlobalConfiguration.Configure(LoggerConfig.Register);
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError();
            if (ex is HttpException)
            {
                HttpException httpEx = (HttpException)ex;
                int errorCode = httpEx.GetHttpCode();
                if (errorCode == 404)
                {
                    HttpContext.Current.Response.Redirect("~/Error/Error404");
                }
                else
                {
                    //logger.Error(ex, "Global.Application_Error (1)" + Request.Path);
                }
            }
            else
            {
                //logger.Error(ex, "Global.Application_Error (2)" + Request.Path);
            }
            Server.ClearError();
            HttpContext.Current.Response.Redirect("~/Error/Error404");
        }
    }
}
