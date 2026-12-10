using System.Web.Configuration;

namespace Binodata.Web.Common.Configure
{
    public static class IWebConfigure
    {
        public static string AuthServerDomainName()
        {
            return WebConfigurationManager.AppSettings["AuthServerDomainName"];
        }

        public static string Storage()
        {
            try
            {
                return WebConfigurationManager.AppSettings["Storage"];
            }
            catch
            {
                return string.Empty;
            }
        }

        public static string UUID()
        {
            try
            {
                string result = WebConfigurationManager.AppSettings["UUID"];
                return string.IsNullOrEmpty(result) ? "unknow" : result;
            }
            catch
            {
                return "unknow";
            }
        }

        public static string[] Roles()
        {
            return WebConfigurationManager.AppSettings["Roles"].Split(new[] { ',' });
        }
    }
}