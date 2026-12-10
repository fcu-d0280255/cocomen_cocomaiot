using System;
using System.Web.Http;
using System.Collections.Generic;
using Cocoma.ClawApp.WebApi.Models;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Extensions;
using Cocoma.ClawApp.Business.Common.Web;
using Cocoma.ClawApp.Business.ViewModels.Web;
using Cocoma.ClawApp.Business.CoreBusiness.PropStore;
using Cocoma.ClawApp.Business.CoreBusiness.PropStore.ViewModels;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    /// <summary>
    /// 商城道具管理(雞腿列表)
    /// </summary>
    public class PropStoreController : ApiController
    {
        /// <summary>
        /// 取得商城道具清單
        /// </summary>
        [Token]
        [ApiException]
        [HttpGet]
        public MascotResult<List<PropStoreListVm>> List()
        {
            PropStoreServant servant = new PropStoreServant();
            return servant.GetList();
        }

        /// <summary>
        /// 取得會員購買商城道具清單的記錄列表
        /// </summary>
        /// <param name="query">分頁參數</param>
        /// <returns></returns>
        [Token]
        [ApiException]
        [HttpGet]
        [Route("Api/PropStore/LogList")]
        public MascotResult<PageResult<PropStoreLogListVm>> LogList([FromUri] QueryVm query)
        {
            PropStoreServant servant = new PropStoreServant();
            var account = AccountManager.GetPhone();
            var user = servant.GetMemberByAccount(account);
            if (user == null)
            {
                return new MascotResult<PageResult<PropStoreLogListVm>>
                {
                    ResultCode = -1,
                    ResultMessage = "查無目前使用者",
                    Valid = false
                };
            }

            return servant.GetLogList(user.MemberId, query);
        }

        /// <summary>
        /// 取得會員商城道具清單
        /// </summary>
        /// <returns></returns>        
        [Token]
        [ApiException]
        [HttpGet]
        [Route("Api/PropStore/Member")]
        public MascotResult<List<PropStoreMemberVm>> Member()
        {
            PropStoreServant servant = new PropStoreServant();
            var account = AccountManager.GetPhone();
            var user = servant.GetMemberByAccount(account);
            if (user == null)
            {
                return new MascotResult<List<PropStoreMemberVm>>
                {
                    ResultCode = -1,
                    ResultMessage = "查無目前使用者",
                    Valid = false
                };
            }
            return servant.GetMemberPropStoreList(user.MemberId);
        }

        /// <summary>
        /// 建立商城道具訂單
        /// </summary>
        /// <param name="item">商城道具訂單資訊</param>
        /// <returns>成立商城道具訂單後，回傳商城道具訂單紀錄編號LogId</returns>
        [Token]
        [ApiException]
        [HttpPost]
        public MascotResult<PropStoreResultVm> Create([FromBody]PropStoreCreateVm item)
        {
            PropStoreServant servant = new PropStoreServant();
            var account = AccountManager.GetPhone();
            var user = servant.GetMemberByAccount(account);
            if (user == null)
            {
                return new MascotResult<PropStoreResultVm>
                {
                    ResultCode = -1,
                    ResultMessage = "查無目前使用者",
                    Valid = false
                };
            }
            return servant.GetCreateSave(item, user.MemberId);
        }
    }
}
