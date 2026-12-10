using Binodata.ClawDevice.Management.Business.CoreBusiness.HelperBusiness;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DataResult;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Service;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Models;
using System.Web.Http;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class MemberController : ApiController
    {
        /// <summary>
        /// 消費者APP 特約商的QRCode提交
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("StoreQRCode")]
        [Token]
        [HttpPost]
        [APPVersion]
        public IHttpActionResult StoreQRCode([FromBody]StoreQRCodeViewModel value)
        {
            using (MemberServant servant = new MemberServant())
            {
                Optional<object> result = servant.DetermineQRCode(value);

                ApiResult<object> apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }


        /// <summary>
        /// 消費者APP 消費金額 次數 提交
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("DepositSub")]
        [Token]
        [HttpPost]
        public IHttpActionResult DepositSub([FromBody] DepositSubViewModel value)
        {
            using (MemberServant servant = new MemberServant())
            {
                var user = new UserInfoModel(Request);

                var result = servant.HasClientGUID(user.Phone, value);

                ApiResult<DepositSubRespViewModel> apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        /// <summary>
        /// 消費者APP 獲得充值點數
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("PreDepositSub")]
        [Token]
        [HttpPost]
        public IHttpActionResult PreDepositSub([FromBody] PreDepositSubViewModel value)
        {
            using (MemberServant servant = new MemberServant())
            {
                var user = new UserInfoModel(Request);

                var result = servant.DetermineDepositQRCode(user.Phone, value);

                ApiResult<PreDepositSubRespViewModel> apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        /// <summary>
        /// 消費者APP 消費金額 次數 提交 取消
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("DepositDel")]
        [Token]
        [HttpPost]
        public IHttpActionResult DepositDel([FromBody] DepositDelViewModel value)
        {
            using (MemberServant servant = new MemberServant())
            {
                var result = servant.HasDepositRecord(value);

                ApiResult<DepositDelRespViewModel> apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        /// <summary>
        /// 消費者APP 市區鄉鎮列表
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("Country")]
        [Token]
        [HttpGet]
        public IHttpActionResult Country()
        {
            var addressDic = AddressServant.Index();
            return Json(Api.OK(addressDic));
        }

        /// <summary>
        /// 消費者APP 分類列表
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("Category")]
        [Token]
        [HttpGet]
        public IHttpActionResult Category()
        {
            ClientServant servant = new ClientServant();
            var result = servant.GetCategoryList();
            return Json(Api.OK(result.Value));
        }

        /// <summary>
        /// 消費者APP 特約商列表
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("CooperationSiteList")]
        [Token]
        [HttpPost]
        public IHttpActionResult CooperationSiteList([FromBody] GetCooperationSiteViewModel value)
        {
            ClientServant servant = new ClientServant();
            var result = servant.GetCooperationSiteList(value);
            return Json(Api.OK(result.Value));
        }

        /// <summary>
        /// 消費者APP 特約商細節
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("CooperationSite")]
        [Token]
        [HttpGet]
        public IHttpActionResult CooperationSite(string id)
        {
            ClientServant servant = new ClientServant();
            long clientId;
            if (long.TryParse(id, out clientId))
            {
                var result = servant.GetClientByClientId(clientId);
                return Json(Api.OK(result.Value));
            }
            else
            {
                return Json(Api.Error("id is not a number"));
            }
        }

        /// <summary>
        /// 新增會員-收件
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("AddAddress")]
        [Token]
        [HttpPost]
        public IHttpActionResult AddAddress(MemberCreateAddressViewModel value)
        {
            MemberServant servant = new MemberServant();

            var user = new UserInfoModel(Request);

            Optional<string> result = servant.AddAddress(user.Phone, value);

            ApiResult<string> apiresult = ApiResultHandler.ConvertApiResult(result);

            return Ok(apiresult);
        }


        /// <summary>
        /// 新增會員-收件
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("DelAddress")]
        [Token]
        [HttpPost]
        public IHttpActionResult DelAddress(MemberDeleteAddressViewModel value)
        {
            MemberServant servant = new MemberServant();

            var user = new UserInfoModel(Request);

            Optional<string> result = servant.DelAddress(user.Phone, value.id);

            ApiResult<string> apiresult = ApiResultHandler.ConvertApiResult(result);

            return Ok(apiresult);
        }

        /// <summary>
        /// 列表收件地址
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("ListAddress")]
        [Token]
        [HttpGet]
        public IHttpActionResult ListAddress()
        {
            MemberServant servant = new MemberServant();

            var user = new UserInfoModel(Request);

            return Json(Api.OK(servant.GetListAddress(user.Phone)));
        }

        /// <summary>
        /// 列表收件地址
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("UpdateAddress")]
        [Token]
        [HttpPost]
        public IHttpActionResult UpdateAddress(MemberUpdateAddressViewModel vm)
        {
            MemberServant servant = new MemberServant();

            var user = new UserInfoModel(Request);

            return Json(Api.OK(servant.UpdateAddress(user.Phone, vm)));
        }


        /// <summary>
        /// setToken
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("SetToken")]
        [Token]
        [HttpPost]
        public IHttpActionResult SetToken(MemberSetTokenViewModel value)
        {
            MemberServant servant = new MemberServant();

            var user = new UserInfoModel(Request);

            Optional<string> result = servant.SetToken(user.Phone, value.Pushtoken);

            ApiResult<string> apiresult = ApiResultHandler.ConvertApiResult(result);

            return Ok(apiresult);
        }


        /// <summary>
        /// 晶幣口袋
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("Coin")]
        [Token]
        [HttpGet]
        public IHttpActionResult Coin()
        {
            MemberServant servant = new MemberServant();

            var user = new UserInfoModel(Request);

            Optional<MemberCoinPocketViewModel> result = servant.GetMemberPocketCoin(user.Phone);

            ApiResult<MemberCoinPocketViewModel> apiresult = ApiResultHandler.ConvertApiResult(result);

            return Ok(apiresult);
        }


        /// <summary>
        /// 晶幣兌獎
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("CoinExchange")]
        [Token]
        [HttpGet]
        public IHttpActionResult CoinExchange()
        {
            MemberServant servant = new MemberServant();

            var user = new UserInfoModel(Request);

            Optional<MemberCoinExchangeViewModel> result = servant.CoinExchange(user.Phone);

            ApiResult<MemberCoinExchangeViewModel> apiresult = ApiResultHandler.ConvertApiResult(result);

            return Ok(apiresult);
        }

        /// <summary>
        /// 消費者APP 直接獲得一次遊戲次數
        /// </summary>
        /// <returns></returns>
        [ActionName("GetPurchasePoint")]
        [Token]
        [HttpGet]
        public IHttpActionResult GetPurchasePoint()
        {
            using (MemberServant servant = new MemberServant())
            {
                var user = new UserInfoModel(Request);

                var result = servant.GetPurchasePoint(user.Phone);

                ApiResult<string> apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        [ActionName("CheckMemberExist")]
        [Token]
        [HttpGet]
        public IHttpActionResult CheckMemberExist(string Account)
        {
            using (MemberServant servant = new MemberServant())
            {
                var user = new UserInfoModel(Request);

                var result = servant.CheckMemberExist(Account);
                if(Account == user.Phone)
                {
                    result = Optional<string>.Error("不能轉移給自己!",102);
                }

                ApiResult<string> apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        [ActionName("CheckMemberCoinEnough")]
        [Token]
        [HttpGet]
        public IHttpActionResult CheckMemberCoinEnough(int Amount)
        {
            using (MemberServant servant = new MemberServant())
            {
                var user = new UserInfoModel(Request);

                var result = servant.CheckMemberCoinEnough(user.Phone, Amount);

                ApiResult<string> apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }


        [ActionName("MemberTransCoin")]
        [Token]
        [HttpGet]
        public IHttpActionResult MemberTransCoin(string Account,int Amount)
        {
            using (MemberServant servant = new MemberServant())
            {
                var user = new UserInfoModel(Request);

                var result = servant.MemberTransCoin(Amount,user.Phone,Account);

                var apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        //[ActionName("DeBugInfoInsertToTestLog")]
        //[HttpPost]
        //public IHttpActionResult DeBugInfoInsertToTestLog(TestLogViewModel vm)
        //{
        //    using (MemberServant servant = new MemberServant())
        //    {
        //        var result = servant.DeBugInfoInsertToTestLog(vm);
        //        ApiResult<string> apiResult = ApiResultHandler.ConvertApiResult(result);
        //        return Ok(apiResult);
        //    }
        //}

        public class MemberSetTokenViewModel
        {
            public string Pushtoken { get; set; }
        }

        

    }
}