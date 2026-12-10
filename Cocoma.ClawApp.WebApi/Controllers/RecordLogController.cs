using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.RecordLogBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.RecordLogBusiness.ViewModels;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class RecordLogController : ApiController
    {
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult InsertReceiptVerifierLog([FromBody]InsertReceiptVerifierLogViewModel vm)
        {
            var user = new UserInfoModel(Request);
            using (RecordLogServant servant = new RecordLogServant())
            {
                servant.InsertReceiptVerifierLog(vm);
                return Json(Api.OK(vm));
            }
        }
    }
}