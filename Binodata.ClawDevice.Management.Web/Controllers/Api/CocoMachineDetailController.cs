using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Model;
using Binodata.IoT.Library.DataResult;
using Binodata.IoT.Library.Utility;
using System.Web.Http;

namespace Binodata.ClawDevice.Management.Web.Controllers.Api
{
    public class CocoMachineDetailController : ApiController
    {
        [ActionName("CocoMachineDetail")]
        [HttpPost]
        public IHttpActionResult CocoMachineDetail([FromBody]CocoMachineSiteAPIViewModel value)
        {
            using (var servant = new LocationServant())
            {
                var result = servant.CocoMachineDetail(value);
                ApiResult<CocoMachineSiteDetailViewModel> apiresult = ConvertToApiResult(result);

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
