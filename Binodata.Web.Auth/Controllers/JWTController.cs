using System;
using System.Web.Mvc;

using Binodata.Libary.Utility;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.Models;
using Binodata.Web.Common.Services;
using Binodata.Web.Auth.ActiveRecord;
using Binodata.Web.Auth.Services;

namespace Binodata.Web.Auth.Controllers
{
    public class JWTController : Controller
    {
        [HttpPost]
        public ActionResult RegisterOTP(WebOptional optional)
        {
            return CatchOptional( optional.Get<JwtRegisterModel>(), model => {

                return CatchOptional( JWTService.RegisterOTP(model.Phone), otp =>
                {
                    return CatchOptional( OTPController.TrySendSMS( model.Phone, "您的Cocomen手機驗證碼: ", otp), placeholder => {

                        return Content(new JwtRegisterResult { OTP = otp, KmsGID = placeholder }.Stringify());
                    });
                });
            });
        }

        [HttpPost]
        public ActionResult OTPLogin(WebOptional optional)
        {
            return CatchOptional(optional.Get<JwtLoginModel>(), model =>
           {
               return CatchOptional(JWTService.OTPLogin(model.Phone, model.OTP), token =>
              {
                  return Content(new JwtLoginResult { Token = token }.Stringify());
              });
           });
        }

        [HttpPost]
        public ActionResult VerifyToken(WebOptional optional)
        {
            return CatchOptional(optional.Get<JwtVerifyModel>(), model => {

                return CatchOptional( JWTService.Verify( model.Phone, model.Token), phone => {

                    return Content(new JwtVerifyResult().Stringify());
                });
            });
        }

        private ActionResult CatchOptional<T>(VOptional<T> model, Func<T, ActionResult> func)
        {
            if (model)
                return func(model.Value);
            else
                return Content(WebOptional.Error(model.ErrorMessage));
        }


        /// <summary>
        /// 直接測試,聊勝於無
        /// </summary>
        public ActionResult Test()
        {
            string phone = "0928657289";
            JWTRecordT.Delete( m => true );
            OTPVerifyRecordT.Delete( m => true );

            var registerOTP = JwtWebService.RegisterOTP(phone);
            if (!registerOTP)
                return Content(registerOTP.ErrorMessage);

            var otp = OTPVerifyRecord.Single(m => m.EigenValue == phone);
            if (!otp)
                return Content("沒有otp 紀錄---" + otp.ErrorMessage);

            if( otp.Value.ActiveCode != registerOTP.Value.OTP)
                return Content("與資料庫otp不符");

            var login = JwtWebService.OTPLogin(phone, otp.Value.ActiveCode);
            if (!login)
                return Content(login.ErrorMessage);

            var token = JWTRecord.Single(m => m.EigenValue == phone);
            if (!token)
                return Content("沒有token 紀錄---" + token.ErrorMessage);

            if (token.Value.Token != login.Value.Token)
                return Content("回傳的token不符合");

            var verify1 = JwtWebService.VerifyToken(phone, token.Value.Token);
            if(!verify1)
                return Content(verify1.ErrorMessage);

            var verify2 = JwtWebService.VerifyToken( phone, "a" + token.Value.Token);
            if (verify2)
                return Content("騙局揭穿,錯誤Token應該會驗證失敗");

            var verify3 = JwtWebService.VerifyToken(phone, token.Value.Token + "b" );
            if (verify3)
                return Content("騙局揭穿,錯誤Token簽章錯誤應該會驗證失敗");

            var verify4 = JwtWebService.VerifyToken("0911000000", token.Value.Token);
            if (verify4)
                return Content("騙局揭穿,不同裝置應該驗證失敗");

            return Content("Test Ok ");    
        }
    }
}


