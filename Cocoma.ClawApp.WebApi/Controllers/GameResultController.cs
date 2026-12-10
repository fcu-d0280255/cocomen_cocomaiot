using System.Web.Http;
using Cocoma.ClawApp.Business.CoreBusiness.CommTaskBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.CommTaskBusiness.ViewModels;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class GameResultController : ApiController
    {
        [ApiException]
        [HttpPost]
        public IHttpActionResult Post([FromBody]GameResultViewModel vm)
        {
            if( string.IsNullOrEmpty( vm.TaskId )  )
                return Json(Api.Error("TaskId 不能為空"));

            CommTaskServant.GameComplete( vm );
            return Json(Api.OK(vm));
        }
    }
}


