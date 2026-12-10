using Binodata.IoT.Library.DataResult;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness.ViewModels;
using Cocoma.ClawApp.Business.DBBusiness;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.Http.Results;

namespace Cocoma.ClawApp.WebApi.Attribute
{
    public class APPVersionAttribute : ActionFilterAttribute,IAuthenticationFilter
    {
        public async Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
        {
            string appver = context.Request.Headers.Contains("appver") ? context.Request.Headers.GetValues("appver").FirstOrDefault() : string.Empty;
            string os = context.Request.Headers.Contains("os") ? context.Request.Headers.GetValues("os").FirstOrDefault() : string.Empty;
            ApiResult<bool> apiResultz = ApiResultHandler.ConvertApiResult(Optional<bool>.Error("請更新最新版本", 4444));
            if (String.IsNullOrEmpty(appver) || String.IsNullOrEmpty(os)) {

                context.ErrorResult = new JsonResult<ApiResult<bool>>(apiResultz, new JsonSerializerSettings(), System.Text.Encoding.UTF8, context.Request);

                return;
            }
               
            if(!APPVersionRecord.Any(x => x.OS == os))
            {
                ApiResult<bool> apiResultx = ApiResultHandler.ConvertApiResult(Optional<bool>.Error("OS錯誤", 5555));
                context.ErrorResult = new JsonResult<ApiResult<bool>>(apiResultx, new JsonSerializerSettings(), System.Text.Encoding.UTF8, context.Request);

                return;
            }
            var ver = APPVersionRecord.First(x => x.OS == os);

            ApiResult<bool> apiResult = ApiResultHandler.ConvertApiResult(Optional<bool>.Error("請更新最新版本", 9999));
            if (int.Parse(appver) < ver.VerCode)
               context.ErrorResult = new JsonResult<ApiResult<bool>>(apiResult, new JsonSerializerSettings(), System.Text.Encoding.UTF8, context.Request);
            
        }

        public async Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken)
        {
            
        }
        
    }
}