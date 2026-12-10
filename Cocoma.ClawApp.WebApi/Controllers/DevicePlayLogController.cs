using System.Web.Http;

using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.CommTaskBusiness;
using Cocoma.ClawApp.WebApi.Extensions;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class DevicePlayLogController : ApiController
    {
        [HttpPost]
        public IHttpActionResult Post([FromBody]ParameterViewModel vm)
        {
            string timeZone = this.GetClientTimeZone();
            var result = CommTaskServant.Index( vm.DeviceGuid, vm.WhichPage, vm.PageSize, timeZone);
            return Json( Api.OK( result ) );
        }
    }

    /// <summary>
    ///  { "Mac": "00:1c:ac:01:00:00", "WhichPage": "10", "PageSize": "5" }
    /// </summary>
    public class ParameterViewModel
    {
        public string DeviceGuid { get; set; }
        public int PageSize { get; set; }
        /// <summary>
        /// 機器是從第零頁開始,人不是...
        /// </summary>
        public int WhichPage
        {
            get
            {
                return Page - 1;
            }
            set
            {
                Page = value;
            }
        }

        private int Page;
    }
}
