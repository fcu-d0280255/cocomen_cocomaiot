using System.Web.Http;
using Binodata.Web.Common.Models;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class EncodeController : ApiController
    {
        [HttpPost]
        public IHttpActionResult Post([FromBody]ParameterViewModel vm)
        {
            string encode = new BarcodeModel { Value = vm.Mac }.Serial();

            return Json( Api.OK( encode ) );
        }

        /// <summary>
        ///  { "Mac": "00:1c:ac:01:00:00" }
        /// </summary>
        public class ParameterViewModel
        {
            public string Mac { get; set; }
        }
    }
}
