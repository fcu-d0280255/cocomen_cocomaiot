using System;
using System.Net;
using System.Net.Mail;
using System.Web.Mvc;
using System.Text;
using System.Web;

using Binodata.Libary.Utility;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.Models;
using Binodata.Web.Auth.Services;
using Binodata.MetaTech.Common.Services;
using Binodata.IoT.Library.Helper;

namespace Binodata.Web.Auth.Controllers
{
    public partial class OTPController : Controller
    {
        /// <summary>
        /// 送OTP到Email,沒有申請簡訊服務時的備案
        /// </summary>
        public ActionResult SendToEmail(WebOptional optional)
        {
            VOptional<GenerateOTPModel> model = optional.Get<GenerateOTPModel>();
            if (model)
                return SendToEmailHelper(model.Value);
            else
                return Content(WebOptional.Error(model.ErrorMessage));
        }

        private ActionResult SendToEmailHelper(GenerateOTPModel model)
        {
            var result = OTPHistoryService.Create(model.Email, DateTimeZoneNow.GetTaipeiDateTime().Ticks);
            if (result)
                return SendCodeToEmail(model.Email, model.EmailTitle, result.Value);
            else
                return Content(WebOptional.Error(result.ErrorMessage));
        }


        private ActionResult SendCodeToEmail(string address, string title, string otp)
        {
            SmtpClient client = new SmtpClient("smtp.gmail.com", 587);
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential("gaussian1998@gmail.com", "cxnibfauxqwxaugi");
            client.Send("sean@binodata.com", address, title, otp);

            return Content(new GenerateOTPResult { }.Stringify());
        }

        /// <summary>
        /// 簡訊發送OTP,目前使用簡訊王 
        /// </summary>
        public ActionResult SendToSMS(WebOptional optional)
        {
            VOptional<GenerateOTPModel> model = optional.Get<GenerateOTPModel>();
            if (model)
                return SendToSMSHelper(model.Value);
            else
                return Content(WebOptional.Error(model.ErrorMessage));
        }

        private ActionResult SendToSMSHelper(GenerateOTPModel model)
        {
            var result = OTPHistoryService.Create(model.Email, DateTimeZoneNow.GetTaipeiDateTime().Ticks);
            if (result)
                return SendSMS( model.PhoneNumber, model.EmailTitle, result.Value);
            else
                return Content(WebOptional.Error(result.ErrorMessage));
        }

        private ActionResult SendSMS(string phone, string title, string otp)
        {
            if ( TrySendSMS(phone, title, otp) )
                return Content(new GenerateOTPResult { }.Stringify());
            else
                return Content(WebOptional.Error("Send SMS Error"));
        }

        public static VOptional<string> TrySendSMS(string phone, string title, string otp)
        {
            try
            {
                string content = title + otp ;
                string result = ProtocolService.TextGet( CreateUri(phone,content) ).Trim();
                string[] tokens = result.Split(new char[] { '=' });
                if (tokens.Length == 2 && tokens[0] == "kmsgid" && tokens[1] != "-1")
                    return VOptional<string>.Ok(tokens[1]);
                else
                    return VOptional<string>.Error("簡訊王回報錯誤");
            }
            catch(Exception ex)
            {
                return VOptional<string>.Error( ex.Message );
            }
        }

        private static string CreateUri(string phone, string content)
        {
            byte[] big5Content = Encoding.Convert(Encoding.UTF8, Encoding.GetEncoding(950), Encoding.UTF8.GetBytes(content));
            string urlPatten = "{0}?username={1}&password={2}&dstaddr={3}&smbody={4}";

            return string.Format(urlPatten, "http://api.kotsms.com.tw/kotsmsapi-1.php", "cocomeniot", "60264912cocomen", phone, HttpUtility.UrlEncode(big5Content));
        }


        /// <summary>
        /// 簡訊王測試
        /// </summary>
        public ActionResult Test()
        {
            return SendSMS("0928657289", "您的Cocomen手機驗證碼: ", "123456");
        }
    }
}