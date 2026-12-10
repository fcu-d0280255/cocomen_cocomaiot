using Binodata.IoT.Library.DataResult;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.TaskBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.TaskBusiness.ViewModels;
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
    public class TaskController : ApiController
    {
        /// <summary>
        /// 未完成的任務列表
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("List")]
        [Token]
        [HttpGet]
        [ApiException]
        public IHttpActionResult List()
        {
            var user = new UserInfoModel(Request);

            using (TaskServant servant = new TaskServant(user.Phone))
            {
                var result = servant.TaskList();

                ApiResult<List<TaskListApiViewModel>> apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        /// <summary>
        /// 領取任務獎勵
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("Exchange")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult Exchange([FromBody]TaskExchangeViewModel vm)
        {
            var user = new UserInfoModel(Request);

            using (TaskServant servant = new TaskServant(user.Phone))
            {
                Optional<BasicPrizeViewModel> result = servant.ExchangeTask(vm);

                ApiResult<BasicPrizeViewModel> apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }
    }
}
