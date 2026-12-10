using AutoMapper;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Cocoma.ClawApp.Business.CoreBusiness;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.ClawApp.Business.SpGateway.Models;
using Cocoma.Member.Entities;
using Newtonsoft.Json;
using NLog.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace Cocoma.ClawApp.Business.SpGateway
{
    public class SpGatewayService
    {
        private string MerchantId;

        private string Key;

        private string Vi;

        private UserInfo user = null;
        private GenericDataAccess<SpGatewayCommonInfo> dataAccess = null;
        private static string timeZone = null;
        private IUnitOfWork unitofWork = null;

        private MapperConfiguration config;


        public SpGatewayService()
        {
            InitDataAccess();
            InitMapperConfig();
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
            //var commonInfo = dataAccess.QueryByCondition(x => true).Single();
            MerchantId = WebConfigurationManager.AppSettings["MerchantId"];
            Key = WebConfigurationManager.AppSettings["Key"];
            Vi = WebConfigurationManager.AppSettings["Vi"];
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<SpGatewayCommonInfo>(unitofWork);
        }

        private void InitMapperConfig()
        {
            config = new MapperConfiguration(cfg =>
            {

            });
        }

        

        /// <summary>
        /// 驗證資料正確性
        /// </summary>
        /// <param name="merchantId">The merchant identifier.</param>
        /// <returns></returns>
        public bool Validate(SpGatewayResponse model)
        {
            if (model.MerchantId != MerchantId)
            {
                return false;
            }
            var cryptoHelper = new CryptoHelper(Key, Vi);
            var sha = cryptoHelper.GetSha256String(model.TradeInfo);
            return sha == model.TradeSha;
        }

        /// <summary>
        /// Gets the response model.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T GetResponseModel<T>(string tradeInfo)
        {
            var cryptoHelper = new CryptoHelper(Key, Vi);
            var jsonString = cryptoHelper.DecryptAesString(tradeInfo);
            return JsonConvert.DeserializeObject<T>(jsonString);
        }

        /// <summary>
        /// To the dictionary.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public Dictionary<string, object> ToDictionary(object obj)
        {
            return obj.GetType()
                .GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Select(d => new { Name = d.Name, Value = d.GetValue(obj, null) })
                .Where(d => d.Value != null && string.IsNullOrWhiteSpace(d.Value.ToString()) == false)
                .ToDictionary(d => d.Name, d => d.Value);
        }

        public OrderInfo CreateOrder(string orderNo ,string email , Product product)
        {
            var tradeInfo = new TradeInfo()
            {
                MerchantID = MerchantId,
                //
                RespondType = "JSON",
                TimeStamp = ((Int32)(DateTime.Now.Subtract(new DateTime(1970, 1, 1))).TotalSeconds).ToString(),
                Version = "1.4",
                Amt = product.Amount,
                ItemDesc = product.Name,
                Email = email,
                EmailModify = 1,
                LoginType = 0,
                MerchantOrderNo = orderNo,
                TradeLimit = 180,
                CREDIT = 1,
                VACC = 1,
                NotifyURL = WebConfigurationManager.AppSettings["SpGatewayNotifyURL"],//"http://67121b67.ngrok.io/api/SpGateway/OrderResult",
                ReturnURL = WebConfigurationManager.AppSettings["SpGatewayReturnURL"],//"http://67121b67.ngrok.io/PurchaseOrder/Index/",
                CustomerURL = WebConfigurationManager.AppSettings["SpGatewayGetTradeNoURL"],
                ClientBackURL = WebConfigurationManager.AppSettings["SpGatewayReturnURL"],
            };
            SpGatewayService service = new SpGatewayService();
            var postData = service.ToDictionary(tradeInfo);
            var cryptoHelper = new CryptoHelper();
            var aesString = cryptoHelper.GetAesString(postData);

            SpGatewayRequest mmodel = new SpGatewayRequest()
            {
                MerchantId = MerchantId,
                TradeInfo = aesString,
                TradeSha = cryptoHelper.GetSha256String(aesString),
                Version = "1.4"
            };

            OrderInfo model = new OrderInfo()
            {
                Amt = product.Amount,
                MerchantOrderNo = orderNo,
                OrderDatetime = DateTime.Now,
                ProductName = product.Name,
                SpGatewayRequest = mmodel,
                TradeInfo = tradeInfo,
                ProductId= product.Id
            };

            return model;
        }
    }
}
