using System;
using System.Web.Http;
using System.Collections.Generic;
using Cocoma.ClawApp.WebApi.Models;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Extensions;
using Cocoma.ClawApp.Business.Common.Web;
using Cocoma.ClawApp.Business.ViewModels.Web;
using Cocoma.ClawApp.Business.CoreBusiness.Mascot;
using Cocoma.ClawApp.Business.CoreBusiness.Mascot.ViewModels;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    /// <summary>
    /// 吉祥物管理
    /// </summary>
    public class MascotController : ApiController
    {
        /// <summary>
        /// Beacon列表
        /// </summary>
        /// <returns></returns>
        [Token]
        [ApiException]
        [HttpGet]
        public List<BeaconListVm> Beacon()
        {
            MascotServant servant = new MascotServant();
            //throw new Exception("test");
            return servant.GetBeaconList();
        }

        /// <summary>
        /// 開發測試用 Log
        /// </summary>
        [Token]
        [ApiException]
        [HttpPost]
        public TestLogVm TestLog([FromBody]TestLogUnit testLogUnit)
        {
            MascotServant servant = new MascotServant();
            return servant.TestLog(testLogUnit.title, testLogUnit.description, testLogUnit.comment);
        }

        /// <summary>
        /// 取得吉祥物資料
        /// </summary>
        [Token]
        [ApiException]
        [HttpPost]
        public MascotResult<MascotDetailVm> Detail([FromBody]BeaconUnit value)
        {
            MascotServant servant = new MascotServant();
            var phone = AccountManager.GetPhone();
            var user = servant.GetMemberByAccount(phone);
            if (user == null)
            {
                return new MascotResult<MascotDetailVm>
                {
                    ResultCode = -1,
                    ResultMessage = "查無目前使用者",
                    Valid = false
                };
            }
            var userId = user.MemberId;
            return servant.TriggerDetail(value.major, value.minor, userId);
        }

        /// <summary>
        /// 餵食吉祥物
        /// </summary>
        /// <param name="item">餵食種類</param>
        /// <returns>餵食後回傳資訊</returns>
        [Token]
        [ApiException]
        [HttpPost]
        public MascotResult<MascotFeedbackVm> Feed([FromBody]FeedItem item)
        {
            MascotServant servant = new MascotServant();
            var account = AccountManager.GetPhone();
            var user = servant.GetMemberByAccount(account);
            if (user == null)
            {
                return new MascotResult<MascotFeedbackVm>
                {
                    ResultCode = -1,
                    ResultMessage = "查無目前使用者",
                    Valid = false
                };
            }

            return servant.Feed(item, user.MemberId);
        }

        /// <summary>
        /// 吉祥物升級所需表
        /// </summary>
        /// <returns></returns>
        [Token]
        [ApiException]
        [HttpGet]
        public List<MascotGradeVm> GradeList()
        {
            MascotServant servant = new MascotServant();
            return servant.GetMascotGrade();
        }

        /// <summary>
        /// 餵食手札
        /// </summary>
        /// <param name="id">吉祥物-編號</param>
        /// <param name="query">分頁參數</param>
        /// <returns></returns>
        [Token]
        [ApiException]
        [HttpGet]
        public MascotResult<PageResult<FeedLogMonthVm>> FeedLog(Guid id, [FromUri]QueryVm query)
        {
            MascotServant servant = new MascotServant();

            var phone = AccountManager.GetPhone();
            var user = servant.GetMemberByAccount(phone);
            if (user == null)
            {
                return new MascotResult<PageResult<FeedLogMonthVm>>
                {
                    ResultCode = -1,
                    ResultMessage = "查無目前使用者",
                    Valid = false
                };
            }
            var userId = user.MemberId;

            var data = servant.GetFeedLog(id, userId, query);

            return new MascotResult<PageResult<FeedLogMonthVm>>
            {
                ResultCode = 0,
                ResultMessage = string.Empty,
                Valid = true,
                Value = data
            };
        }

        ///// <summary>
        ///// 取得指定吉祥物資訊
        ///// </summary>        
        //[ActionName("Get")]
        //[HttpGet]
        //public IHttpActionResult Get(long locationId, Guid beaconId)
        //{
        //    MascotServant servant = new MascotServant();

        //    var result = servant.Detail(locationId, beaconId);

        //    return Json(Api.OK(result.Value));
        //}
    }

    /// <summary>
    /// 取得 Beancon 給的查詢內容
    /// </summary>
    public class BeaconUnit
    {
        public string major { get; set; }
        public string minor { get; set; }
    }

    public class TestLogUnit
    {
        public string title { get; set; }
        public string description { get; set; }
        public string comment { get; set; }
    }
}