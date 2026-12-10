using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Model;
using Binodata.IoT.Library.DataResult;
using Binodata.IoT.Library.Utility;
using System.Web.Http;

namespace Binodata.ClawDevice.Management.Web.Controllers.Api
{
    public class CocoMachineSiteController : ApiController
    {
        [ActionName("CocoMachineSites")]
        [HttpPost]
        public IHttpActionResult CocoMachineSites([FromBody] CocoMachineSitesViewModel value)
        {
            //舊版
            using (var servant = new LocationServant())
            {
                return Json(servant.CocoMachineSites(value));
            }
        }
    }
}
