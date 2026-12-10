using System.Web.Http;
using System.Transactions;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Models;
using Cocoma.ClawApp.Business.CoreBusiness.CommBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.CommServerBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.CommTaskBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.CommTaskBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness;
using System;
using Binodata.ClawDevice.Management.Business.Security;
using System.Web;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualGameBusiness;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class StartVirtualGameController : ApiController
    {
        [Token]
        [CheckMember]
        //[CheckCount]
        [ApiException]
        [HttpPost]
        public IHttpActionResult Post([FromBody]StartVirtualGameViewModel vm)
        {
            var user = new UserInfoModel(Request);
            SymmetricEncryption encryptservice = new SymmetricEncryption();
            using (TransactionScope scope = new TransactionScope())
            {
                CommTaskServant commTaskServant = new CommTaskServant();
                var validateResult = commTaskServant.VirtualGameStartValidate(user.Phone,vm.Currency);
                if (validateResult)
                {
                    var service = new DeviceServant();
                    Guid deviceGuid = Guid.Parse("EB449F67-9318-4566-913C-29EE035F5ABB"); //TODO 虛擬遊戲的預設地址
                    var taskId = CommTaskServant.Create(new CreateViewModel(user.Phone, deviceGuid));
                    VirtualGameServant servant = new VirtualGameServant();
                    var result = servant.StartVirtualGame(taskId, vm.Currency, user.Phone);
                    scope.Complete();
                    return Json(Api.OK(result.Value));
                }
                else
                {
                    scope.Complete();
                    return Json(Api.Error(validateResult.ErrorMessage));
                }
            }
        }

        [Token]
        [CheckMember]
        [CheckCount]
        [ApiException]
        [HttpGet]
        public IHttpActionResult Test()
        {
            var taskId = CommTaskServant.Create(new CreateViewModel("0928657289", Guid.Parse("783BC159-282E-4B57-9F15-D1B5D3E95A39")));
            return Json(Api.OK( new { taskId = taskId } ));
        }
    }
}
