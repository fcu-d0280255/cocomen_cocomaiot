using System.Web.Http;
using Binodata.Web.Common.Services;
using Binodata.Web.Common.Models;
using Cocoma.ClawApp.Business.SpGateway.Models;
using Cocoma.ClawApp.Business.SpGateway;
using Cocoma.ClawApp.Business.CoreBusiness.OrderBusiness;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class SpGatewayController : ApiController
    {
        [Route("api/SpGateway/OrderResult")]
        [HttpPost]
        public IHttpActionResult OrderResult([FromBody]SpGatewayResponse response)
        {
            SpGatewayService service = new SpGatewayService();
            bool success = service.Validate(response);
            if (success)
            {
                TradeInfoResponse tradInfoModel = service.GetResponseModel<TradeInfoResponse>(response.TradeInfo);
                using (OrderServant OrderService = new OrderServant())
                {
                    OrderService.UpdateOrderByResult(tradInfoModel);
                }
            }

            return Json("");
        }
    }
}

