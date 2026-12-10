using Binodata.IoT.Library.DataResult;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.HelperBusiness
{
    public static class ApiHelper
    {
        public static ApiResult<T> OK<T>(T value)
        {
            return new ApiResult<T>
            {
                Valid = true,
                Value = value
            };
        }

        public static ApiResult<T> Error<T>(string errorMessage, int errorCode=199)
        {
            return new ApiResult<T>
            {
                Valid = false,
                ResultMessage = errorMessage,
                ResultCode = errorCode
            };
        }

        public static ApiResult<bool> Error(string errorMessage, int errorCode=199)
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
