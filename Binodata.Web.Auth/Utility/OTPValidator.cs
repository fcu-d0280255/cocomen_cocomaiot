using System;
using System.Linq;
using Binodata.Libary.Utility;
using Binodata.Web.Auth.ActiveRecord;
using Binodata.IoT.Library.Helper;

namespace Binodata.Web.Auth.Utility
{
    public class OTPValidator
    {
        private const long tenMinutes = 60 * 10;
        public VOptional<bool> Result { get; private set; }

        public OTPValidator()
        {
            Result = VOptional<bool>.Ok(true);
        }

        public OTPValidator Confirm(string email, string otp)
        {
            Result = VOptional<bool>.Ok(true);

            ArrayChains().Any(chain =>
            {
                chain(email, otp);
                return Result == false;
            });
            return this;
        }

        private Action<string, string>[] ArrayChains()
        {
            return new Action<string, string>[]
           {
                IsOTPNewest,
                IsOTPTimeOut,
                IsOTPErrorLimit,
                ConsumeOTP
           };
        }
        
        private void IsOTPNewest(string email, string otp)
        {
            var mostNew = OTPVerifyRecord.Max( m => m.EigenValue == email , m => m.CreatedTime);
            if (mostNew)
                Result = FindMatchCode(email, otp, mostNew.Value);
            else
                Result = VOptional<bool>.Error(mostNew.ErrorMessage);
        }

        private VOptional<bool> FindMatchCode(string email, string otp, long mostNew)
        {
            var queryResult = OTPVerifyRecord.Single(record => record.EigenValue == email && record.CreatedTime == mostNew);
            if (!queryResult)
                return VOptional<bool>.Error(queryResult.ErrorMessage);
            else if (queryResult.Value.ActiveCode != otp)
                return IncrementErrorTime(queryResult.Value.Id);
            else
                return VOptional<bool>.Ok(true);
        }

        private void IsOTPTimeOut(string email, string otp)
        {
            long ticks = DateTimeZoneNow.GetTaipeiDateTime().Ticks;
            var queryResult = OTPVerifyRecord.Any(record => record.EigenValue == email && record.ActiveCode == otp && ((ticks - record.CreatedTime) / 10000000 <= tenMinutes));
            if (!queryResult)
                Result = VOptional<bool>.Error(queryResult.ErrorMessage);
            else if (!queryResult.Value)
                Result = VOptional<bool>.Error("Opps...OTP Timeout");
            else
                Result = VOptional<bool>.Ok(true);
        }


        private void IsOTPErrorLimit(string email, string otp)
        {
            var queryResult = OTPVerifyRecord.Single(record => record.ActiveCode == otp);
            if (!queryResult)
                Result = VOptional<bool>.Error(queryResult.ErrorMessage);
            else if (queryResult.Value.ErrorCount >= 10)
                Result = VOptional<bool>.Error("Opps...The OTP Had Be Used");
            else if (queryResult.Value.ErrorCount >= 3)
                Result = VOptional<bool>.Error("Opps...The OTP Attatch Limit");
            else
                Result = VOptional<bool>.Ok(true);
        }

        private void ConsumeOTP(string email, string otp)
        {
            var queryResult = OTPVerifyRecord.Update(m => m.ActiveCode == otp, entity => entity.ErrorCount = 10);
            if (queryResult)
                Result = VOptional<bool>.Ok(true);
            else
                Result = VOptional<bool>.Error(queryResult.ErrorMessage);
        }

   

        private VOptional<bool> IncrementErrorTime(int Id)
        {
            OTPVerifyRecord.Update(Id, entity => entity.ErrorCount += 1);
            return VOptional<bool>.Error( string.Format("Opps...OTP is not match...please check time zone") );
        }
    }
}