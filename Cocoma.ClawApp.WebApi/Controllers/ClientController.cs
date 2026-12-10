using Binodata.ClawDevice.Management.Business.CoreBusiness.HelperBusiness;
using Binodata.Common.Services;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DataResult;
using Binodata.MetaTech.Common.Services;
using Binodata.Web.Common.Models;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Extensions;
using System.Linq;
using System.Web.Http;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class ClientController : ApiController
    {
        /// <summary>
        /// 特約商登入
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("Account")]
        [HttpPost]
        public IHttpActionResult Account([FromBody]ClientLoginViewModel value)
        {
            var result = AuthenticationService.Login(value.Account, value.Password);
            var errorMesssage = GeneralConstType.GetExceptionResultMessage("405");

            ClientServant servant = new ClientServant();

            ApiResult<string> apiresult = new ApiResult<string>();

            if (servant.CheckStoreLogin(value.Account).Value)
            {
                if (result)
                {
                    return Json(ApiHelper.OK(AccountService.Encryto(result.Value)));
                }

                return Json(ApiHelper.Error(result.ErrorMessage));
            }

            return Json(ApiHelper.Error(errorMesssage, 405));
        }

        [ActionName("ClientList")]
        [HttpGet]
        public IHttpActionResult ClientList()
        {
            ClientServant servant = new ClientServant();
            var result = servant.ClientList();
            return Json(result);
        }


        [ActionName("EncodeGuid")]
        [CommAuthorize(Roles = "特約商手機帳號")]
        [HttpPost]
        public IHttpActionResult EncodeGuid()
        {
            ClientServant servant = new ClientServant();

            LoginResult login = GetLoginResult();

            Optional<string> result = servant.GetEncodedStoreGuid(login.Account);
            ApiResult<string> apiresult = ConvertToApiResult(result);

            return Ok(apiresult);
        }



        private static ApiResult<T> ConvertToApiResult<T>(Optional<T> result)
        {
            ApiResult<T> apiResult = new ApiResult<T>();

            apiResult.Valid = result;
            apiResult.Value = result.Value;
            apiResult.ResultMessage = result.ErrorMessage;
            apiResult.ResultCode = result.ErrorCode;
            if (result == false && result.ErrorCode == 0)
            {
                apiResult.ResultCode = 199; //unkonw error
            }

            return apiResult;
        }
        /// <summary>
        /// 確認 特約商APP審核 送出次數 或 取消次數
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("DepositCheck")]
        [CommAuthorize(Roles = "特約商手機帳號")]
        [HttpPost]
        public IHttpActionResult DepositCheck([FromBody]DepositCheckVIewModel value)
        {
            ClientServant servant = new ClientServant();
            LoginResult login = GetLoginResult();

            Optional<DepositCheckRespVIewModel> result = servant.ReviewDeposit(value, login.Account);

            ApiResult<DepositCheckRespVIewModel> apiresult = ConvertToApiResult(result);

            return Ok(apiresult);
        }



        /// <summary>
        /// 特約商APP審核Log 列表
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("DepositRecord")]
        [CommAuthorize(Roles = "特約商手機帳號")]
        [HttpGet]
        public IHttpActionResult DepositRecord()
        {
            ClientServant servant = new ClientServant();

            LoginResult login = GetLoginResult();

            string timeZone = this.GetClientTimeZone();

            return Json(Api.OK(servant.GetClientDepoistLog(login.Account, timeZone)));

        }

        /// <summary>
        /// 特約商APP虛擬兌換券發送紀錄
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("VirtualExchangeRecordList")]
        [CommAuthorize(Roles = "特約商手機帳號")]
        [HttpGet]
        public IHttpActionResult VirtualExchangeRecordList()
        {
            VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant();

            LoginResult login = GetLoginResult();

            string timeZone = this.GetClientTimeZone();

            return Json(Api.OK(servant.GetClientVirtualPrizeExchangeList(login.Account, timeZone).Value));

        }

        /// <summary>
        /// setToken
        /// </summary>
        /// <returns></returns>
        [ActionName("SetToken")]
        [CommAuthorize(Roles = "特約商手機帳號")]
        [HttpPost]
        public IHttpActionResult SetToken(ClientSetTokenViewModel value)
        {
            ClientServant servant = new ClientServant();

            LoginResult login = GetLoginResult();

            Optional<string> result = servant.SetToken(login.Account, value.Pushtoken);

            ApiResult<string> apiresult = ConvertToApiResult(result);

            return Ok(apiresult);

        }
        private LoginResult GetLoginResult()
        {
            var token = Request.Headers.Contains("token") ? Request.Headers.GetValues("token").FirstOrDefault() : string.Empty;
            LoginResult login = AccountService.Decrypto(token);
            return login;
        }
    }

    public class ClientSetTokenViewModel
    {
        public string Pushtoken { get; set; }
    }
}
