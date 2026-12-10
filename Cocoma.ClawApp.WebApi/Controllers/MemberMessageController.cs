using Binodata.IoT.Library.DataResult;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.MemberMessageBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.MemberMessageBusiness.ViewModels;
using Cocoma.ClawApp.Business.ViewModels.Web;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Extensions;
using Cocoma.ClawApp.WebApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class MemberMessageController : ApiController
    {
        [ActionName("List")]
        [Token]
        [HttpGet]
        public IHttpActionResult List( )
        {
            MemberMessageServant servant = new MemberMessageServant();

            var user = new UserInfoModel(Request);

            string timeZone = this.GetClientTimeZone();

            var result = servant.List(user.Phone, timeZone);
            
            return Json(Api.OK(result.Value));
        }
        
        [ActionName("UpdateRead")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult UpdateRead([FromBody]MemberMessageUpdateViewModel vm)
        {
            MemberMessageServant servant = new MemberMessageServant();

            var user = new UserInfoModel(Request);

            Optional<string> result = servant.UpdateRead(vm);
            ApiResult<string> apiResult = ConvertToApiResult(result);

            return Json(apiResult);
        }

        [ActionName("UpdateHidden")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult UpdateHidden([FromBody]MemberMessageUpdateViewModel vm)
        {
            MemberMessageServant servant = new MemberMessageServant();

            var user = new UserInfoModel(Request);

            Optional<string> result = servant.UpdateHidden(vm);
            ApiResult<string> apiResult = ConvertToApiResult(result);

            return Json(apiResult);
        }

        [ActionName("ChattingList")]
        [HttpGet]
        [Token]
        [ApiException]
        public IHttpActionResult ChattingList(int Amount)
        {
            var user = new UserInfoModel(Request);

            using(MemberMessageServant servant = new MemberMessageServant(user.Phone))
            {
                var result = servant.ChattingList(Amount);
                var apiResult = ConvertToApiResult(result);

                return Json(apiResult);
            }
        }
        private static ApiResult<T> ConvertToApiResult<T>(Optional<T> result)
        {
            ApiResult<T> apiResult = new ApiResult<T>();

            apiResult.Valid = result;
            apiResult.Value = result.Value;
            apiResult.ResultMessage = result.ErrorMessage;
            apiResult.ResultCode = result.ErrorCode;

            return apiResult;
        }
    }
}
