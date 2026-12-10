using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DataResult;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.Services
{
    public static class LoggerExtension
    {
        
        public static Optional<T> TryCatch<T>(this Logger logger, Func<Optional<T>> func)
        {
            try
            {
                return func();
            }
            catch (Exception ex)
            {
                logger.Error(ex, ex.Message);

                return Optional<T>.Error(ex.Message);
            }
        }
        
        public static ApiResult<T> TryCatch<T>(this Logger logger, Func<ApiResult<T>> func) {

            ApiResult<T> apiResult = new ApiResult<T>();
            try
            {
                return func();
            }
            catch (Exception ex)
            {
                logger.Error(ex, ex.Message);
                apiResult.Valid = false;
                apiResult.ResultCode = 199;
                apiResult.ResultMessage = ex.Message;
                return apiResult;
            }
        }

        public static Optional<ModelStateDictionary> CheckViewModel(this Logger logger, Action<ModelStateDictionary> action)
        {
            return logger.TryCatch<ModelStateDictionary>(() =>
            {
                var modelState = new ModelStateDictionary();

                action(modelState);

                if (modelState.Any())
                    return Optional<ModelStateDictionary>.Ok(modelState);
                else
                    return Optional<ModelStateDictionary>.Error("資料正確");
            });
        }
    }
}
