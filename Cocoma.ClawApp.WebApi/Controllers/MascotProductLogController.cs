using System;
using System.Web.Http;
using System.Collections.Generic;
using Cocoma.ClawApp.WebApi.Models;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Extensions;
using Cocoma.ClawApp.Business.Common.Web;
using Cocoma.ClawApp.Business.ViewModels.Web;
using Cocoma.ClawApp.Business.CoreBusiness.MascotProductLog;
using Cocoma.ClawApp.Business.CoreBusiness.MascotProductLog.ViewModels;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    /// <summary>
    /// 內購項目紀錄管理
    /// </summary>
    public class MascotProductLogController : ApiController
    {
        /// <summary>
        /// 內購記錄-列表
        /// </summary>
        /// <param name="query">分頁參數</param>
        /// <returns></returns>
        [Token]
        [ApiException]
        [HttpGet]
        public MascotResult<PageResult<MascotProductLogVm>> Member([FromUri] QueryVm query)
        {
            MascotProductLogServant servant = new MascotProductLogServant();
            var account = AccountManager.GetPhone();
            var user = servant.GetMemberByAccount(account);
            if (user == null)
            {
                return new MascotResult<PageResult<MascotProductLogVm>>
                {
                    ResultCode = -1,
                    ResultMessage = "查無目前使用者",
                    Valid = false
                };
            }

            return servant.GetLogList(query, user.MemberId);
        }

        /// <summary>
        /// 內購項目記錄-取得未確認訂單列表
        /// </summary>
        /// <returns></returns>
        [Token]
        [ApiException]
        [HttpPost]
        public MascotResult<List<MascotProductLogPurchaseVm>> IsConsumptionPurchaseSuccess([FromBody]MascotProductLogConsumPurchaseQueryVm item)
        {
            MascotProductLogServant servant = new MascotProductLogServant();
            var account = AccountManager.GetPhone();
            var user = servant.GetMemberByAccount(account);
            if (user == null)
            {
                return new MascotResult<List<MascotProductLogPurchaseVm>>
                {
                    ResultCode = -1,
                    ResultMessage = "查無目前使用者",
                    Valid = false
                };
            }

            return servant.IsConsumptionPurchaseSuccess(item.AppCode, user.MemberId);
        }

        /// <summary>
        /// 建立訂單
        /// </summary>
        /// <param name="item">訂單資訊</param>
        /// <returns>成立訂單後，回傳訂單紀錄編號LogId</returns>
        [Token]
        [ApiException]
        [HttpPost]
        public MascotResult<string> Create([FromBody]MascotProductLogCreateVm item)
        {
            MascotProductLogServant servant = new MascotProductLogServant();
            var account = AccountManager.GetPhone();
            var user = servant.GetMemberByAccount(account);
            if (user == null)
            {
                return new MascotResult<string>
                {
                    ResultCode = -1,
                    ResultMessage = "查無目前使用者",
                    Valid = false
                };
            }
            return servant.GetCreateSave(item, user.MemberId);
        }

        /// <summary>
        /// 更新付款確認狀態
        /// </summary>
        /// <param name="item">訂單紀錄</param>
        /// <returns></returns>
        [Token]
        [ApiException]
        [HttpPost]
        public MascotResult<string> ConsumptionPurchase([FromBody]MascotProductLogEditVm item)
        {
            MascotProductLogServant servant = new MascotProductLogServant();
            var account = AccountManager.GetPhone();
            var user = servant.GetMemberByAccount(account);
            if (user == null)
            {
                return new MascotResult<string>
                {
                    ResultCode = -1,
                    ResultMessage = "查無目前使用者",
                    Valid = false
                };
            }
            return servant.ConsumptionPurchase(item.LogId);
        }

        ///// <summary>
        ///// 修改訂單的付款狀態
        ///// </summary>
        ///// <param name="item">依訂單紀錄編號LogId修改付款狀態</param>
        ///// <returns>回傳訂單紀錄編號LogId</returns>
        //[HttpPost]
        //public MascotResult<string> Edit([FromBody] MascotProductLogEditVm item)
        //{
        //    MascotProductLogServant servant = new MascotProductLogServant();
        //    var account = AccountManager.GetPhone();
        //    var user = servant.GetMemberByAccount(account);
        //    if (user == null)
        //    {
        //        return new MascotResult<string>
        //        {
        //            ResultCode = -1,
        //            ResultMessage = "查無目前使用者",
        //            Valid = false
        //        };
        //    }

        //    return servant.GetEditSave(item, user.MemberId);
        //}
    }
}
