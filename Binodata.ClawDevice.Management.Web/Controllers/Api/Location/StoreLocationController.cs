using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Models;
using Binodata.IoT.Library.DataResult;
using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Model;
using Binodata.IoT.Library.Utility;
using Binodata.ClawDevice.Management.Web.Attribute;
using Binodata.Common.Services;
using Binodata.Web.Common.Models;
using System;

namespace Binodata.ClawDevice.Management.Web.Controllers.Api.Location
{
    public class StoreLocationController : ApiController
    {
        [Route("api/storelocation/getunlockstore")]
        [CommAuthorize(Roles = "主機管理者")]
        public IHttpActionResult Get()
        {
            using (var servant = new LocationServant())
            {
                string token = Request.Headers.GetValues("token").FirstOrDefault();
                LoginResult login = AccountService.Decrypto(token);

                ApiResult<List<IndexViewModel>> apiResult = new ApiResult<List<IndexViewModel>>();
                var result = servant.IndexByUnLock(login.Account);
                if (result)
                {
                    apiResult = ApiResultHandler.OK(result.Value);
                }
                else
                {
                    apiResult = ApiResultHandler.Error<List<IndexViewModel>>(result.ErrorMessage, result.ErrorCode);
                }
                return Json(apiResult);
            }
        }

        [Route("api/storelocation/getall")]
        public IHttpActionResult GetAllLocation()
        {
            using (var servant = new LocationServant())
            {
                ApiResult<List<DetailViewModel>> apiResult = new ApiResult<List<DetailViewModel>>();

                var result = servant.FindAllLocation();
                if (result)
                {
                    apiResult = ApiResultHandler.OK(result.Value);
                }
                else
                {
                    apiResult = ApiResultHandler.Error<List<DetailViewModel>>(result.ErrorMessage, result.ErrorCode);
                }
                return Json(apiResult);
            }
        }


        [CommAuthorize(Roles = "主機管理者")]
        public IHttpActionResult Post([FromBody]UnLockLocationViewModel vm)
        {
            using (var servant = new LocationServant())
            {
                ApiResult<string> apiResult = new ApiResult<string>();

                var result = servant.LockLocation(vm);
                if (result)
                {
                    apiResult = ApiResultHandler.OK(result.Value);
                }
                else
                {
                    apiResult = ApiResultHandler.Error<string>(result.ErrorMessage, result.ErrorCode);
                }
                apiResult.TaskId = vm.TaskId;
                return Json(apiResult);
            }
        }

    }
}
