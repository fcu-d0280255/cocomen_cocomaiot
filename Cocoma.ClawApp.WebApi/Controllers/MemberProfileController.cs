using System.Web.Http;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Models;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness.ViewModel;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Binodata.Web.Common.Interface;
using Cocoma.ClawApp.WebApi.Services;
using System.Web;
using System.IO;
using Binodata.IoT.Library.DataResult;
using System;
using Cocoma.ClawApp.Business.CoreBusiness.PhotoBusiness;
using Binodata.IoT.Library.Utility;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class MemberProfileController : ApiController
    {
        private HttpServerUtilityBase server;

        public HttpServerUtilityBase Server
        {
            get
            {
                var context = Request.Properties["MS_HttpContext"] as HttpContextWrapper;
                return context.Server;
            }
            private set
            {
                server = value;
            }
        }

        [ActionName("GetProfile")]
        [Token]
        [ApiException]
        [HttpGet]
        public IHttpActionResult GetProfile(string OS)
        {
            var user = new UserInfoModel(Request);
            using (ProfileServant servant = new ProfileServant())
            {
                var vm = servant.Get(user.Phone,OS);
                return Json(Api.OK(vm));
            }
        }

        [ActionName("SetProfile")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult SetProfile([FromBody]SetProfileViewModel vm)
        {
            var user = new UserInfoModel(Request);
            Optional<string> result = ProfileServant.Set(user.Phone, vm);
            ApiResult<string> apiresult = ApiResultHandler.ConvertApiResult(result);
            return Ok(apiresult);
        }

        [ActionName("SetThumb")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult SetThumb([FromBody]SetThumbViewModel vm)
        {
            if (vm == null)
            {
                return Json(new { OK = false });
            }
            else
            {
                var user = new UserInfoModel(Request);
                string PhotoGuid = Guid.NewGuid().ToString();

                IStorageService stroage = StorageService.Create(Server,"Member");
                stroage.Save(vm.Photo, PhotoGuid);

                var result = ProfileServant.SetMemberThumb(user.Phone, PhotoGuid);

                ApiResult<ThumbViewModel> apiResult = SetApiResult(result);

                return Json(apiResult);

            }
        }

        [ActionName("GetThumb")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult GetThumb()
        {
            var user = new UserInfoModel(Request);
            string picPath = ProfileServant.GetMemberThumb(user.Phone);
            ApiResult<ThumbViewModel> apiResult = SetApiResult(picPath);

            return Json(apiResult);
        }


        private ApiResult<ThumbViewModel> SetApiResult(string fileName)
        {
            return new ApiResult<ThumbViewModel>
            {
                ResultCode = 0,
                Valid = true,

                Value = new ThumbViewModel { ThumbUrl = fileName }
            };
        }

        /// <summary>
        /// 回傳當下會員等級
        /// </summary>
        /// <returns></returns>
        [ActionName("Level")]
        [Token]
        [HttpGet]
        [ApiException]
        public IHttpActionResult Level()
        {
            using (ProfileServant servant = new ProfileServant())
            {
                var user = new UserInfoModel(Request);

                var result = servant.GetMemberLevel(user.Phone);

                ApiResult<MemberLevelViewModel> apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        /// <summary>
        /// 回傳VIP狀態
        /// </summary>
        /// <returns></returns>
        [ActionName("GetVip")]
        [Token]
        [HttpGet]
        [ApiException]
        public IHttpActionResult GetVip()
        {
            using (ProfileServant servant = new ProfileServant())
            {
                var user = new UserInfoModel(Request);

                var guid = servant.NoteVip(user.Phone);
                var result = servant.GetVIP(guid.Value, user.Phone);

                var apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        /// <summary>
        /// 回傳VIP剩餘天數
        /// </summary>
        /// <returns></returns>
        [ActionName("GetVipRemain")]
        [Token]
        [HttpGet]
        [ApiException]
        public IHttpActionResult GetVipRemain()
        {
            using (ProfileServant servant = new ProfileServant())
            {
                var user = new UserInfoModel(Request);
                
                var result = servant.GetVipRemain(user.Phone);

                var apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        /// <summary>
        /// 內購每日領取
        /// </summary>
        /// <returns></returns>
        [ActionName("GetFreeDeposit")]
        [Token]
        [HttpGet]
        [ApiException]
        public IHttpActionResult GetFreeDeposit()
        {
            using (ProfileServant servant = new ProfileServant())
            {
                var user = new UserInfoModel(Request);

                var result = servant.GetFreeDeposit(user.Phone);

                var apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }
    }
}
