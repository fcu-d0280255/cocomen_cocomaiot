using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Model;
using Binodata.IoT.Library.DataResult;
using Binodata.IoT.Library.Utility;
using System.Web.Http;

namespace Binodata.ClawDevice.Management.Web.Controllers.Api
{
    public class CocoMachineSiteListController : ApiController
    {
        [ActionName("CocoMachineSiteList")]
        [HttpPost]
        public IHttpActionResult CocoMachineSiteList([FromBody] CocoMachineSitesViewModel value)
        {
            //新版
            using (var servant = new LocationServant())
            {
                return Json(servant.CocoMachineSitesList(value));
            }
        }
    }
}
