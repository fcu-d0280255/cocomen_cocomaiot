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
    public class PrizeBingoServant
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        private string account = null;
        private GenericDataAccess<Prize> prizeDataAccess = null;
        private GenericDataAccess<VirtualPrize> virtualPrizeDataAccess = null;
        private GenericDataAccess<Cocoma.Member.Entities.Member> memberDataAccess = null;
        private GenericDataAccess<BallPocket> ballPocketDataAccess = null;
        private GenericDataAccess<ReservationPrizeSetting> reservationPrizeSettingDataAccess = null;
        private IUnitOfWork unitofWork = null;
        string picPath = WebConfigurationManager.AppSettings["FTPpath"];
        string path = null;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="cellphone">使用者手機</param>
        public PrizeBingoServant(string cellphone)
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
            reservationPrizeSettingDataAccess = new GenericDataAccess<ReservationPrizeSetting>(unitofWork);
        }

        /// <summary>
        /// 取得賓果兌獎結果列表
        /// </summary>
        /// <param name="selectedBall">使用者所選取的對獎球號</param>
        /// <returns></returns>
        public Optional<BingoApiViewModel> GetBingoResult(int[] selectedBall)
        {
            return logger.TryCatch(() =>
            {
                BingoApiViewModel vm = new BingoApiViewModel();
                vm.Value = new BingoPrizeListApiViewModel();

                var member = memberDataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault();
                member.MemberMarkDetail.BingoRemind = false;
                memberDataAccess.Update(member);

                var userBall = GetUserBalls(selectedBall);

                BingoServant servant = new BingoServant();
                Optional<BingoModel> bingoModel = servant.TrailBingo(userBall.Value, selectedBall);
                if (bingoModel.ErrorCode != 0)
                {
                    return Optional<BingoApiViewModel>.Error(bingoModel.ErrorMessage);
                }
                vm.Value.BallNumber = bingoModel.Value.Bingo;
                vm.Value.SelectBall = bingoModel.Value.SelectedBall;

                int bingoResult = selectedBall == null ? 0 : bingoModel.Value.BingoResult;

                vm.Value.Prize = MergePrizeList(bingoResult); //Prize + VirtualPrize

                vm.Message = bingoResult == 0 ? "請點擊賓果盤" : string.Format("恭喜{0}連線", bingoResult);

                return Optional<BingoApiViewModel>.Ok(vm);
            });
        }

        private List<BasicPrizeApiViewModel> MergePrizeList(int bingoResult)
        {
            int gameType = (int)PrizeRuleTypeCode.Bingo;

            var resultPrize = ConvertBasicPrizeApi(gameType, bingoResult);
            var resultVirtualPrize = ConvertBasicVirtualPrizeApi(gameType, bingoResult);

            resultPrize.AddRange(resultVirtualPrize);
            foreach (var item in resultPrize)
            {
                if (reservationPrizeSettingDataAccess.QueryByCondition(x => x.PrizeGuid == item.Guid && x.IsPulish).Any())
                    item.CanReservate = true;
            }

            return resultPrize;
        }

        private List<BasicPrizeApiViewModel> ConvertBasicPrizeApi(int gameType, int bingoResult)
        {
            List<Prize> prizeList = prizeDataAccess.QueryByCondition(x => x.PrizeRule.RuleTypeId == gameType && x.Publish == true).ToList();
            var basicPrize = prizeList.Select(i => new BasicPrizeApiViewModel()
            {
                Guid = i.GUID,
                Title = i.Title,
                Name = i.Name,
                Description = i.Description,
                PicUrl = i.Picture.Select(m => path + m.FileName),
                ShippingType = i.ShippingType,
                CreateDateTime = i.CreateDateTime,
                UpdateDateTime = i.UpdateDateTime,
                IsExchange = IsExchange(i.PrizeRule, bingoResult),
                AttributeId = i.AttributeId,
                Inventory = i.Inventory,
                CoinCost = i.ExtraCoinCost == null || i.ExtraCoinCost < 0 ? 0 : (int)i.ExtraCoinCost

            }).ToList();

            return basicPrize;
        }

        private List<BasicPrizeApiViewModel> ConvertBasicVirtualPrizeApi(int gameType, int bingoResult)
        {
            List<VirtualPrize> virtualPrizeList = virtualPrizeDataAccess.QueryByCondition(x => x.PrizeRule.RuleTypeId == gameType && x.Publish == true && x.DueDateTime.Value.CompareTo(DateTime.UtcNow) > 0 && x.Inventory > 0).ToList();
            var basicPrize = virtualPrizeList.Select(i => new BasicPrizeApiViewModel()
            {
                Guid = i.GUID,
                Title = i.Title,
                Name = i.Name,
                Description = i.Description,
                PicUrl = i.Picture.Select(m => path + m.FileName),
                ShippingType = i.ShippingType,
                CreateDateTime = i.CreateDateTime,
                UpdateDateTime = i.UpdateDateTime,
                IsExchange = IsExchange(i.PrizeRule, bingoResult),
                AttributeId = i.AttributeId,
                Inventory = i.Inventory,
                CoinCost = 0
            }).ToList();

            return basicPrize;
        }

        /// <summary>
        /// 賓果兌獎檢查 (Prize)
        /// </summary>
        /// <param name="prizeId">賓果獎品識別序號</param>
        /// <param name="selectedBall">兌獎號碼</param>
        /// <returns></returns>
        public Optional<string> ExchangePrize(ExchangeStartViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                var userBall = GetUserBalls(vm.Ball);

                Prize prize = prizeDataAccess.QueryByCondition(x => x.GUID == vm.PrizeId && x.Publish == true).FirstOrDefault();
            
                if (userBall.Value.Count() != 0 && prize != null)
                {
                    BingoServant servant = new BingoServant();
                    Optional<BingoModel> bingoModel = servant.TrailBingo(userBall.Value, vm.Ball);
                    if (bingoModel.ErrorCode != 0)
                    {
                        return Optional<string>.Error(bingoModel.ErrorMessage);
                    }

                    if (IsExchange(prize.PrizeRule, bingoModel.Value.BingoResult))
                    {
                        return Optional<string>.Ok("success");
                    }
                }
                //TODO
                return Optional<string>.Error("faild");
            });
        }

        /// <summary>
        /// 賓果兌獎檢查 (VirtualPrize)
        /// </summary>
        /// <param name="prizeId">賓果獎品識別序號</param>
        /// <param name="selectedBall">兌獎號碼</param>
        /// <returns></returns>
        public Optional<string> ExchangeVirtualPrize(ExchangeStartViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                var userBall = GetUserBalls(vm.Ball);

                VirtualPrize prize = virtualPrizeDataAccess.QueryByCondition(x => x.GUID == vm.PrizeId && x.Publish == true && x.DueDateTime.Value.CompareTo(DateTime.UtcNow) > 0 && x.Inventory > 0).FirstOrDefault();

                if (userBall.Value.Count() != 0 && prize != null)
                {
                    BingoServant servant = new BingoServant();
                    Optional<BingoModel> bingoModel = servant.TrailBingo(userBall.Value, vm.Ball);
                    if (bingoModel.ErrorCode != 0)
                    {
                        return Optional<string>.Error(bingoModel.ErrorMessage);
                    }

                    if (IsExchange(prize.PrizeRule, bingoModel.Value.BingoResult))
                    {
                        return Optional<string>.Ok("success");
                    }
                }
                //TODO
                return Optional<string>.Error("faild");
            });
        }

        /// <summary>
        /// 取得使用者球號
        /// </summary>
        /// <param name="selectedBall"></param>
        /// <returns></returns>
        private Optional<int[]> GetUserBalls(int[] selectedBall)
        {
            return logger.TryCatch(() =>
            {
                var member = memberDataAccess.QueryByCondition(m => m.Account == account).SingleOrDefault();
                IQueryable<BallPocket> query = ballPocketDataAccess.QueryByCondition(x => x.MemberId == member.MemberId && x.Amount > 0);
                int[] pocket = query.Select(x => x.Ball.BallNumber).ToArray();

                int ballCount = selectedBall.Count();

                if (pocket.Intersect(selectedBall).Count() != ballCount)
                {

                    return Optional<int[]>.Error("球號不存在", 407);
                }

                return Optional<int[]>.Ok(pocket);
            });

        }

        /// <summary>
        /// 是否能夠兌換獎品
        /// </summary>
        /// <param name="rule"></param>
        /// <param name="bingoResult"></param>
        /// <returns></returns>
        private bool IsExchange(PrizeRule rule, int bingoResult)
        {
            int rulecount = Int32.Parse(rule.Condition.Split('條')[0]);

            return rulecount == bingoResult;
        }
    }
}
