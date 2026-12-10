using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Binodata.ClawDevice.Management.Web.Controllers.Api.Location
{
    public class FindLocationController : ApiController
    {
        [Route("api/findlocation/{guid}")]
        [HttpGet]
        public IHttpActionResult Get(Guid? guid)
        {
            using (var servant = new LocationServant())
            {
                var vm = servant.Detail(guid.Value);

                return Json(vm.Value);
            }
        }

    }
}
