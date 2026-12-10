
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualGameBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.CommTaskBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.CommServerBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness;
using System.Transactions;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualGameBusiness
{
    public class VirtualGameServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<Ball> dataAccess = null;
        private GenericDataAccess<Member.Entities.Member> MemberDataAccess = null;
        private GenericDataAccess<MemberPocket> MemberPocketDataAccess = null;
        private GenericDataAccess<MemberPocketLog> MemberPocketLogDataAccess = null;
        private GenericDataAccess<BallPocket> BallPocketDataAccess = null;
        private GenericDataAccess<BallPocketLog> BallPocketLogDataAccess = null;
        private GenericDataAccess<CommTask> CommTaskDataAccess = null;
        private GenericDataAccess<CommTaskLog> CommTaskLogDataAccess = null;
        private GenericDataAccess<BingoSubject> bingoSujectDataAccess = null;
        private GenericDataAccess<FourStarSubject> fourStarSubjectDataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        private static string timeZone = null;

        public VirtualGameServant()
        {
            InitDataAccess();
        }
        public VirtualGameServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<Ball>(unitofWork);
            MemberDataAccess = new GenericDataAccess<Member.Entities.Member>(unitofWork);
            BallPocketDataAccess = new GenericDataAccess<BallPocket>(unitofWork);
            BallPocketLogDataAccess = new GenericDataAccess<BallPocketLog>(unitofWork);
            CommTaskDataAccess = new GenericDataAccess<CommTask>(unitofWork);
            CommTaskLogDataAccess = new GenericDataAccess<CommTaskLog>(unitofWork);
            MemberPocketDataAccess = new GenericDataAccess<MemberPocket>(unitofWork);
            MemberPocketLogDataAccess = new GenericDataAccess<MemberPocketLog>(unitofWork);
            bingoSujectDataAccess = new GenericDataAccess<BingoSubject>(unitofWork);
            fourStarSubjectDataAccess = new GenericDataAccess<FourStarSubject>(unitofWork);
        }

        public Optional<DrawCardsResponseViewModel> DrawCards(string account, DrawCardsRequestViewModel request)
        {
            var vm = new DrawCardsResponseViewModel();
            int Gotcha = 90, BallResult = 0;
            var member = MemberDataAccess.QueryByCondition(m => m.Account == account).FirstOrDefault();
            var pockets = MemberPocketDataAccess.QueryByCondition(p => p.MemberId == member.MemberId && p.CurrencyId != (int)CurrencyType.CoinPoint);
            if (member == null)
                return Optional<DrawCardsResponseViewModel>.Error("查無此使用者 !!");

            var depositamount = pockets.Sum(p => p.Amount);
            if (depositamount < request.Deposit)
            {
                return Optional<DrawCardsResponseViewModel>.Error("擁有次數不足 !!");
            }

            if(0 > request.Deposit)
            {
                return Optional<DrawCardsResponseViewModel>.Error("抽卡數量不對 !!");
            }

            var memberballpocket = member.BallPocket.Sum(p => p.Amount);
            var ballpocketupper = ProfileServant.GetLvl(account).BallUpper;
            
            if ((ballpocketupper - memberballpocket) < request.Deposit)
            {
                return Optional<DrawCardsResponseViewModel>.Error("背包格子不足 !!");
            }

            using (TransactionScope scope = new TransactionScope())
            {

                var balls = dataAccess.QueryByCondition(b => b.TypeId == 2);

                int CurrencyId = 0;
                if (request.Currency == "Coin")
                    CurrencyId = (int)CurrencyType.CoinPoint;

                if (CurrencyId == (int)CurrencyType.CoinPoint)
                {
                    return Optional<DrawCardsResponseViewModel>.Error("目前還不能使用晶幣");
                }

                ConsumeDeposit(request.Deposit, member, pockets);
                if(request.Deposit > 0)
                    member.MemberMarkDetail.DepositRecordRemind = true;
                member.CumNum += request.Deposit;
                MemberDataAccess.Update(member);

                List<DrawCardsWeightViewModel> list = new List<DrawCardsWeightViewModel>();
                List<DrawCardsWeightViewModel> resultlist = new List<DrawCardsWeightViewModel>();
                foreach (var ball in balls)
                {
                    list.Add(new DrawCardsWeightViewModel { BallId = ball.Id, BallNumber = ball.BallNumber, Weight = ball.VirtualValue });
                }

                var nowtime = DateTime.UtcNow;

                for (int i = 0; i < request.Deposit; i++)
                {
                    DrawCardsWeightViewModel result = new DrawCardsWeightViewModel();
                    if (RandomHelper.GetYesORNo(Gotcha))
                    {
                        result = RandomHelper.GetRandomObject<DrawCardsWeightViewModel>(list);
                        ProfileServant.AscBallPocket(member.Account, result.BallId);
                        BallPocketLogDataAccess.Add(new BallPocketLog
                        {
                            MemberId = member.MemberId,
                            BallNumber = result.BallNumber,
                            IncreaseAmount = 1,
                            CreateDateTime = nowtime
                        });
                        BallResult = result.BallNumber;
                    }
                    else
                    {
                        result.BallId = 0;
                        result.BallNumber = 0;
                        result.Weight = 0;
                        BallResult = 0;
                    }

                    CommTaskDataAccess.Add(new CommTask {
                        TaskId = Guid.NewGuid().ToString(),
                        MemberAccount = account,
                        DeviceMacAddress = null,
                        Status = 1,
                        Command = 0,
                        Result = BallResult.ToString(),
                        CreateDateTime = nowtime,
                        DeviceGuid = null
                    });

                    resultlist.Add(result);
                }

                if (resultlist.Any(x => x.BallNumber > 0))
                    member.MemberMarkDetail.BallBagRemind = true;

                if (CheckBingoBall(resultlist.Select(x => x.BallNumber).ToList()))
                    member.MemberMarkDetail.BingoRemind = true;

                if (CheckFourStarBall(resultlist.Select(x => x.BallNumber).ToList()))
                    member.MemberMarkDetail.FourStarRemind = true;

                MemberDataAccess.Update(member);

                VirtualGameServant servant = new VirtualGameServant();
                List<string> tempballs = new List<string>();

                foreach (var item in resultlist)
                {
                    string temp = servant.checkball(item.BallNumber);
                    tempballs.Add(temp);
                }

                vm.Balls = tempballs.ToArray();
                vm.Amount = resultlist.Count();

                scope.Complete();
            }

            var memberpocket = MemberPocketDataAccess.QueryByCondition(x => x.MemberId == member.MemberId);
            vm.MemberDeposit = memberpocket.Where(p => p.CurrencyId != (int)CurrencyType.CoinPoint).Sum(p => p.Amount);
            vm.MemberCoin = memberpocket.Where(p => p.CurrencyId == (int)CurrencyType.CoinPoint).FirstOrDefault().Amount;

            return Optional<DrawCardsResponseViewModel>.Ok(vm);

        }

        public String checkball(int ball)
        {
            var bingoquery = bingoSujectDataAccess.QueryByCondition(x => x.Active == true).Select(x => x.Value).ToList();
            var fourstarquery = fourStarSubjectDataAccess.QueryByCondition(X => X.Active == true).Select(x => x.Value).ToList();

            string[] BingoSubjectValue = bingoquery.First().Split(',');
            int[] BingoSplitValue = Array.ConvertAll(BingoSubjectValue, x => Int32.Parse(x));//賓果的球

            String temp = null;
            foreach (var item in fourstarquery)
            {
                temp = item + "," + temp;
            }
            temp = temp.Trim(',');
            string[] FourStarSubjectValue = temp.Split(',');
            int[] FourStarSplitValue = Array.ConvertAll(FourStarSubjectValue, x => Int32.Parse(x));//四星彩的球

            foreach (var item in BingoSplitValue)
            {
                if (item == ball)
                    return ball.ToString() + "B";

            }

            foreach (var item in FourStarSplitValue)
            {
                if (item == ball)
                    return ball.ToString() + "F";
            }

            return ball.ToString();
        }

        public void ConsumeDeposit(int amount, Member.Entities.Member member, IQueryable<MemberPocket> pocket)
        {
            int DrawAmount = amount;
            var systempocket = pocket.Where(p => p.CurrencyId == (int)CurrencyType.SystemPoint).FirstOrDefault();
            var purchasepocket = pocket.Where(p => p.CurrencyId == (int)CurrencyType.PurchasePoint).FirstOrDefault();
            var storepocket = pocket.Where(p => p.CurrencyId == (int)CurrencyType.StorePoint).FirstOrDefault();

            if (systempocket.Amount < DrawAmount)
            {
                DrawAmount -= systempocket.Amount;
                MemberPocketLogDataAccess.Add(new MemberPocketLog
                {
                    PocketId = systempocket.PocketId,
                    MemberId = member.MemberId,
                    DecreaseAmount = systempocket.Amount,
                    TransactionId = (int)TransactionType.VirtualGameSystem,
                    Memo = "抽卡消耗次數(系統次數)",
                    CreateDateTime = DateTime.UtcNow
                });
                systempocket.Amount = 0;
                MemberPocketDataAccess.Update(systempocket);

                if (purchasepocket.Amount < DrawAmount)
                {
                    DrawAmount -= purchasepocket.Amount;
                    MemberPocketLogDataAccess.Add(new MemberPocketLog
                    {
                        PocketId = purchasepocket.PocketId,
                        MemberId = member.MemberId,
                        DecreaseAmount = purchasepocket.Amount,
                        TransactionId = (int)TransactionType.VirtualGamePurchase,
                        Memo = "抽卡消耗次數(消費次數)",
                        CreateDateTime = DateTime.UtcNow
                    });
                    purchasepocket.Amount = 0;
                    MemberPocketDataAccess.Update(purchasepocket);
                    storepocket.Amount -= DrawAmount;
                    MemberPocketLogDataAccess.Add(new MemberPocketLog
                    {
                        PocketId = storepocket.PocketId,
                        MemberId = member.MemberId,
                        DecreaseAmount = DrawAmount,
                        TransactionId = (int)TransactionType.VirtualGameStorePoint,
                        Memo = "抽卡消耗次數(內購次數)",
                        CreateDateTime = DateTime.UtcNow
                    });
                    MemberPocketDataAccess.Update(storepocket);
                }
                else
                {
                    purchasepocket.Amount -= DrawAmount;
                    MemberPocketLogDataAccess.Add(new MemberPocketLog
                    {
                        PocketId = purchasepocket.PocketId,
                        MemberId = member.MemberId,
                        DecreaseAmount = DrawAmount,
                        TransactionId = (int)TransactionType.VirtualGamePurchase,
                        Memo = "抽卡消耗次數(消費次數)",
                        CreateDateTime = DateTime.UtcNow
                    });
                    MemberPocketDataAccess.Update(purchasepocket);
                }
            }
            else
            {
                systempocket.Amount -= DrawAmount;
                MemberPocketLogDataAccess.Add(new MemberPocketLog
                {
                    PocketId = systempocket.PocketId,
                    MemberId = member.MemberId,
                    DecreaseAmount = DrawAmount,
                    TransactionId = (int)TransactionType.VirtualGameSystem,
                    Memo = "抽卡消耗次數(系統次數)",
                    CreateDateTime = DateTime.UtcNow
                });
                MemberPocketDataAccess.Update(systempocket);
            }
        }

        /// <summary>
        /// 更新遊戲狀態和扣點
        /// </summary>
        public Optional<VirtualGameResultViewModel> GameComplete(string account, VirtualGameApiViewModel gameInfo)
        {
            return logger.Transaction(() =>
            {
                VirtualGameResultViewModel vm = new VirtualGameResultViewModel();
                vm.TaskId = gameInfo.TaskId;

                List<Ball> ballList = GetBallList(gameInfo.Currency);

                var ballResult = GetVirtualGameResult(ballList, gameInfo);

                if (ballResult.BallId != 0)
                {
                    vm.Result = ballResult.BallNumber;
                    vm.Message = (ballResult.BallNumber < 100 ? "恭喜獲得彩色探吉球" + ballResult.BallNumber + "號" : "恭喜獲得橘色探吉球" + (ballResult.BallNumber - 100) + "號");

                    ProfileServant.AscBallPocket(account, ballResult.BallId);  //將球放入背包
                    UpdateBallValue(ballResult);

                }
                MemberServant service = new MemberServant();
                var member = service.GetMemeberbyAccount(account);

                UpdateTaskStatus(vm);

                BallPocketLogDataAccess.Add(new BallPocketLog { MemberId = member.MemberId, BallNumber = ballResult.BallNumber, IncreaseAmount = 1, TaskId = vm.TaskId, CreateDateTime = DateTime.UtcNow });

                DscGiftPocket(account, gameInfo.Currency);  //減少次數


                //if (member.CumNum % 5 == 0)   //每玩5次產生一組樂透
                //    CommTaskServant.CreateLotteryBall(account);

                //PushService servant = new PushService();
                //servant.SendPushNotification(pushtoken, title, text, vmp);

                return Optional<VirtualGameResultViewModel>.Ok(vm);
            });
        }

        /// <summary>
        /// 數量球需扣除數量
        /// </summary>
        /// <param name="ballResult"></param>
        private void UpdateBallValue(VirtualGameBallWeightViewModel ballResult)
        {
            var ball = dataAccess.QueryByCondition(x => x.Id == ballResult.BallId).Single();
            if (ball.TypeId == 1)
                ball.VirtualValue -= 1;
            dataAccess.Update(ball);
        }

        public List<Ball> GetBallList(int currency)
        {
            List<Ball> ballList = dataAccess.QueryByCondition(x => x.VirtualValue > 0).ToList();

            if (currency != 3) //未使用晶幣，或彩球已被轉完，僅可轉機率球
                ballList = ballList.FindAll(x => x.TypeId == 2);

            return ballList;
        }

        public Optional<StartVirtualGameResultViewModel> StartVirtualGame(string taskId, int currency, string account)
        {
            StartVirtualGameResultViewModel vm = new StartVirtualGameResultViewModel() { TaskId = taskId, Currency = currency };
            var memberId = MemberDataAccess.QueryByCondition(x => x.Account == account).Single().MemberId;
            var pocketAmount = MemberPocketDataAccess.QueryByCondition(GetQueryCondition(memberId, currency));

            foreach (var pocket in pocketAmount)
            {
                vm.PocketAmount += pocket.Amount;
            }

            return Optional<StartVirtualGameResultViewModel>.Ok(vm);
        }

        private static System.Linq.Expressions.Expression<Func<MemberPocket, bool>> GetQueryCondition(long memberId, int currency)
        {
            var CoinPoint = (int)CurrencyType.CoinPoint;

            if (currency == CoinPoint)
                return x => x.MemberId == memberId && x.CurrencyId == CoinPoint;
            else
                return x => x.MemberId == memberId && x.CurrencyId != CoinPoint;
        }

        /// <summary>
        /// 更新CommTask狀態
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        private void UpdateTaskStatus(VirtualGameResultViewModel vm)
        {
            var commTask = CommTaskDataAccess.QueryByCondition(x => x.TaskId == vm.TaskId && x.Status == 0).SingleOrDefault();

            if (commTask != null)
            {
                commTask.Status = 1;
                commTask.Result = vm.Result.ToString();
                CommTaskDataAccess.Update(commTask);
                CommTaskLogDataAccess.Add(new CommTaskLog { LogId = DateTime.UtcNow.Ticks.ToString(), TaskId = vm.TaskId, Status = 1, CreateDateTime = DateTime.UtcNow });

            }
        }

        /// <summary>
        /// 減少次數
        /// </summary>
        /// <param name="account"></param>
        /// <param name="currency"></param>
        public void DscGiftPocket(string account, int currency)
        {
            var member = MemberDataAccess.QueryByCondition(x => x.Account == account).Single();

            var currencyPockets = MemberPocketDataAccess.QueryByCondition(GetQueryCondition(member.MemberId, currency));

            var currencyPocket = currencyPockets.FirstOrDefault(x => x.Amount > 0);

            if (currencyPocket != null)
            {
                var transaction = GetTransactionIdByCurrency(currencyPocket.CurrencyId);
                member.CumNum += 1;
                currencyPocket.Amount -= 1;
                currencyPocket.UpdateDateTime = DateTime.UtcNow;
                MemberDataAccess.Update(member);
                MemberPocketDataAccess.Update(currencyPocket);
                MemberPocketLogDataAccess.Add(new MemberPocketLog() { MemberId = currencyPocket.MemberId, PocketId = currencyPocket.PocketId, DecreaseAmount = 1, CreateDateTime = DateTime.UtcNow, TransactionId = transaction });
            }
        }

        /// <summary>
        /// 獲得遊戲結果
        /// </summary>
        /// <param name="ballList"></param>
        /// <param name="promoteProb"></param>
        /// <returns></returns>
        private VirtualGameBallWeightViewModel GetVirtualGameResult(List<Ball> ballList, VirtualGameApiViewModel gameInfo)
        {
            VirtualGameBallWeightViewModel vm = new VirtualGameBallWeightViewModel();

            //if (!IsWinning(gameInfo.PromoteProb)) //未中獎
            //    return vm;

            if (gameInfo.Status == true) //Status表示玩家是否夾中球
                vm = GetBallByBallWeight(ballList);  //得到球

            return vm;
        }

        private int GetBallType(bool isQuantity)
        {
            if (isQuantity == true)
                return 1;
            return 2;
        }

        /// <summary>
        /// 是否中獎（不中：60%，中獎：40%）
        /// </summary>
        /// <returns></returns>
        private bool IsWinning(bool promoteProb)
        {
            var probValue = 1f;

            if (promoteProb == true)  //機率提升
                probValue = 1.1f; //TODO 小遊戲：夾中球機率提升權重

            List<VirtualGameBallWeightViewModel> list = new List<VirtualGameBallWeightViewModel>();
            list.Add(new VirtualGameBallWeightViewModel { BallId = 0, BallNumber = 0, Weight = 60 }); //TODO 小遊戲：夾不中球權重
            list.Add(new VirtualGameBallWeightViewModel { BallId = 1, BallNumber = 1, Weight = (int)(40 * probValue) }); //TODO 小遊戲：夾中球權重
            List<VirtualGameBallWeightViewModel> newList = RandomHelper.GetRandomList<VirtualGameBallWeightViewModel>(list, 1);

            if (newList.Single().BallId == 1)
                return true;

            return false;
        }

        /// <summary>
        /// 是否中彩球（不中：96.5%，中獎：3.5%）
        /// </summary>
        /// <returns></returns>
        private bool IsQuantity()
        {
            List<VirtualGameBallWeightViewModel> list = new List<VirtualGameBallWeightViewModel>();
            list.Add(new VirtualGameBallWeightViewModel { BallId = 0, BallNumber = 0, Weight = 96.5f }); //TODO 小遊戲：沒中彩球權重
            list.Add(new VirtualGameBallWeightViewModel { BallId = 1, BallNumber = 1, Weight = 3.5f }); //TODO 小遊戲：中彩球權重
            List<VirtualGameBallWeightViewModel> newList = RandomHelper.GetRandomList<VirtualGameBallWeightViewModel>(list, 1);

            if (newList.Single().BallId == 1)
                return true;

            return false;
        }

        /// <summary>
        /// 根據權重給予球號
        /// </summary>
        /// <returns></returns>
        private VirtualGameBallWeightViewModel GetBallByBallWeight(List<Ball> ballList)
        {
            //初始化模擬權重數據
            List<VirtualGameBallWeightViewModel> list = new List<VirtualGameBallWeightViewModel>();

            list = GetProbabilityBallWeightList(ballList);

            var hasQuantity = ballList.FindAll(x => x.TypeId == 1).Count();
            if (hasQuantity != 0) //可以轉彩球
            {
                var BallType = GetBallType(IsQuantity()); //是否可得彩球
                ballList = ballList.FindAll(x => x.TypeId == BallType); //機率
                list = (BallType == 1 ? GetQuantityBallWeightList(ballList) : GetProbabilityBallWeightList(ballList));
            }

            //根據權重隨機取指定記錄條數
            List<VirtualGameBallWeightViewModel> newList = RandomHelper.GetRandomList<VirtualGameBallWeightViewModel>(list, 1);

            return newList.Single();
        }

        private List<VirtualGameBallWeightViewModel> GetProbabilityBallWeightList(List<Ball> ballList)
        {
            List<VirtualGameBallWeightViewModel> list = new List<VirtualGameBallWeightViewModel>();
            foreach (var ball in ballList)
            {
                list.Add(new VirtualGameBallWeightViewModel { BallId = ball.Id, BallNumber = ball.BallNumber, Weight = ball.VirtualValue });
            }
            return list;
        }

        private List<VirtualGameBallWeightViewModel> GetQuantityBallWeightList(List<Ball> ballList)
        {
            List<VirtualGameBallWeightViewModel> list = new List<VirtualGameBallWeightViewModel>();
            foreach (var ball in ballList)
            {
                list.Add(new VirtualGameBallWeightViewModel { BallId = ball.Id, BallNumber = ball.BallNumber, Weight = 10 });  //TODO 小遊戲：彩球權重
            }
            return list;
        }

        private int GetTransactionIdByCurrency(int currency)
        {
            var transactionId = 0;

            if (currency == (int)CurrencyType.SystemPoint)
                transactionId = (int)TransactionType.VirtualGameSystem;
            if (currency == (int)CurrencyType.PurchasePoint)
                transactionId = (int)TransactionType.VirtualGamePurchase;
            if (currency == (int)CurrencyType.CoinPoint)
                transactionId = (int)TransactionType.VirtualGameCoin;
            if (currency == (int)CurrencyType.StorePoint)
            {
                transactionId = (int)TransactionType.VirtualGameStorePoint;
            }
            return transactionId;
        }

        public bool CheckFourStarBall(List<int> Balls)
        {
            var ActiveFourStar = fourStarSubjectDataAccess.QueryByCondition(x => x.Active == true).ToArray();
            List<int> fourstar = new List<int>();
            foreach (var item in ActiveFourStar)
            {
                string[] dbBallStringArray = item.Value.Split(',');
                int[] dbBallIntArray = Array.ConvertAll(dbBallStringArray, x => Int32.Parse(x));
                foreach (var ball in dbBallIntArray)
                {
                    fourstar.Add(ball);
                }
            }
            return Balls.Any(x => fourstar.Contains(x));
        }

        public bool CheckBingoBall(List<int> Balls)
        {
            BingoSubject bingoSubject = bingoSujectDataAccess.QueryByCondition(x => x.Active == true).OrderByDescending(x => x.CreateDateTime).FirstOrDefault();
            string[] dbBall = bingoSubject.Value.Split(',');
            int[] bingo = Array.ConvertAll(dbBall, x => Int32.Parse(x));

            return Balls.Any(x => bingo.Contains(x));

        }

        public class SlotResult
        {
            public char[] BarResult { get; set; }
            public string Ticket { get; set; }
        }
        public class DemoObject : NewRandomObject
        {
            public char Object { get; set; }
        }

        public SlotResult SlotGame2()
        {
            SlotResult pack = new SlotResult();
            char[] result = new char[5];

            var balls = new List<char>
            {
                '1','2','3','4','5','6','7','8'
            };

            balls = RandomHelper.RandomSortList(balls);

            var line1case = new List<DemoObject>
            {
                new DemoObject{ Object = 'N', Weight = 100},
                new DemoObject{ Object = 'B', Weight = balls.Count},
                new DemoObject{ Object = 'C', Weight = 7},
                new DemoObject{ Object = 'D', Weight = 6}
            };

            var line2case = new List<DemoObject>
            {
                new DemoObject{ Object = 'N', Weight = 100},
                new DemoObject{ Object = 'B', Weight = balls.Count},
                new DemoObject{ Object = 'C', Weight = 7},
                new DemoObject{ Object = 'D', Weight = 6}
            };

            var line3case = new List<DemoObject>
            {
                new DemoObject{ Object = 'N', Weight = 100},
                new DemoObject{ Object = 'B', Weight = balls.Count},
                new DemoObject{ Object = 'C', Weight = 7},
                new DemoObject{ Object = 'D', Weight = 6}
            };

            var line4case = new List<DemoObject>
            {
                new DemoObject{ Object = 'N', Weight = 100},
                new DemoObject{ Object = 'B', Weight = balls.Count},
                new DemoObject{ Object = 'C', Weight = 7},
                new DemoObject{ Object = 'D', Weight = 6}
            };

            var line5case = new List<DemoObject>
            {
                new DemoObject{ Object = 'N', Weight = 100},
                new DemoObject{ Object = 'B', Weight = balls.Count},
                new DemoObject{ Object = 'C', Weight = 7},
                new DemoObject{ Object = 'D', Weight = 6}
            };

            int line3 = 0, line4 = 0, line5 = 0, nline = 0;
            int resultb = 0, resultc = 0, resultd = 0, resultn = 0;
            int times = 10000;
            int outer = 10000;
            for(int turn = 0; turn < outer; turn++)
            {
                for (int loop = 0; loop < times; loop++)
                {
                    result[0] = RandomHelper.GetRandomObject<DemoObject>(line1case).Object;
                    result[1] = RandomHelper.GetRandomObject<DemoObject>(line2case).Object;
                    result[2] = RandomHelper.GetRandomObject<DemoObject>(line3case).Object;
                    result[3] = RandomHelper.GetRandomObject<DemoObject>(line3case).Object;
                    result[4] = RandomHelper.GetRandomObject<DemoObject>(line4case).Object;

                    char tempr = 'N';
                    int tempamount = 1;

                    for (int i = 0; i < result.Length; i++)
                    {
                        if (tempr == result[i])
                        {
                            tempamount++;
                        }
                        else
                        {
                            if (tempamount < 3)
                            {
                                tempr = result[i];
                                tempamount = 1;
                            }
                            else
                            {
                                break;
                            }
                        }
                    }

                    if (tempamount > 2)
                    {
                        switch (tempamount)
                        {
                            case 3:
                                line3++;
                                break;

                            case 4:
                                line4++;
                                break;

                            case 5:
                                line5++;
                                break;

                            default:
                                break;
                        }

                        switch (tempr)
                        {
                            case 'B':
                                resultb++;
                                break;

                            case 'C':
                                resultc++;
                                break;

                            case 'D':
                                resultd++;
                                break;

                            default:
                                break;
                        }
                    }
                    else
                    {
                        nline++;
                        resultn++;
                    }
                }
            }
            


            pack.Ticket = string.Format("三連線 : {0}, 四連線 : {1}, 五連線 : {2}, 無連線 : {3} \n 球 : {4}, 晶幣 : {5}, 次數 : {6}", line3/(times*outer), line4/(times * outer), line5/(times * outer), nline/(times * outer), resultb/(times * outer), resultc/ (times * outer), resultd/ (times * outer));

            //for (int i = 0; i < result.Length; i++)
            //{
            //    if (result[i] == 'B')
            //    {
            //        result[i] = balls[i];
            //    }
            //}

            //pack.BarResult = result;
            //pack.Ticket = tempamount > 2  && tempr != 'N' ? tempamount + "連線 : " + tempr : "無獲獎";
            //pack.Ticket =  tempamount + "連線 : " + tempr;

            return pack;
        }

        public char[] SlotGame()
        {
            char[] result = new char[5];
            var linecase = new List<DemoObject>
            {
                new DemoObject {Object = 'N', Weight = 6},
                new DemoObject {Object = '3', Weight = 6},
                new DemoObject {Object = '4', Weight = 3},
                new DemoObject {Object = '5', Weight = 1}
            };

            var supplycase = new List<DemoObject>
            {
                new DemoObject {Object = 'D', Weight = 10},
                new DemoObject {Object = 'C', Weight = 20},
                new DemoObject {Object = 'B', Weight = 30}
            };

            var balls = new List<char>
            {
                '1','2','3','4','5','6','7','8'
            };

            balls = RandomHelper.RandomSortList(balls);

            var lineresult = RandomHelper.GetRandomObject<DemoObject>(linecase);

            if (lineresult.Object != 'N')
            {
                var supplyresult = RandomHelper.GetRandomObject<DemoObject>(supplycase);

                switch (supplyresult.Object)
                {
                    case 'B':
                        result = setResult(lineresult.Object, balls[0], balls[1], balls[2], balls[3], balls[4]);
                        break;

                    case 'C':
                        result = setResult(lineresult.Object, 'C', 'C', 'C', 'C', 'C');
                        break;

                    case 'D':
                        result = setResult(lineresult.Object, 'D', 'D', 'D', 'D', 'D');
                        break;

                    default:
                        result = new char[5] { 'N', 'N', 'N', 'N', 'N' };
                        break;
                }
            }
            else
            {
                result = new char[5] { 'N', 'N', 'N', 'N', 'N' };
            }

            return result;
        }

        private char[] setResult(char randomresult, char itemA, char itemB, char itemC, char itemD, char itemE)
        {
            switch (randomresult)
            {
                case '3':
                    switch (RandomHelper.GetRandomNumber(3))
                    {
                        case 0:
                            return new char[5] { itemA, itemB, itemC, 'N', 'N' };

                        case 1:
                            return new char[5] { 'N', itemA, itemB, itemC, 'N' };
                            
                        case 2:
                            return new char[5] { 'N', 'N', itemA, itemB, itemC };
                            
                        default:
                            return new char[5] { 'N', 'N', itemA, itemB, itemC };
                            
                    }
                    

                case '4':
                    switch (RandomHelper.GetRandomNumber(2))
                    {
                        case 0:
                            return new char[5] { itemA, itemB, itemC, itemD, 'N' };
                            
                        case 1:
                            return new char[5] { 'N', itemA, itemB, itemC, itemD };
                            
                        default:
                            return new char[5] { 'N', itemA, itemB, itemC, itemD };
                            
                    }
                    

                case '5':
                    return new char[5] { itemA, itemB, itemC, itemD, itemE };
                   

                default:
                    return new char[5] { 'N', 'N', 'N', 'N', 'N' };
                    
            }
        }
        public void Dispose()
        {
            if (dataAccess != null)
            {
                dataAccess.Dispose();
            }
        }
    }


    public class RandomHelper
    {
        /// <summary>
        /// 算法：
        /// 1.每個廣告項權重+1命名為w，防止為0情況。
        /// 2.計算出總權重n。
        /// 3.每個廣告項權重w加上從0到(n-1)的一個隨機數（即總權重以內的隨機數），得到新的權重排序值s。
        /// 4.根據得到新的權重排序值s進行排序，取前面s最大幾個。
        /// </summary>
        /// <param name="list">原始列表</param>
        /// <param name="count">隨機抽取條數</param>
        /// <returns></returns>
        public static List<T> GetRandomList<T>(List<T> list, int count) where T : RandomObject
        {
            if (list == null || list.Count <= count || count <= 0)
            {
                return list;
            }
            //計算權重總和
            float totalWeights = 0;
            for (int i = 0; i < list.Count; i++)
            {
                totalWeights += list[i].Weight + 1;  //權重+1，防止為0情況。
            }
            //隨機賦值權重
            Random ran = new Random(GetRandomSeed());  //GetRandomSeed()隨機種子，防止快速頻繁調用導致隨機一樣的問題
            List<KeyValuePair<int, int>> wlist = new List<KeyValuePair<int, int>>();    //第一個int為list下標索引、第一個int為權重排序值
            for (int i = 0; i < list.Count; i++)
            {
                int w = (int)((list[i].Weight + 1) + ran.Next(0, (int)totalWeights));   // （權重+1） + 從0到（總權重-1）的隨機數
                wlist.Add(new KeyValuePair<int, int>(i, w));
            }
            //排序
            wlist.Sort(
              delegate (KeyValuePair<int, int> kvp1, KeyValuePair<int, int> kvp2)
              {
                  return kvp2.Value - kvp1.Value;
              });
            //根據實際情況取排在最前面的幾個
            List<T> newList = new List<T>();
            for (int i = 0; i < count; i++)
            {
                T entiy = list[wlist[i].Key];
                newList.Add(entiy);
            }
            //隨機法則
            return newList;
        }

        public static T GetRandomObject<T>(List<T> list) where T : NewRandomObject
        {
            if (list == null)
            {
                return null;
            }

            T result = null;

            //計算權重總和
            int totalWeights = 0;
            for (int i = 0; i < list.Count; i++)
            {
                totalWeights += list[i].Weight;
            }

            Random rdm = new Random(GetRandomSeed());
            var number = rdm.Next(1, totalWeights);
            var rateSum = 0;
            list.ForEach(r =>
            {
                if (result != null)
                {
                    return;
                }
                if (number > rateSum && number <= (rateSum + r.Weight))
                {
                    result = r;
                }
                rateSum += r.Weight;
            });

            return result;
        }

        public static bool GetYesORNo(int weight)
        {
            Random rdm = new Random(GetRandomSeed());
            var number = rdm.Next(1, 100);

            return weight >= number;

        }

        public static int GetRandomNumber(int Amount)
        {
            Random random = new System.Random(GetRandomSeed());
            return random.Next(Amount);
        }

        //隨機打亂
        public static List<T> RandomSortList<T>(List<T> ListT)
        {

            System.Random random = new System.Random(GetRandomSeed());
            List<T> newList = new List<T>();
            foreach (T item in ListT)
            {
                newList.Insert(random.Next(newList.Count), item);
            }
            return newList;
        }
        /// <summary>
        /// 隨機種子值
        /// </summary>
        /// <returns></returns>
        private static int GetRandomSeed()
        {
            byte[] bytes = new byte[4];
            System.Security.Cryptography.RNGCryptoServiceProvider rng = new System.Security.Cryptography.RNGCryptoServiceProvider();
            rng.GetBytes(bytes);
            return BitConverter.ToInt32(bytes, 0);
        }

    }

    /// <summary>
    /// 權重對象
    /// </summary>
    public class RandomObject
    {
        /// <summary>
        /// 權重
        /// </summary>
        public float Weight { set; get; }
    }

    public class NewRandomObject
    {
        public int Weight { get; set; }
    }
}
