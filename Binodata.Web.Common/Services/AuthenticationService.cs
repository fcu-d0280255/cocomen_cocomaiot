using Binodata.Libary.Utility;
using Binodata.Web.Common.Models;
using Binodata.Web.Common.Configure;

namespace Binodata.MetaTech.Common.Services
{
    public static class AuthenticationService
    {
        public static VOptional<LoginResult> Login(string account, string password)
        {
            return ProtocolService.EncryptionPost<LoginModel,LoginResult>
                ( 
                    new LoginModel { Account = account, Password = password }, 
                    IWebConfigure.AuthServerDomainName() + "/Account/Login"
                );
        }

        public static VOptional<ResetPasswordResult> ResetPassword(string account, string password)
        {
            return ProtocolService.EncryptionPost<ResetPasswordModel, ResetPasswordResult>
                (
                    new ResetPasswordModel { Account = account, Password = password },
                    IWebConfigure.AuthServerDomainName() + "/ManageAccount/ResetPassword"
                );
        }

        public static VOptional<RegisterResult> RegisterDirectConfirm(RegisterModel model)
        {
            return Register(model, "/Register/DirectConfirm");
        }

        public static VOptional<RegisterResult> RegisterNotConfirm(RegisterModel model)
        {
            return Register(model, "/Register/CreateOnly");
        }

        public static VOptional<RegisterResult> RegisterOTPConfirm(string account, string password, string email, string role, string otp)
        {
            var model = new RegisterModel { Account = account, Email = email, Password = password, Role = role, OTP = otp };
            return Register( model, "/Register/OTPConfirm");
        }

        public static VOptional<RegisterResult> RegisterEmailOTPConfirm(RegisterModel model)
        {
            return Register( model, "/Register/EmailOTPConfirm");
        }

        public static VOptional<DeleteResult> Delete(string account)
        {
            return ProtocolService.EncryptionPost<DeleteModel, DeleteResult>
            (
                new DeleteModel { Account = account },
                IWebConfigure.AuthServerDomainName() + "/Register/Delete"
            );
        }

        private static VOptional<RegisterResult> Register(RegisterModel model, string action)
        {
            return ProtocolService.EncryptionPost<RegisterModel, RegisterResult>
                (
                    model,
                    IWebConfigure.AuthServerDomainName() + action
                );
        }
    }
}