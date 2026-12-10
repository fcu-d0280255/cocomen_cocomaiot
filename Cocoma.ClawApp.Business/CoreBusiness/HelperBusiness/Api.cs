using Binodata.IoT.Library.DataResult;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;

namespace Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness
{
    public static class Api
    {
        public static ApiResult<T> OK<T>(T value)
        {
            return new ApiResult<T>
            {
                Valid = true,
                Value = value
            };
        }

        public static ApiResult<T> Error<T>(string errorMessage, int errorCode = ErrorCode.Unknow)
        {
            return new ApiResult<T>
            {
                Valid = false,
                ResultMessage = errorMessage,
                ResultCode = errorCode
            };
        }

        public static ApiResult<bool> Error(string errorMessage, int errorCode = ErrorCode.Unknow)
        {
            return new ApiResult<bool>
            {
                Valid = false,
                ResultMessage = errorMessage,
                ResultCode = errorCode
            };
        }
    }
}
