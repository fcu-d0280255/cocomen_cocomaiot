using Binodata.ClawDevice.Management.Business.CoreBusiness.Services;
using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.CoinBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace Cocoma.ClawApp.Business.CoreBusiness.CoinBusiness
{
    public class CoinServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<Prize> dataAccess = null;
        private GenericDataAccess<VirtualPrize> virtualPrizeDataAccess = null;
        private GenericDataAccess<CoinWeightValue> coinWeightValueDataAccess = null;
        private GenericDataAccess<ReservationPrizeSetting> reservationPrizeSettingDataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        string picPath = WebConfigurationManager.AppSettings["FTPpath"];
        string path = null;

        public CoinServant()
        {
            InitDataAccess();
            path = "http://" + picPath + "/upload/Prize/";
        }
        public CoinServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            path = "http://" + picPath + "/upload/Prize/";
        }
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<Prize>(unitofWork);
            virtualPrizeDataAccess = new GenericDataAccess<VirtualPrize>(unitofWork);
            coinWeightValueDataAccess = new GenericDataAccess<CoinWeightValue>(unitofWork);
            reservationPrizeSettingDataAccess = new GenericDataAccess<ReservationPrizeSetting>(unitofWork);
        }

        /// <summary>
        /// 取得晶幣兌獎結果列表
        /// </summary>
        /// <returns></returns>
        public Optional<List<CoinExchangeListViewModel>> GetPrizeResult()
        {
            return logger.TryCatch(() =>
            {
                List<CoinExchangeListViewModel> vm = new List<CoinExchangeListViewModel>();

                vm = MergePrizeList();

                return Optional<List<CoinExchangeListViewModel>>.Ok(vm);
            });
        }

        private List<CoinExchangeListViewModel> MergePrizeList()
        {
            int gameType = (int)PrizeRuleTypeCode.Coin;
            int entityAttribute = (int)PrizeAttributeName.Entity;
            int virtualAttribute = (int)PrizeAttributeName.Virtual;

            var query = coinWeightValueDataAccess.QueryByCondition(x => true);

            List<int> coinPrizeIdList = query.Where(x => x.AttributeId == entityAttribute).Select(x => x.PrizeId).ToList();
            List<CoinExchangeListViewModel> resultPrize = ConvertBasicPrizeApi(gameType, coinPrizeIdList);

            List<int> coinVirtualPrizeIdList = query.Where(x => x.AttributeId == virtualAttribute).Select(x => x.PrizeId).ToList();
            List<CoinExchangeListViewModel> resultVirtualPrize = ConvertBasicVirtualPrizeApi(gameType, coinVirtualPrizeIdList);

            resultPrize.AddRange(resultVirtualPrize);
            foreach(var item in resultPrize)
            {
                if (reservationPrizeSettingDataAccess.QueryByCondition(x => x.PrizeGuid == item.Guid && x.IsPulish).Any())
                    item.CanReservate = true;
            }
            return resultPrize;
        }

        private List<CoinExchangeListViewModel> ConvertBasicPrizeApi(int gameType, List<int> coinPrizeIdList)
        {
            if (coinPrizeIdList != null)
            {
                List<Prize> prizeList = dataAccess.QueryByCondition(x => x.PrizeRule.RuleTypeId == gameType && x.Publish == true && coinPrizeIdList.Contains((int)x.Id)).ToList();
                var basicPrize = prizeList.Select(i => new CoinExchangeListViewModel
                {
                    Guid = i.GUID,
                    Title = i.Title,
                    Name = i.Name,
                    Description = i.Description,
                    PicUrl = i.Picture.Select(m => path + m.FileName),
                    ShippingType = i.ShippingType,
                    IsBig = i.IsBig,
                    CreateDateTime = i.CreateDateTime,
                    UpdateDateTime = i.UpdateDateTime,
                    AttributeId = i.AttributeId
                }).ToList();
                return basicPrize;
            }
            return null;
        }

        private List<CoinExchangeListViewModel> ConvertBasicVirtualPrizeApi(int gameType, List<int> coinVirtualPrizeIdList)
        {
            if (coinVirtualPrizeIdList != null)
            {
                List<VirtualPrize> virtualPrizeList = virtualPrizeDataAccess.QueryByCondition(x => x.PrizeRule.RuleTypeId == gameType && coinVirtualPrizeIdList.Contains((int)x.Id) && x.Publish == true && x.DueDateTime.Value.CompareTo(DateTime.UtcNow) > 0 && x.Inventory > 0).ToList();
                var basicPrize = virtualPrizeList.Select(i => new CoinExchangeListViewModel
                {
                    Guid = i.GUID,
                    Title = i.Title,
                    Name = i.Name,
                    Description = i.Description,
                    PicUrl = i.Picture.Select(m => path + m.FileName),
                    ShippingType = i.ShippingType,
                    IsBig = i.IsBig,
                    CreateDateTime = i.CreateDateTime,
                    UpdateDateTime = i.UpdateDateTime,
                    AttributeId = i.AttributeId
                }).ToList();

                return basicPrize;
            }
            return null;
        }

        public void Dispose()
        {
            if (dataAccess != null)
            {
                dataAccess.Dispose();
            }
        }
    }
}
