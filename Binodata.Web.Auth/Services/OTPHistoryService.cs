using System;
using Binodata.Libary.Otp;
using Binodata.Libary.Utility;
using Binodata.Web.Auth.Models;
using Binodata.Web.Auth.Utility;
using Binodata.Web.Auth.ActiveRecord;
using Binodata.IoT.Library.Helper;

namespace Binodata.Web.Auth.Services
{
   public static class OTPHistoryService
    {
        private const long OneDay = 86400;
        public static VOptional<string> Create(string eigenvalue, long ticksNow)
        {
            var quotaEnought = CheckQuota(eigenvalue, ticksNow);
            if (quotaEnought)
                return StoreCode(eigenvalue, ticksNow);
            else
                return VOptional<string>.Error(quotaEnought.ErrorMessage);
        }

        public static VOptional<string> CreateNoLimit(string eigenvalue)
        {
            return StoreCode(eigenvalue, DateTimeZoneNow.GetTaipeiDateTime().Ticks);
        }

        public static VOptional<bool> Confirm(string eigenvalue, string otp)
        {
            OTPValidator validator = new OTPValidator();
            
            return validator.Confirm( eigenvalue, otp).Result;
        }
        
        private static VOptional<bool> CheckQuota(string eigenvalue, long ticksNow)
        {
            var result = OTPVerifyRecord.Count( record =>  record.EigenValue == eigenvalue && ((ticksNow - record.CreatedTime) / 10000000 < OneDay));

            return CheckQuotaResult(result);
        }

        private static VOptional<bool> CheckQuotaResult(VOptional<int> result)
        {
            if (!result)
                return VOptional<bool>.Error(result.ErrorMessage);
            if (result.Value >= 10)
                return VOptional<bool>.Error("Quota is not enought");

            return VOptional<bool>.Ok(true);
        }

        private static VOptional<string> StoreCode(string eigenvalue, long ticksNow)
        {
            var otp = ActiveCode(new CellPhoneOtpGenerator { CellPhoneNumber = eigenvalue, OTPPrefixLength = 6 }, ticksNow);
            if (otp)
            {
                var create = SaveOTP(eigenvalue, ticksNow, otp.Value);
                if (create == false )
                    return VOptional<string>.Error(create.ErrorMessage);
            }

            return otp;
        }

        private static VOptional<OTPVerify> SaveOTP(string eigenvalue, long ticksNow, string otp)
        {
            return OTPVerifyRecord.Create(new OTPVerify
            {
                EigenValue = eigenvalue,
                ActiveCode = otp,
                CreatedTime = ticksNow,
                ErrorCount = 0
            });
        }

        /// <summary>
        ///  發出不重複的otp
        /// </summary>
        private static VOptional<string> ActiveCode(CellPhoneOtpGenerator g, long ticksNow)
        {
            for (int retry=1; retry <= 10; ++ retry)
            {
                var result = g.GenerateCode().MaskCode;
                var queryExist= OTPVerifyRecord.Any( m => m.ActiveCode == result && ((ticksNow - m.CreatedTime) / 10000000 < OneDay));

                if (queryExist == false)
                    return VOptional<string>.Error(queryExist.ErrorMessage);
                else if(queryExist.Value==false)
                    return VOptional<string>.Ok(result);
            }

            return VOptional<string>.Error("otp 分發過多,需重新釋出用過的otp,或等待24小時");
        }
    }

}