using AutoMapper;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Cocoma.ClawApp.Business.CoreBusiness.BingoBunsiness;
using Cocoma.ClawApp.Business.CoreBusiness.BingoBunsiness.Model;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness
{
    public class PrizeSingleBallServant
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        private string account = null;
        private GenericDataAccess<Prize> prizeDataAccess = null;
        private GenericDataAccess<VirtualPrize> virtualPrizeDataAccess = null;
        private GenericDataAccess<Cocoma.Member.Entities.Member> memberDataAccess = null;
        private GenericDataAccess<BallPocket> ballPocketDataAccess = null;
        private IUnitOfWork unitofWork = null;
        string picPath = WebConfigurationManager.AppSettings["FTPpath"];
        string path = null;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="cellphone">使用者手機</param>
        public PrizeSingleBallServant(string cellphone)
        {
            InitDataAccess();
            account = cellphone;
            path = "http://" + picPath + "/upload/Prize/";
        }

        /// <summary>
        /// 初始化資料存取
        /// </summary>
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            prizeDataAccess = new GenericDataAccess<Prize>(unitofWork);
            virtualPrizeDataAccess = new GenericDataAccess<VirtualPrize>(unitofWork);
            memberDataAccess = new GenericDataAccess<Member.Entities.Member>(unitofWork);
            ballPocketDataAccess = new GenericDataAccess<BallPocket>(unitofWork);
        }

        /// <summary>
        /// 取得單球兌獎結果列表
        /// </summary>
        /// <returns></returns>
        public Optional<SingleBallApiViewModel> GetPrizeResult()
        {
            return logger.TryCatch(() =>
            {
                SingleBallApiViewModel vm = new SingleBallApiViewModel();
                vm.Value = new List<SinglePrizeListApiViewModel>();

                int[] userBall = GetUserBalls();

                vm.Value = MergePrizeList(userBall); //Prize + VirtualPrize

                return Optional<SingleBallApiViewModel>.Ok(vm);
            });
        }

        private List<SinglePrizeListApiViewModel> MergePrizeList(int[] userBall)
        {
            int gameType = (int)PrizeRuleTypeCode.SingleBall;

            var resultPrize = ConvertBasicPrizeApi(gameType, userBall);
            var resultVirtualPrize = ConvertBasicVirtualPrizeApi(gameType, userBall);

            resultPrize.AddRange(resultVirtualPrize);

            return resultPrize;
        }

        private List<SinglePrizeListApiViewModel> ConvertBasicPrizeApi(int gameType, int[] userBall)
        {
            List<Prize> prizeList = prizeDataAccess.QueryByCondition(x => x.PrizeRule.RuleTypeId == gameType && x.Publish == true).ToList();
            var basicPrize = prizeList.Select(i => new SinglePrizeListApiViewModel
            {
                Guid = i.GUID,
                BallNumber = i.PrizeRule.Condition,
                Title = i.Title,
                Name = i.Name,
                Description = i.Description,
                ShippingType = i.ShippingType,
                PicUrl = i.Picture.Select(m => path + m.FileName),
                IsBig = i.IsBig,
                CreateDateTime = i.CreateDateTime,
                UpdateDateTime = i.UpdateDateTime,
                IsExchange = userBall.Any(x => x.ToString() == i.PrizeRule.Condition),
                AttributeId = i.AttributeId,
                CoinCost = i.ExtraCoinCost == null || i.ExtraCoinCost < 0 ? 0 : (int)i.ExtraCoinCost
            }).OrderBy(x => x.BallNumber).ToList();

            return basicPrize;
        }

        private List<SinglePrizeListApiViewModel> ConvertBasicVirtualPrizeApi(int gameType, int[] userBall)
        {
            List<VirtualPrize> virtualPrizeList = virtualPrizeDataAccess.QueryByCondition(x => x.PrizeRule.RuleTypeId == gameType && x.Publish == true && x.DueDateTime.Value.CompareTo(DateTime.UtcNow) > 0 && x.Inventory > 0).ToList();
            var basicPrize = virtualPrizeList.Select(i => new SinglePrizeListApiViewModel
            {
                Guid = i.GUID,
                BallNumber = i.PrizeRule.Condition,
                Title = i.Title,
                Name = i.Name,
                Description = i.Description,
                PicUrl = i.Picture.Select(m => path + m.FileName),
                ShippingType = i.ShippingType,
                IsBig = i.IsBig,
                CreateDateTime = i.CreateDateTime,
                UpdateDateTime = i.UpdateDateTime,
                IsExchange = userBall.Any(x => x.ToString() == i.PrizeRule.Condition),
                AttributeId = i.AttributeId,
                CoinCost = 0
            }).OrderBy(x => x.BallNumber).ToList();

            return basicPrize;
        }

        private string GetPrizePicName(long id)
        {
            var PictureDataAccess = new GenericDataAccess<Picture>(unitofWork);
            var pic = PictureDataAccess.QueryByCondition(x => x.PrizeId == id).SingleOrDefault();

            return pic.FileName;
        }

        /// <summary>
        /// 單球兌獎檢查  (Prize)
        /// </summary>
        /// <param name="prizeId">單球獎品識別序號</param>
        /// <returns></returns>
        public Optional<string> ExchangePrize(ExchangeStartViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                int[] userBall = GetUserBalls();

                Prize prize = prizeDataAccess.QueryByCondition(x => x.GUID == vm.PrizeId && x.Publish == true).FirstOrDefault();

                if (userBall.Count() != 0 && prize != null)
                {
                    if (userBall.Any(x => x.ToString() == prize.PrizeRule.Condition))
                    {
                        return Optional<string>.Ok("success");
                    }
                }

                return Optional<string>.Error("faild");
            });
        }

        /// <summary>
        /// 單球兌獎檢查 (VirtualPrize)
        /// </summary>
        /// <param name="prizeId">單球獎品識別序號</param>
        /// <returns></returns>
        public Optional<string> ExchangeVirtualPrize(ExchangeStartViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                int[] userBall = GetUserBalls();

                VirtualPrize prize = virtualPrizeDataAccess.QueryByCondition(x => x.GUID == vm.PrizeId && x.Publish == true && x.DueDateTime.Value.CompareTo(DateTime.UtcNow) > 0 && x.Inventory > 0).FirstOrDefault();

                if (userBall.Count() != 0 && prize != null)
                {
                    if (userBall.Any(x => x.ToString() == prize.PrizeRule.Condition))
                    {
                        return Optional<string>.Ok("success");
                    }
                }

                return Optional<string>.Error("faild");
            });
        }

        /// <summary>
        /// 取得使用者球號
        /// </summary>
        /// <param name="selectedBall"></param>
        /// <returns></returns>
        private int[] GetUserBalls()
        {
            var member = memberDataAccess.QueryByCondition(m => m.Account == account).SingleOrDefault();
            IQueryable<BallPocket> query = ballPocketDataAccess.QueryByCondition(x => x.MemberId == member.MemberId && x.Amount > 0);
            int[] pocket = query.Select(x => x.Ball.BallNumber).ToArray();

            return pocket;
        }
    }
}
