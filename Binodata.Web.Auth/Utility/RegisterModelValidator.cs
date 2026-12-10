using System;
using System.Threading.Tasks;

using Binodata.Web.Auth.ActiveRecord;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.Models;
using Binodata.Web.Common.Constants;
using Binodata.Libary.Utility;
using Binodata.Web.Auth.Services;

namespace Binodata.Web.Auth.Utility
{
    static class RegisterModelValidator
    {
        public static async Task<string> Confirm(this RegisterModel model, Func<Task<string>> func)
        {
            switch (model.ValidateType)
            {
                case RegisterType.EmailCanNotRepeat:
                    return await (new EmailCanNotRepeat()).Validate(model, func);

                case RegisterType.EmailPhoneAtLeastOne:
                    return await (new EmailPhoneAtLeastOne()).Validate(model, func);

                case RegisterType.OTPConfirm:
                    return await (new OTPConfirm()).Validate(model, func);

                case RegisterType.NotNeed:
                    return await (new NotNeed()).Validate(model, func);

                default:
                    return await (new EmailCanNotRepeat()).Validate(model, func);
            }
        }
    }

    interface RegisterValidator
    {
        Task<string> Validate(RegisterModel model, Func<Task<string>> func);
    }

    class NotNeed : RegisterValidator
    {
        public async Task<string> Validate(RegisterModel model, Func<Task<string>> func)
        {
            return await func();
        }
    }

    class EmailCanNotRepeat : RegisterValidator
    {
        public async Task<string> Validate(RegisterModel model, Func<Task<string>> func)
        {
            if (string.IsNullOrEmpty(model.Email))
                return WebOptional.Error("Email Can Not Empty", RegisterError.EmailEmptyForbiden);

            if (ApplicationUserRecordT.Any(m => m.Email == model.Email))
                return WebOptional.Error("Email Can Not Repeat", RegisterError.EmailRepeatForbiden);

            return await func();
        }
    }

    class EmailPhoneAtLeastOne : RegisterValidator
    {
        public async Task<string> Validate(RegisterModel model, Func<Task<string>> func)
        {
            if (string.IsNullOrEmpty(model.Email) && string.IsNullOrEmpty(model.PhoneNumber))
                return WebOptional.Error("Email , PhoneNumber At least one", RegisterError.EmailPhoneAtLeastOne);

            return await func();
        }
    }

    class OTPConfirm : RegisterValidator
    {
        public async Task<string> Validate(RegisterModel model, Func<Task<string>> func)
        {
            if (string.IsNullOrEmpty(model.Email))
                return WebOptional.Error("Email Can Not Empty", RegisterError.EmailEmptyForbiden);

            if (ApplicationUserRecordT.Any(m => m.Email == model.Email))
                return WebOptional.Error("Email Can Not Repeat", RegisterError.EmailRepeatForbiden);

            VOptional<bool> valid = OTPHistoryService.Confirm(model.Email, model.OTP);
            if (!valid)
                return WebOptional.Error(valid.ErrorMessage, RegisterError.OTPForbiden);

            return await func();
        }
    }

}