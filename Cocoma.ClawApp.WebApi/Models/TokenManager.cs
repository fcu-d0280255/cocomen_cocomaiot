using System.Web;

namespace Cocoma.ClawApp.WebApi.Models
{
    public class AccountManager
    {
        public static string GetPhone()
        {
            return HttpContext.Current.Request.Headers["phone"];
        }
    }
}