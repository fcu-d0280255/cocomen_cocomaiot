using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DataResult;
using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.CommBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.CommServerBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.CommTaskBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Transactions;
using System.Web.Http;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class ZeroController : ApiController
    {
        [HttpPost]
        public IHttpActionResult Post([FromBody]ZeroViewModel vm)
        {

            CommServerServant servant = new CommServerServant();
            var result = servant.SetZero(vm);

            return Json(ApiResultHandler.OK(result));

        }
    }
}
