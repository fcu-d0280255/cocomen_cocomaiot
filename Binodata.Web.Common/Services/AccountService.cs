using Binodata.Web.Common.Configure;
using Binodata.Web.Common.Cookie;
using Binodata.Web.Common.Models;
using Binodata.Web.Common.SymmetryEncryption;
using Newtonsoft.Json;
using System.Web;

namespace Binodata.Common.Services
{
    public static class AccountService
    {
        public static void Update<Model>(Model model, HttpContext context)
        {
            var cookie = new EncryptionCookie(context);

            cookie.Update( Key(), JsonConvert.SerializeObject(model));
        }

        public static Model Get<Model>(HttpContext context)
        {
            var cookie = new EncryptionCookie(context);

            return JsonConvert.DeserializeObject<Model>( cookie.Get( Key() ) );
        }

        public static void Delete(HttpContext context)
        {
            var cookie = new EncryptionCookie(context);

            cookie.Delete(Key());
        }

        public static string Encryto(LoginResult model)
        {
            return EncryptionTools.apiCookie.Encrypto(JsonConvert.SerializeObject(model));
        }

        public static LoginResult Decrypto(string token)
        {
            try
            {
                var decode = EncryptionTools.apiCookie.Decrypto(token);
                return JsonConvert.DeserializeObject<LoginResult>(decode);
            }
            catch
            {
                return LoginResult.Anonymous();
            }
        }

        private static string Key()
        {
            return IWebConfigure.UUID().GetHashCode().ToString();
        }
    }
}

