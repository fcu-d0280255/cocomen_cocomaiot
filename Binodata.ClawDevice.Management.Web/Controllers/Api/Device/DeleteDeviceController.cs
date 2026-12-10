using Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels.api;
using Binodata.ClawDevice.Management.Web.Attribute;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DataResult;
using Binodata.IoT.Library.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Binodata.ClawDevice.Management.Web.Controllers.Api.Device
{
    public class DeleteDeviceController : ApiController
    {
        [Route("api/device/delete/")]
        [CommAuthorize(Roles = "主機管理者")]
        [HttpPost]
        public IHttpActionResult DeviceList([FromBody] DeleteDeviceViewModel deleteVm)
        {
            ApiResult<string> apiResult = new ApiResult<string>();
            DeviceServant servant = new DeviceServant();
            Optional<string> result = servant.Delete(deleteVm);

            apiResult = result ? ApiResultHandler.OK(result.Value) : ApiResultHandler.Error<string>(result.ErrorMessage, result.ErrorCode);
            apiResult.TaskId = deleteVm.TaskId;

            return Ok(apiResult);
        }
    }
}
