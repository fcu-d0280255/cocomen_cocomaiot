using Binodata.Web.Common.Communicate;
using Binodata.Web.Extensions.Identity;
using System.Threading.Tasks;
using System.Web.Configuration;
using System.Web.Mvc;

namespace Binodata.Web.Auth.Extensions.Confirm
{
    public static class ConfirmExtension
    {
        public static async Task ConfirmEmailDirect(this Controller thiz, string userId)
        {
            var code = await thiz.UserManager().GenerateEmailConfirmationTokenAsync(userId);
            await thiz.UserManager().ConfirmEmailAsync(userId, code);
        }


        public static async Task SendEmailConfirmUrl(this Controller thiz, string userId, string callBackAction)
        {
            string url = await thiz.GenerateConfirmUrl( userId, callBackAction);
            await thiz.UserManager().SendEmailAsync( userId, "確認密碼", url);
        }

        public static async Task SendEmailConfirmCode(this Controller thiz, string userId)
        {
            string code = await thiz.UserManager().GenerateEmailConfirmationTokenAsync(userId);
            await thiz.UserManager().SendEmailAsync(userId, "binodata帳號認證碼", code);
        }

        public static async Task<bool> ConfirmEmailCode(this Controller thiz, string ec)
        {
            EmailConfirmResponse parameter = EmailConfirmResponse.DeSerial(ec);
            if (parameter)
            {
                var result = await thiz.UserManager().ConfirmEmailAsync(parameter.UserId, parameter.Code);
                return result.Succeeded;
            }
            return false;
        }

        private static async Task<string> GenerateConfirmUrl(this Controller thiz, string userId, string callBackAction)
        {
            EmailConfirmResponse parameter = new EmailConfirmResponse
            {
                UserId = userId,
                Code = await thiz.UserManager().GenerateEmailConfirmationTokenAsync(userId)
            };

            string address = WebConfigurationManager.AppSettings["EmailConfirmCallBack"];
            return string.Format("{0}/{1}/?ec={2}", address, callBackAction, parameter.UrlEncode());
        }
    }
}