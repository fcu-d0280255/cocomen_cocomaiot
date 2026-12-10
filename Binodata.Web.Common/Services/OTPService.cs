using Binodata.Libary.Utility;
using Binodata.MetaTech.Common.Services;
using Binodata.Web.Common.Configure;
using Binodata.Web.Common.Models;

namespace Binodata.Web.Common.Services
{
    public static class OTPService
    {
        public static VOptional<GenerateOTPResult> SendToEmail(string email, string title)
        {
            return ProtocolService.EncryptionPost<GenerateOTPModel, GenerateOTPResult>
                        (
                            new GenerateOTPModel { Email = email, EmailTitle = title },
                            IWebConfigure.AuthServerDomainName() + "/OTP/SendToEmail"
                        );
        }
    }
}
