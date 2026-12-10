using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Model;
using Binodata.IoT.Library.DataResult;
using Binodata.IoT.Library.Utility;
using System.Collections.Generic;
using System.Web.Http;

namespace Binodata.ClawDevice.Management.Web.Controllers.Api
{
    public class CocoMachineSearchController : ApiController
    {
        [ActionName("CocoMachineSearch")]
        [HttpPost]
        public IHttpActionResult CocoMachineSearch([FromBody] CocoMachineSiteSearchAPIViewModel value)
        {
            using (var servant = new LocationServant())
            {
                var result = servant.CocoMachineSearch(value);
                ApiResult<IEnumerable<CocoMachineSiteSearchListViewModel>> apiresult = ConvertToApiResult(result);
                return Ok(apiresult);
            }
        }

        private static ApiResult<T> ConvertToApiResult<T>(Optional<T> result)
        {
            ApiResult<T> apiResult = new ApiResult<T>();

            apiResult.Valid = result;
            apiResult.Value = result.Value;
            apiResult.ResultMessage = result.ErrorMessage;
            apiResult.ResultCode = result.ErrorCode;
            if (result == false && result.ErrorCode == 0)
            {
                apiResult.ResultCode = 199; //unkonw error
            }

            return apiResult;
        }

    }
}
