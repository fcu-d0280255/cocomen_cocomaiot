using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel;
using Cocoma.ClawApp.WebApi.Models;
using Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness;
using Binodata.IoT.Library.DataResult;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.WebApi.Extensions;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels;
using Cocoma.ClawApp.Business.Common.Web;
using Cocoma.ClawApp.Business.ViewModels.Web;
using Cocoma.ClawApp.Business.CoreBusiness.DefaultReservationTimeBusiness;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class ExchangeRecordController : ApiController
    {
        [ActionName("Create")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult Create([FromBody]ExchangeStartViewModel vm)
        {
            var user = new UserInfoModel(Request);
            ExchangeRecordServant servant = new ExchangeRecordServant(user.Phone);
            Optional<ExchangeRecordBasicViewModel> result = servant.Create(vm);
            ApiResult<ExchangeRecordBasicViewModel> apiResult = ConvertToApiResult(result);
            return Json(apiResult);
        }

        [ActionName("Update")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult Update([FromBody]ExchangeApiUpdateViewModel vm)
        {
            var user = new UserInfoModel(Request);
            ExchangeRecordServant servant = new ExchangeRecordServant(user.Phone);
            Optional<string> result = servant.Update(vm);
            ApiResult<string> apiResult = ConvertToApiResult(result);
            return Json(apiResult);
        }

        [ActionName("RecordUpdate")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult RecordUpdate([FromBody]ExchangeApiUpdateViewModel vm)
        {
            var user = new UserInfoModel(Request);
            ExchangeRecordServant servant = new ExchangeRecordServant(user.Phone);
            Optional<string> result = servant.RecordUpdate(vm);
            ApiResult<string> apiResult = ConvertToApiResult(result);
            return Json(apiResult);
        }

        [ActionName("Cancel")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult Cancel([FromBody]ExchangeRecordBasicViewModel vm)
        {
            var user = new UserInfoModel(Request);
            ExchangeRecordServant servant = new ExchangeRecordServant(user.Phone);
            int status = (int)ExchangeStatusTypeCode.Cancel;
            Optional<string> result = servant.Cancel(vm, status);
            ApiResult<string> apiResult = ConvertToApiResult(result);
            return Json(apiResult);
        }

        [ActionName("List")]
        [Token]
        [ApiException]
        [HttpGet]
        public IHttpActionResult List()
        {
            var user = new UserInfoModel(Request);
            ExchangeRecordServant servant = new ExchangeRecordServant(user.Phone);
            string timeZone = this.GetClientTimeZone();
            Optional<List<ExchangeRecordListViewModel>> result = servant.List(timeZone);
            ApiResult<List<ExchangeRecordListViewModel>> apiResult = ConvertToApiResult(result);
            return Json(apiResult);
        }

        [ActionName("VirtualList")]
        [Token]
        [ApiException]
        [HttpGet]
        public IHttpActionResult VirtualList()
        {
            var user = new UserInfoModel(Request);
            VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant(user.Phone);
            string timeZone = this.GetClientTimeZone();
            Optional<List<VirtualExchangeRecordListViewModel>> result = servant.List(timeZone);
            ApiResult<List<VirtualExchangeRecordListViewModel>> apiResult = ConvertToApiResult(result);
            return Json(apiResult);
        }

        [ActionName("ExchangeList")]
        [Token]
        [ApiException]
        [HttpGet]
        public IHttpActionResult ExchangeList([FromUri]QueryVm param)
        {
            var user = new UserInfoModel(Request);
            ExchangeRecordServant servant = new ExchangeRecordServant(user.Phone);
            string timeZone = this.GetClientTimeZone();
            var result = servant.ExchangeList(timeZone, param);
            var apiResult = ConvertToApiResult(result);
            return Json(apiResult);
        }

        [ActionName("SelfPickUpUpdate")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult SelfPickUpUpdate(SelfPickUpUpdateViewModel vm)
        {
            var user = new UserInfoModel(Request);
            ExchangeRecordServant servant = new ExchangeRecordServant(user.Phone);
            string timeZone = this.GetClientTimeZone();
            var result = servant.SelfPickUpUpdate(vm);
            var apiResult = ConvertToApiResult(result);
            return Json(apiResult);
        }
        
        [ActionName("ContactDataUpdate")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult ContactDataUpdate(ContactDataUpdateViewModel vm)
        {
            var user = new UserInfoModel(Request);
            ExchangeRecordServant servant = new ExchangeRecordServant(user.Phone);
            string timeZone = this.GetClientTimeZone();
            var result = servant.ContactDataUpdate(vm);
            var apiResult = ConvertToApiResult(result);
            return Json(apiResult);
        }

        [ActionName("UsedUpdate")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult UsedUpdate(UsedUpdateViewModel vm)
        {
            var user = new UserInfoModel(Request);
            ExchangeRecordServant servant = new ExchangeRecordServant(user.Phone);
            string timeZone = this.GetClientTimeZone();
            var result = servant.UsedUpdate(vm);
            var apiResult = ConvertToApiResult(result);
            return Json(apiResult);
        }

        [ActionName("UsedUpdateByManager")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult UsedUpdateByManager(UsedUpdateByManagerViewModel vm)
        {
            var user = new UserInfoModel(Request);
            ExchangeRecordServant servant = new ExchangeRecordServant(user.Phone);
            string timeZone = this.GetClientTimeZone();
            var result = servant.UsedUpdateByManager(vm);
            var apiResult = ConvertToApiResult(result);
            return Json(apiResult);
        }

        [ActionName("ExchangeDetail")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult ExchangeDetail(RecordDetailApiViewModel vm)
        {
            var user = new UserInfoModel(Request);
            ExchangeRecordServant servant = new ExchangeRecordServant(user.Phone);
            string timeZone = this.GetClientTimeZone();
            var result = servant.GetAwardDetail(vm);
            var apiResult = ConvertToApiResult(result);
            return Json(apiResult);
        }


        [ActionName("UseVirtualPrize")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult UseVirtualPrize([FromBody]VirtualExchangeRecordUsedViewModel vm)
        {
            var user = new UserInfoModel(Request);
            VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant(user.Phone);
            Optional<string> result = servant.UseVirtualPrize(vm);
            ApiResult<string> apiResult = ConvertToApiResult(result);
            return Json(apiResult);
        }

        /// <summary>
        /// 消費者APP 獲得充值點數
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("UseVirtualPrizeQR")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult UseVirtualPrizeQR([FromBody] VirtualExchangeQRApiViewModel value)
        {
            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                var user = new UserInfoModel(Request);

                var result = servant.UseVirtualPrizeQR(user.Phone, value);

                ApiResult<string> apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        /// <summary>
        /// 消費者APP 獲得充值點數
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("RecycleBackMoney")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult RecycleBackMoney([FromBody] RecycleBackMoneyRequestViewModel value)
        {
            using (ExchangeRecordServant servant = new ExchangeRecordServant())
            {
                var user = new UserInfoModel(Request);

                var result = servant.RecycleBackMoney(value,user.Phone);

                var apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        /// <summary>
        /// 消費者APP 獲得QRCode獎品
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("ScanVirtualPrizeQR")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult ScanVirtualPrizeQR([FromBody] VirtualExchangeQRApiViewModel value)
        {
            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                var user = new UserInfoModel(Request);

                var result = servant.ScanVirtualPrizeQR(user.Phone, value);
                servant.InsertScanQRCodeErrorLog(user.Phone, result.Value.Text);
                ApiResult<VirtualExchangeQRDetailViewModel> apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        [ActionName("VirtualPrizeQRBundleSelect")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult VirtualPrizeQRBundleSelect([FromBody]VirtualPrizeQRBundleSelectRequestViewModel request)
        {
            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                var user = new UserInfoModel(Request);

                var result = servant.VirtualPrizeQRBundleSelect(user.Phone, request);
                servant.InsertScanQRCodeErrorLog(user.Phone, result.Value.Text);
                var apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
            }
        }

        [ActionName("ReservationTimeList")]
        [Token]
        [ApiException]
        [HttpGet]
        public IHttpActionResult ReservationTimeList(Guid Guid)
        {
            using(ReservationTimeServant servant = new ReservationTimeServant())
            {
                var user = new UserInfoModel(Request);
                var result = servant.ReservationTimeList(user.Phone, Guid);
                var apiResult = ApiResultHandler.ConvertApiResult(result);
                return Ok(apiResult);
            }
        }

        [ActionName("ReservatedService")]
        [Token]
        [ApiException]
        [HttpGet]
        public IHttpActionResult ReservatedService(Guid Guid,long TimeId)
        {
            using (ReservationTimeServant servant = new ReservationTimeServant())
            {
                var user = new UserInfoModel(Request);
                var result = servant.ReservatedService(user.Phone, Guid, TimeId);
                var apiResult = ApiResultHandler.ConvertApiResult(result);
                return Ok(apiResult);
            }
        }

        
        [ActionName("TakeSerialNumberDetail")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult TakeSerialNumberDetail(TakeSerialNumberDetailRequestViewModel vm)
        {
            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                var user = new UserInfoModel(Request);

                var result = servant.TakeSerialNumberDetail(user.Phone,vm);
                var apiResult = ApiResultHandler.ConvertApiResult(result);

                return Ok(apiResult);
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
