using System.Web;
using System.Linq;
using Binodata.Web.Common.SymmetryEncryption;
using System;
using Binodata.IoT.Library.Helper;

namespace Binodata.Web.Common.Cookie
{
    public class EncryptionCookie
    {
        public EncryptionCookie(HttpContext context)
        {
            this.request    = context.Request;
            this.response = context.Response;
        }
        
        public string Get(string id)
        {
            if (request.Cookies.AllKeys.Contains(id))
                return Decode(request.Cookies.Get(id).Value);
            else
                return "";
        }

        public void Update(string id, string value)
        {
            if (request.Cookies.AllKeys.Contains(id))
                Remove(id);

            Create(id,value);
        }

        public void Delete(string id)
        {
            Remove(id);

            HttpCookie myCookie = new HttpCookie(id);
            myCookie.Expires = DateTimeZoneNow.GetTaipeiDateTime().AddDays(-1d);
            response.Cookies.Add(myCookie);
        }

        private void Remove(string id)
        {
            response.Cookies.Remove(id);
            request.Cookies.Remove(id);
        }

        private void Create(string id, string value)
        {
            HttpCookie cookie = new HttpCookie(id, Encode(value)) { HttpOnly = true };
            //cookie.Expires = DateTime.Now.AddDays(1d);
            response.Cookies.Add(cookie);
            request.Cookies.Add(cookie);
        }

        private static string Encode(string source)
        {
            return EncryptionTools.cookie.Encrypto(source);
        }

        private static string Decode(string source)
        {
            return EncryptionTools.cookie.Decrypto(source);
        }
        
        private readonly HttpRequest request;
        private readonly HttpResponse response;
    }
}
