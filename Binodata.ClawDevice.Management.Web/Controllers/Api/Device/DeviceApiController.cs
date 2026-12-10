using Binodata.ClawDevice.Management.Business.CoreBusiness.ConstBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels.api;
using Binodata.ClawDevice.Management.Web.Attribute;
using Binodata.ClawDevice.Management.Web.Models.Device;
using Binodata.IoT.Cocoma.Entities.EF;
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
    public class DeviceApiController : ApiController
    {
        [Route("api/device/list/")]
        [CommAuthorize(Roles = "主機管理者")]
        [HttpPost]
        public IHttpActionResult DeviceList([FromBody] ListDeviceCondition condition)
        {
            ApiResult<List<DeviceViewModel>> apiResult = new ApiResult<List<DeviceViewModel>>();
            DeviceServant servant = new DeviceServant();
            Optional<List<DeviceViewModel>> result = servant.GetDevices(condition);

            apiResult = result ? ApiResultHandler.OK(result.Value) : ApiResultHandler.Error<List<DeviceViewModel>>(result.ErrorMessage, 199);
            apiResult.TaskId = condition.TaskId;

            return Ok(apiResult);
        }

        [Route("api/device/active/")]
        [CommAuthorize(Roles = "主機管理者")]
        [HttpPost]
        public IHttpActionResult ActiveDevice([FromBody] ActivateDeviceViewModel vModel)
        {
            ApiResult<string> apiResult = new ApiResult<string>();

            DeviceServant servant = new DeviceServant();
            var result = servant.ActivateDevice(vModel);

            apiResult = result ? ApiResultHandler.OK(result.Value) : ApiResultHandler.Error<string>(result.ErrorMessage, 199);
            apiResult.TaskId = vModel.TaskId;
            return Ok(apiResult);
        }


        [Route("api/device/batch/active")]
        [CommAuthorize(Roles = "主機管理者")]
        [HttpPost]
        public IHttpActionResult BatchActiveDevice([FromBody] BatchActiveDeviceViewModel vModel)
        {
            ApiResult<string> apiResult = new ApiResult<string>();

            DeviceServant servant = new DeviceServant();
            var result = servant.BatchActivateDevice(vModel);

            apiResult = result ? ApiResultHandler.OK(result.Value) : ApiResultHandler.Error<string>(result.ErrorMessage, result.ErrorCode);
            apiResult.TaskId = vModel.TaskId;
            return Ok(apiResult);
        }

        [Route("api/list/devicetype")]
        [CommAuthorize(Roles = "主機管理者")]
        [HttpGet]
        public IHttpActionResult ListDeviceType()
        {
            var deviceType = ConstServant.GetDeviceType();
            ApiResult<List<DeviceType>> apiResult = new ApiResult<List<DeviceType>>();
            apiResult.Value = deviceType;
            apiResult.Valid = true;

            return Ok(apiResult);

        }

        [Route("api/list/statustype")]
        [CommAuthorize(Roles = "主機管理者")]
        [HttpGet]
        public IHttpActionResult ListDeviceUseStatus() {

            var statusType = ConstServant.GetUseStatusType();
            ApiResult<List<UseStatusType>> apiResult = new ApiResult<List<UseStatusType>>();
            apiResult.Value = statusType;
            apiResult.Valid = true;

            return Ok(apiResult);

        }

        [Route("api/devicelocation/list")]
        [HttpGet]
        public IHttpActionResult ListDeviceLocation()
        {
            ApiResult<List<DeviceLocationsViewModel>> apiResult = new ApiResult<List<DeviceLocationsViewModel>>();
            DeviceServant servant = new DeviceServant();
            Optional<List<DeviceLocationsViewModel>> result = servant.GetDeviceLocation();

            apiResult = result ? ApiResultHandler.OK(result.Value) : ApiResultHandler.Error<List<DeviceLocationsViewModel>>(result.ErrorMessage, 199);
           
            return Ok(apiResult);
        }

    }
}
