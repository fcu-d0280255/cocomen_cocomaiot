using System.Web.Http;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualGameBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualGameBusiness;
using Cocoma.ClawApp.WebApi.Models;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.CommTaskBusiness.ViewModels;
using Binodata.IoT.Library.DataResult;
using System.Transactions;
using Cocoma.ClawApp.Business.CoreBusiness.CommTaskBusiness;
using Cocoma.ClawApp.Business.DBBusiness;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class VirtualGameResultController : ApiController
    {
        [Route("api/VirtualGameResult")]
        [Token]
        [CheckMember]
        [ApiException]
        [HttpPost]
        public IHttpActionResult Post([FromBody]VirtualGameApiViewModel vm)
        {
            using (VirtualGameServant servant = new VirtualGameServant())
            {
                var user = new UserInfoModel(Request);

                CommTaskServant commTaskServant = new CommTaskServant();
                var validateResult = commTaskServant.VirtualGameStartValidate(user.Phone, vm.Currency);
                if (validateResult)
                {
                    if (string.IsNullOrEmpty(vm.TaskId))
                        return Json(Api.Error("TaskId 不能為空"));
                    else if (CommTaskRecord.Any(x => x.TaskId == vm.TaskId) == false)
                        return Json(Api.Error("TaskId 不存在"));

                    Optional<VirtualGameResultViewModel> result = servant.GameComplete(user.Phone, vm);
                    return Json(Api.OK(result.Value));
                }
                else
                {
                    return Json(Api.Error(validateResult.ErrorMessage));
                }
            }
        }

        [Token]
        [ApiException]
        [HttpPost]
        [APPVersion]
        public IHttpActionResult DrawCards([FromBody]DrawCardsRequestViewModel vm)
        {
            using (VirtualGameServant servant = new VirtualGameServant())
            {
                var user = new UserInfoModel(Request);
                var result = servant.DrawCards(user.Phone, vm);
                var apiResult = ConvertToApiResult(result);
                return Json(apiResult);

            }
        }

        [ApiException]
        [HttpGet]
        public IHttpActionResult SlotGame()
        {
            using (VirtualGameServant servant = new VirtualGameServant())
            {
                var user = new UserInfoModel(Request);
                var result = servant.SlotGame2();
                return Json(new { Result = result });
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


