using Cocoma.ClawApp.Business.CoreBusiness.APPVersionBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness;
using System.Web.Http;
namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class APPVersionController : ApiController
    {
        /// <summary>
        /// 取得當前APP最新版本
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [ActionName("APPVersion")]
        [HttpPost]
        public IHttpActionResult APPVersion([FromBody] APPOSViewModel value)
        {
            APPVersionServant servant = new APPVersionServant();

            var result = servant.GetVersion(value.OS);
            if (result)
            {
                return Json(Api.OK(result.Value));
            }
            return Json(Api.Error("查無此資料",406));
        }
    }
}