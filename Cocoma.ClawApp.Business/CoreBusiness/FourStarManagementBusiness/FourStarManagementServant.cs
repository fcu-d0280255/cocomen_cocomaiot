using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.BingoManagementBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.FourStarManagementBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;
using System.Web.Script.Serialization;

namespace Cocoma.ClawApp.Business.CoreBusiness.FourStarManagementBusiness
{
    public class FourStarManagementServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<FourStarSubject> dataAccess = null;
        private GenericDataAccess<Prize> PrizeDataAccess = null;
        private GenericDataAccess<VirtualPrize> virtualPrizeDataAccess = null;
        private GenericDataAccess<ReservationPrizeSetting> reservationPrizeSettingDataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        private static string timeZone = null;
        string picPath = WebConfigurationManager.AppSettings["FTPpath"];
        string path = null;

        public FourStarManagementServant()
        {
            InitDataAccess();
            path = "http://" + picPath + "/upload/Prize/";
        }
        public FourStarManagementServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
            path = "http://" + picPath + "/upload/Prize/";
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<FourStarSubject>(unitofWork);
            PrizeDataAccess = new GenericDataAccess<Prize>(unitofWork);
            virtualPrizeDataAccess = new GenericDataAccess<VirtualPrize>(unitofWork);
            reservationPrizeSettingDataAccess = new GenericDataAccess<ReservationPrizeSetting>(unitofWork);
        }

        public Optional<string> Create(FourStarManagementCreateViewModel vm)
        {
            return logger.Transaction(() =>
            {
                string FourStarString = vm.FirstBallNumber + "," + vm.SecondBallNumber + "," + vm.ThirdBallNumber + "," + vm.FourthBallNumber;

                FourStarSubject fourSubject = new FourStarSubject();

                fourSubject.GUID = Guid.NewGuid();
                fourSubject.Value = FourStarString;
                fourSubject.Active = false;
                fourSubject.CreateDateTime = DateTime.UtcNow;

                dataAccess.Add(fourSubject);

                return Optional<string>.Ok("Data has been inserted.");
            });
        }



        public Optional<List<FourStarManagementIndexViewModel>> List()
        {
            return logger.TryCatch(() =>
            {
                IQueryable<FourStarSubject> query = dataAccess.QueryByCondition(x => true).OrderByDescending(x => x.Active).ThenByDescending(x => x.CreateDateTime
                );

                List<FourStarManagementIndexViewModel> vm = new List<FourStarManagementIndexViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<FourStarSubject, FourStarManagementIndexViewModel>(query, (dbm, vms) =>
                    {
                        string[] FourStarSubjectValue = dbm.Value.Split(',');
                        int[] FourStarSplitValue = Array.ConvertAll(FourStarSubjectValue, x => Int32.Parse(x));

                        string timeZone = UserTimeZoneService.GetUserTimeZone(user);
                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone);

                        vms.FirstBallNumber = FourStarSplitValue[0];
                        vms.SecondBallNumber = FourStarSplitValue[1];
                        vms.ThirdBallNumber = FourStarSplitValue[2];
                        vms.FourthBallNumber = FourStarSplitValue[3];
                    });
                }

                return Optional<List<FourStarManagementIndexViewModel>>.Ok(vm);
            });
        }

        public Optional<string> Delete(Guid GUID)
        {
            return logger.Transaction(() =>
            {
                FourStarSubject fourStarSubject = dataAccess.QueryByCondition(x => x.GUID == GUID).Single();

                dataAccess.Delete(fourStarSubject);

                return Optional<string>.Ok("record has been affected");
            });
        }

        public Optional<string> FourStarActive(Guid GUID, Guid notActive)
        {
            return logger.Transaction(() =>
            {
                FourStarSubject fourStarSubject = dataAccess.QueryByCondition(x => x.GUID == GUID).Single();
                fourStarSubject.Active = true;
                dataAccess.Update(fourStarSubject);

                FourStarSubject NoActiveSubject = dataAccess.QueryByCondition(x => x.GUID == notActive).Single();
                NoActiveSubject.Active = false;
                dataAccess.Update(NoActiveSubject);

                return Optional<string>.Ok("record has been affected");
            });
        }


        public Optional<FourStarApiViewModel> GetFourStarResult(string account, int[] SelectedBall)
        {
            return logger.TryCatch(() =>
            {
                FourStarApiViewModel vm = new FourStarApiViewModel();


                var UserBall = GetUserBalls(account);

                GetBallNumber(UserBall, vm);
                vm.Value.Prize = MergePrizeList();

                vm.Message = "請點擊四連線";

                if (SelectedBall.Length != 0)
                {
                    var prizeDate = GetPrizeMessage(UserBall, SelectedBall);

                    vm.Message = prizeDate.Item1;
                    foreach (var prize in vm.Value.Prize)
                    {
                        prize.IsExchange = prizeDate.Item2;
                    }
                    
                }

                return Optional<FourStarApiViewModel>.Ok(vm);
            });
        }

        private Tuple<string, bool> GetPrizeMessage(int[] UserBalls, int[] SelectedBall)
        {
            string message = "不足四顆";
            bool IsExchange = false;

            var hasSelectedBall = HasSelectBall(UserBalls, SelectedBall);

            if (hasSelectedBall)
            {
                message = "恭喜得獎";
                IsExchange = true;
            }

            return new Tuple<string, bool>(message, IsExchange);
        }

        private List<BasicPrizeApiViewModel> MergePrizeList()
        {
            int gameType = (int)PrizeRuleTypeCode.FourStar;

            var resultPrize = ConvertBasicPrizeApi(gameType);
            var resultVirtualPrize = ConvertBasicVirtualPrizeApi(gameType);

            resultPrize.AddRange(resultVirtualPrize);
            foreach(var item in resultPrize)
            {
                if (reservationPrizeSettingDataAccess.QueryByCondition(x => x.PrizeGuid == item.Guid && x.IsPulish).Any())
                    item.CanReservate = true;
            }

            return resultPrize;
        }

        private List<BasicPrizeApiViewModel> ConvertBasicPrizeApi(int gameType)
        {
            List<Prize> prizeList = PrizeDataAccess.QueryByCondition(x => x.PrizeRule.RuleTypeId == gameType && x.Publish == true).ToList();
            var basicPrize = prizeList.Select(i => new BasicPrizeApiViewModel
            {
                Guid = i.GUID,
                Title = i.Title,
                Name = i.Name,
                Description = i.Description,
                PicUrl = i.Picture.Select(m => path + m.FileName),
                ShippingType = i.ShippingType,
                CreateDateTime = i.CreateDateTime,
                UpdateDateTime = i.UpdateDateTime,
                AttributeId = i.AttributeId,
                Inventory = i.Inventory,
                CoinCost = i.ExtraCoinCost == null || i.ExtraCoinCost < 0 ? 0 : (int)i.ExtraCoinCost

            }).ToList();

            return basicPrize;
        }

        private List<BasicPrizeApiViewModel> ConvertBasicVirtualPrizeApi(int gameType)
        {
            List<VirtualPrize> virtualPrizeList = virtualPrizeDataAccess.QueryByCondition(x => x.PrizeRule.RuleTypeId == gameType && x.Publish == true && x.DueDateTime.Value.CompareTo(DateTime.UtcNow) > 0 ).ToList();
            var basicPrize = virtualPrizeList.Select(i => new BasicPrizeApiViewModel
            {
                Guid = i.GUID,
                Title = i.Title,
                Name = i.Name,
                Description = i.Description,
                PicUrl = i.Picture.Select(m => path + m.FileName),
                ShippingType = i.ShippingType,
                CreateDateTime = i.CreateDateTime,
                UpdateDateTime = i.UpdateDateTime,
                AttributeId = i.AttributeId,
                Inventory = i.Inventory,
                CoinCost = 0
            }).ToList();

            return basicPrize;
        }

        private void GetBallNumber(int[] UserBall, FourStarApiViewModel vm)
        {
            vm.Value = new FourStarListApiViewModel();
            vm.Value.Prize = new List<BasicPrizeApiViewModel>();

            //取出四星彩上架的球字串
            var ActiveFourStar = dataAccess.QueryByCondition(x => x.Active == true).ToArray();

            List<int[]> ActiveBallList = new List<int[]>();
            List<int[]> HasBallList = new List<int[]>();

            foreach (var item in ActiveFourStar)
            {
                //將球列字串改為整數陣列
                string[] dbBallStringArray = item.Value.Split(',');
                int[] dbBallIntArray = Array.ConvertAll(dbBallStringArray, x => Int32.Parse(x));

                //
                ActiveBallList.Add(dbBallIntArray);
                HasBallList.Add(SetHasBall(dbBallIntArray, UserBall).ToArray());
            }

            vm.Value.BallNumber = ActiveBallList;
            vm.Value.HasBall = HasBallList;
        }

        private bool HasSelectBall(int[] UserBalls, int[] SelectedBall)
        {
            bool result = false;

            List<int> Intersect = new List<int>();

            foreach (var item in SelectedBall)
            {
                var UserBallIndex = Array.IndexOf(UserBalls, item);

                if (UserBallIndex > -1)
                {
                    Intersect.Add(UserBalls[UserBallIndex]);
                    UserBalls[UserBallIndex] = 0;
                }
            }

            if (Intersect.Count() == SelectedBall.Count())
            {
                result = true;
            }

            return result;
        }


        /// <summary>
        /// 取得使用者球號
        /// </summary>
        /// <param name="selectedBall"></param>
        /// <returns></returns>
        private int[] GetUserBalls(string account)
        {
            var memberDataAccess = new GenericDataAccess<Cocoma.Member.Entities.Member>(unitofWork);
            var member = memberDataAccess.QueryByCondition(m => m.Account == account).SingleOrDefault();
            member.MemberMarkDetail.FourStarRemind = false;
            memberDataAccess.Update(member);

            var BallPocketDataAccess = new GenericDataAccess<BallPocket>(unitofWork);
            IQueryable<BallPocket> query = BallPocketDataAccess.QueryByCondition(x => x.MemberId == member.MemberId && x.Amount > 0);

            List<int> pocketBallList = new List<int>();

            foreach (var item in query)
            {
                GetPocketBallList(pocketBallList, item);
            }

            var pocket = pocketBallList.ToArray();

            return pocket;
        }

        private static void GetPocketBallList(List<int> pocketBallList, BallPocket pocket)
        {
            var PocketBall = pocket.Ball.BallNumber;

            for (int i = 0; i < pocket.Amount; i++)
            {
                pocketBallList.Add(PocketBall);
            }
        }

        public static List<int> SetHasBall(int[] dbBallIntArray, int[] userBall)
        {
            List<int> hasBallArrayList = new List<int>();
            // Array.CopyTo(userBall,0);

            int[] userBallArray = new int[userBall.Length];
            userBall.CopyTo(userBallArray,0);

            foreach (var item in dbBallIntArray)
            {
                var userBallindex = Array.IndexOf(userBallArray, item);
                var ball = Convert.ToInt32(userBallindex >= 0);

                hasBallArrayList.Add(ball);

                if (userBallindex > -1)
                {
                    userBallArray[userBallindex] = 0;

                }
            }

            return hasBallArrayList;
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
