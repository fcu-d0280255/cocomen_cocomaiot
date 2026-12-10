using Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels.api;
using Binodata.ClawDevice.Management.Web.Attribute;
using Binodata.ClawDevice.Management.Web.Models.Device;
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
    public class AddDeviceApiController : ApiController
    {
        [Route("api/adddevice/")]
        [CommAuthorize(Roles = "主機管理者")]
        [HttpPost]
        public IHttpActionResult Post([FromBody] AddDeviceViewModel vModel)
        {
            ApiResult<string> apiResult = new ApiResult<string>();
            DeviceServant servant = new DeviceServant();
            var result = servant.Add(vModel);
            apiResult = result ? ApiResultHandler.OK(result.Value) : ApiResultHandler.Error<string>(result.ErrorMessage, result.ErrorCode);
            apiResult.TaskId = vModel.TaskId;

            return Ok(apiResult);
        }
    }
}
