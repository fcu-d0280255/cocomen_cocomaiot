using System.Text;
using Binodata.Libary.Otp;
using Binodata.Libary.Utility;
using Binodata.Web.Auth.ActiveRecord;
using Binodata.Web.Auth.Models;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.Jwt;
using Binodata.Web.Common.SymmetryEncryption;

namespace Binodata.Web.Auth.Services
{
    class EncrytionMessage : AbstractEncryptionDTO
    {
        public string Phone { get; set; }
        public override SimpleEncryption Encryption()
        {
            return EncryptionTools.authServer;
        }
    }

    public static class JWTService
    {
        public static VOptional<string> RegisterOTP(string phone)
        {
            return OTPHistoryService.CreateNoLimit(phone);
        }

        public static VOptional<string> OTPLogin(string phone, string otp)
        {
            byte[] secretKey = GenerateSecretKey(phone);
            string token = JWTUtility.Encode( secretKey, new EncrytionMessage { Phone = phone } );

            var confirm = OTPHistoryService.Confirm(phone, otp);
            if (confirm)
            {
                var jwt = JWTRecord.Create(new JsonWebToken { EigenValue = phone, SecretKey = secretKey, Token = token });
                if (jwt)
                    return VOptional<string>.Ok(token);
                else
                    return VOptional<string>.Error( jwt.ErrorMessage );
            }
            else
            {
                return VOptional<string>.Error( confirm.ErrorMessage );
            }
        }

        public static VOptional<string> Verify(string token)
        {
            var key = JWTRecord.Single(m => m.Token == token);
            if (key)
                return DecodeToPhone( key.Value.SecretKey, token );
            else            
                return VOptional<string>.Error("authenticate fails");
        }

        public static VOptional<string> Verify(string verifyPhone, string token)
        {
            var phone = Verify(token);
            if (phone && phone.Value != verifyPhone)
                return VOptional<string>.Error("Device Id Is Different");
            else
                return phone;
        }

        private static VOptional<string> DecodeToPhone( byte[] secretKey , string token)
        {
            var payload = JWTUtility.Decode( secretKey, token);
            if (payload)
                return VOptional<string>.Ok(payload.Value.DecodeDTO<EncrytionMessage>().Phone);
            else
                return VOptional<string>.Error("token signage fails");
        }

        private static byte[] GenerateSecretKey(string eigenvalue)
        {
            var g = new CellPhoneOtpGenerator { CellPhoneNumber = eigenvalue, OTPPrefixLength = 16 };
            return UTF8Encoding.UTF8.GetBytes(g.GenerateCode().MaskCode);
        }
    }
}