using Binodata.IoT.Library.DataResult;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.LeaderboardBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.LeaderboardBusiness.ViewModels;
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
    public class LeaderboardController : ApiController
    {
        /// <summary>
        /// 當期排行榜列表
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("List")]
        [Token]
        [HttpGet]
        [ApiException]
        public IHttpActionResult List()
        {
            using (LeaderboardServant servant = new LeaderboardServant())
            {
                string timeZone = this.GetClientTimeZone();

                Optional<List<LeaderboardListViewModel>> result = servant.List(timeZone);

                ApiResult<List<LeaderboardListViewModel>> apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        /// <summary>
        /// 搜尋該期排行榜
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("Search")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult Search([FromBody]LeaderboardApiViewModel vm)
        {
            using (LeaderboardServant servant = new LeaderboardServant())
            {
                string timeZone = this.GetClientTimeZone();

                Optional<List<LeaderboardListViewModel>> result = servant.Search(vm, timeZone);

                ApiResult<List<LeaderboardListViewModel>> apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        /// <summary>
        /// 搜尋該期排行榜
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("DetailMemberInfo")]
        [Token]
        [ApiException]
        [HttpGet]
        public IHttpActionResult DetailMemberInfo()
        {
            using (LeaderboardServant servant = new LeaderboardServant())
            {
                var user = new UserInfoModel(Request);

                string timeZone = this.GetClientTimeZone();

                Optional<LeaderboardMemberInfoViewModel> result = servant.DetailMemberInfo(user.Phone, timeZone);

                ApiResult<LeaderboardMemberInfoViewModel> apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }
    }
}
