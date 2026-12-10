using System;
using System.Linq;
using System.Collections.Generic;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness.ViewModel;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.ClawApp.Business.ViewModels;
using Cocoma.Member.Entities;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Binodata.Web.Common.Interface;
using System.Web.Configuration;
using Binodata.IoT.Library.Helper;
using Binodata.IoT.Library.Utility;
using NLog;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using static Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness.ViewModel.DetailsViewModel;
using System.Data.Entity;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.BingoBunsiness;
using Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.APPVersionBusiness.ViewModels;

namespace Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness
{
    public class ProfileServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        //private static readonly long CurrencyId = new CurrencyType().GiftPoint;
        private GenericDataAccess<Member.Entities.Member> dataAccess = null;
        private GenericDataAccess<ExchangeRecord> exchangeRecordDataAccess = null;
        private GenericDataAccess<MemberMarkStatus> memberMarkStatusDataAccess = null;
        private GenericDataAccess<MemberMessage> memberMessageDataAccess = null;
        private GenericDataAccess<ActivityPrizeTitle> activityPrizeTitleDataAccess = null;
        private GenericDataAccess<BingoSubject> bingoSujectDataAccess = null;
        private GenericDataAccess<FourStarSubject> fourStarSubjectDataAccess = null;
        private GenericDataAccess<VIPDepositTask> vipDepositTaskDataAccess = null;
        private GenericDataAccess<VIPPackInfo> vipPackInfoDataAccess = null;
        private GenericDataAccess<MemberPocket> memberPocketDataAccess = null;
        private GenericDataAccess<MemberPocketLog> memberPocketLogDataAccess = null;
        private GenericDataAccess<PurchaseBallPocketUpper> purchaseBallPocketUpperDataAccess = null;
        private GenericDataAccess<DepositTask> depositTaskDataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        private static string timeZone = null;
        private COCOMA_MEMBER_DBEntities memberContext;

        public ProfileServant()
        {
            InitDataAccess();
        }
        public ProfileServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<Member.Entities.Member>(unitofWork);
            exchangeRecordDataAccess = new GenericDataAccess<ExchangeRecord>(unitofWork);
            memberMarkStatusDataAccess = new GenericDataAccess<MemberMarkStatus>(unitofWork);
            memberMessageDataAccess = new GenericDataAccess<MemberMessage>(unitofWork);
            activityPrizeTitleDataAccess = new GenericDataAccess<ActivityPrizeTitle>(unitofWork);
            bingoSujectDataAccess = new GenericDataAccess<BingoSubject>(unitofWork);
            fourStarSubjectDataAccess = new GenericDataAccess<FourStarSubject>(unitofWork);
            vipDepositTaskDataAccess = new GenericDataAccess<VIPDepositTask>(unitofWork);
            vipPackInfoDataAccess = new GenericDataAccess<VIPPackInfo>(unitofWork);
            memberPocketDataAccess = new GenericDataAccess<MemberPocket>(unitofWork);
            memberPocketLogDataAccess = new GenericDataAccess<MemberPocketLog>(unitofWork);
            purchaseBallPocketUpperDataAccess = new GenericDataAccess<PurchaseBallPocketUpper>(unitofWork);
            depositTaskDataAccess = new GenericDataAccess<DepositTask>(unitofWork);
            memberContext = new COCOMA_MEMBER_DBEntities();
        }



        public Optional<List<IndexViewModel>> Index()
        {
            return logger.Transaction(() =>
            {
                IQueryable<Member.Entities.Member> query = dataAccess.QueryByCondition(x => true).OrderByDescending(x => x.UpdateDateTime);

                List<IndexViewModel> vm = new List<IndexViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<Member.Entities.Member, IndexViewModel>(query, (dbm, vms) =>
                    {
                        vms.MemberId = dbm.MemberId;
                        vms.MemberGuid = dbm.MemberGuid.Value;
                        vms.Account = dbm.Account;
                        vms.Name = dbm.Name;
                        vms.Gender = dbm.Gender == 1 ? "男" : "女";
                        vms.BirthDay = dbm.BirthDay;
                        vms.SystemPoint = dbm.MemberPocket.FirstOrDefault(e => e.CurrencyId == (int)CurrencyType.SystemPoint).Amount;
                        vms.PurchasePoint = dbm.MemberPocket.FirstOrDefault(e => e.CurrencyId == (int)CurrencyType.PurchasePoint).Amount;
                        vms.CoinPoint = dbm.MemberPocket.FirstOrDefault(e => e.CurrencyId == (int)CurrencyType.CoinPoint).Amount;
                        //vms.Lvl = GetLvlByCumNum(dbm..CumNum).Lvl;
                        //vms.BallUpper = GetLvlByCumNum(dbm.CumNum).BallUpper;
                        vms.CumNum = dbm.CumNum;
                        vms.Status = dbm.Status.Value;
                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone);
                        if (dbm.UpdateDateTime != null)
                        {
                            vms.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.UpdateDateTime.Value, timeZone);
                        }
                    });
                }
                return Optional<List<IndexViewModel>>.Ok(vm);
            });
        }

        public Optional<List<IndexViewModel>> Search(SearchViewModel svm)
        {
            return logger.Transaction(() =>
            {
                List<IndexViewModel> vm = new List<IndexViewModel>();
                var query = dataAccess.QueryByCondition(x => true).OrderBy(x => x.CreateDateTime);
                IQueryable<Member.Entities.Member> data = query;
                if (!String.IsNullOrEmpty(svm.Inf))
                {
                    data = query.Where(x => x.Account.Contains(svm.Inf) ||
                    x.Name.Contains(svm.Inf) ||
                    x.NickName.Contains(svm.Inf));
                }
                else if (svm.MemberId != null)
                {
                    data = query.Where(x => x.MemberId == svm.MemberId);
                }

                if (data != null)
                {
                    vm = AutoMapperInstance.ConvertList<Member.Entities.Member, IndexViewModel>(data, (dbm, vms) =>
                    {
                        vms.SystemPoint = dbm.MemberPocket.Where(x => x.CurrencyId == (int)CurrencyType.SystemPoint).FirstOrDefault().Amount;
                        vms.CoinPoint = dbm.MemberPocket.Where(x => x.CurrencyId == (int)CurrencyType.CoinPoint).FirstOrDefault().Amount;
                        vms.PurchasePoint = dbm.MemberPocket.FirstOrDefault(x => x.CurrencyId == (int)CurrencyType.StorePoint) == null ? 0 : dbm.MemberPocket.FirstOrDefault(x => x.CurrencyId == (int)CurrencyType.StorePoint).Amount;
                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone);
                        if (dbm.UpdateDateTime != null)
                        {
                            vms.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.UpdateDateTime.Value, timeZone);
                        }
                    });
                }
                return Optional<List<IndexViewModel>>.Ok(vm);
            });
        }

        public Optional<DetailsViewModel> Details(Guid guid)
        {
            return logger.Transaction(() =>
            {
                Member.Entities.Member member = dataAccess.QueryByCondition(x => x.MemberGuid == guid).Single();

                var vm = AutoMapperInstance.ConvertModel<Member.Entities.Member, DetailsViewModel>(member);

                vm.Gender = member.Gender == 1 ? "男" : "女";
                vm.SystemPoint = member.MemberPocket.FirstOrDefault(e => e.CurrencyId == (int)CurrencyType.SystemPoint).Amount;
                vm.PurchasePoint = member.MemberPocket.FirstOrDefault(e => e.CurrencyId == (int)CurrencyType.StorePoint)?.Amount;
                vm.CoinPoint = member.MemberPocket.FirstOrDefault(e => e.CurrencyId == (int)CurrencyType.CoinPoint).Amount;
                vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(member.CreateDateTime, timeZone);
                vm.ExchangeRecordList = GetExchangeRecordList(vm.Account);
                vm.MarkStatusName = member.MemberMarkDetail != null ? member.MemberMarkDetail.MemberMarkStatus.StatusName : "正常";
                vm.MarkMemo = member.MemberMarkDetail != null ? member.MemberMarkDetail.Memo : null;

                if (member.UpdateDateTime != null)
                {
                    vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(member.UpdateDateTime.Value, timeZone);
                }
                return Optional<DetailsViewModel>.Ok(vm);
            });
        }

        public List<ExchangeRecords> GetExchangeRecordList(string account)
        {
            var result = exchangeRecordDataAccess.QueryByCondition(x => x.Account == account).ToList();
            var vm = AutoMapperInstance.ConvertModel<List<ExchangeRecord>, List<ExchangeRecords>>(result);
            return vm;
        }

        public EditViewModel Edit(Guid guid)
        {
            Dictionary<int, string> result = new Dictionary<int, string>();
            var query = memberMarkStatusDataAccess.QueryByCondition(x => true).ToList();
            query.ForEach(x => result.Add(x.Id, x.StatusName));
            return MemberRecord.First<EditViewModel>(m => m.MemberGuid == guid, (entity, vm) =>
            {
                vm.Birthday = entity.BirthDay.HasValue ? entity.BirthDay.Value.ToString("yyyy/MM/dd") : null;
                vm.Deposit = entity.MemberPocket.FirstOrDefault(e => e.CurrencyId == (int)CurrencyType.PurchasePoint).Amount;
                vm.MarkStatus = entity.MemberMarkDetail != null ? entity.MemberMarkDetail.Status : 0;
                vm.MarkMemo = entity.MemberMarkDetail?.Memo;
                vm.MarkStatusList = result;

            });
        }

        public List<ActivityListViewModel> ActiveList(int days)
        {
            DateTime date = DateTime.Today.AddDays(-days);
            List<ActivityListViewModel> vm = new List<ActivityListViewModel>();
            vm = memberContext.Member.Where(x => true)
                .GroupJoin(memberContext.BallPocketLog.Where(x => x.CreateDateTime > date), m => m.MemberId, b => b.MemberId,
                (m, b) => new { member = m, BallPocketLogCount = b.Count() })

                .GroupJoin(memberContext.CoinGameLog.Where(x => x.CreateDateTime > date), m => m.member.Account, c => c.Account,
                (m, c) => new { m.member, m.BallPocketLogCount, CoinGameLogCount = c.Count() })

                .GroupJoin(memberContext.DailyFreeDeposit.Where(x => x.CreateDateTime > date), m => m.member.MemberPocket.Where(x => x.CurrencyId == (int)CurrencyType.SystemPoint).FirstOrDefault().PocketId, d => d.PocketId,
                (m, d) => new { m.member, m.BallPocketLogCount, m.CoinGameLogCount, DailyFreeDepositCount = d.Count() })

                .GroupJoin(memberContext.DepositTask.Where(x => x.CreateDateTime > date), m => m.member.Account, d => d.MemberAccount,
                (m, d) => new { m.member, m.BallPocketLogCount, m.CoinGameLogCount, m.DailyFreeDepositCount, DepositTaskCount = d.Count() })

                .GroupJoin(memberContext.MascotInteractLog.Where(x => x.CreatedDate > date), m => m.member.MemberId, i => i.MemberId,
                (m, i) => new { m.member, m.BallPocketLogCount, m.CoinGameLogCount, m.DailyFreeDepositCount, m.DepositTaskCount, MascotInteractLogCount = i.Count() })

                .GroupJoin(memberContext.MascotProductLog.Where(x => x.CreatedDate > date), m => m.member.MemberId, p => p.MemberId,
                (m, p) => new { m.member, m.BallPocketLogCount, m.CoinGameLogCount, m.DailyFreeDepositCount, m.DepositTaskCount, m.MascotInteractLogCount, MascotProductLogCount = p.Count() })

                .GroupJoin(memberContext.RecycleRecordLog.Where(x => x.CreateDateTime > date), m => m.member.Account, r => r.Account,
                (m, r) => new { m.member, m.BallPocketLogCount, m.CoinGameLogCount, m.DailyFreeDepositCount, m.DepositTaskCount, m.MascotInteractLogCount, m.MascotProductLogCount, RecycleRecordLogCount = r.Count() })

                .GroupJoin(memberContext.VIPDepositTask.Where(x => x.CreateDateTime > date && x.Status), m => m.member.Account, v => v.Account,
                (m, v) => new { m.member, m.BallPocketLogCount, m.CoinGameLogCount, m.DailyFreeDepositCount, m.DepositTaskCount, m.MascotInteractLogCount, m.MascotProductLogCount, m.RecycleRecordLogCount, VIPDepositTaskCount = v.Count() })

                .GroupJoin(memberContext.View_PrizeRecord.Where(x => x.CreateDateTime > date), m => m.member.Account, v => v.Account,
                (m, v) => new { m.member, m.BallPocketLogCount, m.CoinGameLogCount, m.DailyFreeDepositCount, m.DepositTaskCount, m.MascotInteractLogCount, m.MascotProductLogCount, m.RecycleRecordLogCount, m.VIPDepositTaskCount, View_PrizeRecordCount = v.Count() })

                .AsNoTracking().Select(x => new ActivityListViewModel
                {
                    Account = x.member.Account,
                    Name = x.member.Name,
                    BallPocketLogCount = x.BallPocketLogCount,
                    CoinGameLogCount = x.CoinGameLogCount,
                    DailyFreeDepositCount = x.DailyFreeDepositCount,
                    DepositTaskCount = x.DepositTaskCount,
                    MascotInteractLogCount = x.MascotInteractLogCount,
                    MascotProductLogCount = x.MascotProductLogCount,
                    RecycleRecordLogCount = x.RecycleRecordLogCount,
                    VIPDepositTaskCount = x.VIPDepositTaskCount,
                    View_PrizeRecordCount = x.View_PrizeRecordCount,
                    ActiveCount = x.BallPocketLogCount + (x.CoinGameLogCount * 3) + x.DailyFreeDepositCount +
                        x.DepositTaskCount + (x.MascotInteractLogCount * 2) + (x.RecycleRecordLogCount * 3) + (x.VIPDepositTaskCount * 2) +
                        (x.View_PrizeRecordCount * 4)
                }).OrderByDescending(x => x.ActiveCount).Take(100).ToList();
            return vm;

        }

        public List<MemberLogViewModel> MemberLog(string account)
        {
            List<MemberLogViewModel> vm = new List<MemberLogViewModel>();
            var member = dataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault();

            var balllog = member.BallPocketLog.Select(x => new MemberLogViewModel
            {
                Memo = x.IncreaseAmount != null ? "增加探吉球" + x.IncreaseAmount + "顆" : "刪除探吉球" + x.DecreaseAmount + "顆",
                DateTime = x.CreateDateTime
            });

            var coingamelog = memberContext.CoinGameLog.Where(x => x.Account == member.Account).Select(x => new MemberLogViewModel
            {
                Memo = "剩餘" + x.CoinPacket + "顆晶幣" + ((bool)x.IsBig ? "轉出" + x.PrizeName : ""),
                DateTime = (DateTime)x.CreateDateTime
            });

            var drawcardlog = memberContext.CommTask.Where(x => x.MemberAccount == account && x.Status == 1)
                .GroupBy(x => x.CreateDateTime)
                .Select(x => new MemberLogViewModel
                {
                    Memo = "抽卡" + x.Count() + "張",
                    DateTime = x.Key
                });

            var freepacklog = member.MemberPocket.FirstOrDefault(x => x.CurrencyId == (int)CurrencyType.SystemPoint).DailyFreeDeposit
                .Select(x => new MemberLogViewModel
                {
                    Memo = "點擊免費禮包",
                    DateTime = x.CreateDateTime
                });

            var mascotlog = memberContext.MascotInteractLog.Where(x => x.MemberAccount == member.Account).Select(x => new MemberLogViewModel
            {
                Memo = "餵食小怪獸",
                DateTime = x.CreatedDate
            });

            var scanlog = memberContext.ScanQRCodeErrorLog.Where(x => x.Account == member.Account).Select(x => new MemberLogViewModel
            {
                Memo = x.Text ?? "成功掃CODE",
                DateTime = x.CreateDateTime,
            });

            var recordlog = memberContext.View_PrizeRecord.Where(x => x.Account == member.Account).Select(x => new MemberLogViewModel
            {
                Memo = "獲得禮物 : " + x.Name,
                DateTime = x.CreateDateTime
            });

            vm = balllog.Concat(coingamelog).Concat(drawcardlog).Concat(freepacklog).Concat(mascotlog).Concat(scanlog).Concat(recordlog)
                .OrderByDescending(x => x.DateTime).ToList();

            return vm;

        }

        public static void Create(string account)
        {
            if (IsExist(account))
                return;

            var vo = new CreateMemberViewModel(account);
            MemberRecord.Create(vo, entity =>
           {
               var PurchaseInit = GeneralConstType.GetIniTableAmount(IniTableMemo.MemberPurchaseAmountInit);
               var SystemInit = GeneralConstType.GetIniTableAmount(IniTableMemo.MemberSystemAmountInit);
               var CoinInit = GeneralConstType.GetIniTableAmount(IniTableMemo.MemberCoinAmountInit);

               entity.MemberPocket.Add(new MemberPocket { CurrencyId = (int)CurrencyType.SystemPoint, Amount = SystemInit, CreateDateTime = vo.CreateDateTime, UpdateDateTime = vo.CreateDateTime });
               entity.MemberPocket.Add(new MemberPocket { CurrencyId = (int)CurrencyType.PurchasePoint, Amount = PurchaseInit, CreateDateTime = vo.CreateDateTime, UpdateDateTime = vo.CreateDateTime });
               entity.MemberPocket.Add(new MemberPocket { CurrencyId = (int)CurrencyType.CoinPoint, Amount = CoinInit, CreateDateTime = vo.CreateDateTime, UpdateDateTime = vo.CreateDateTime });
               entity.MemberMarkDetail = new MemberMarkDetail { Status = 0 };
           });
        }

        public void Update(Guid MemberGuid, UpdateViewModel vm)
        {
            string[] profileArray = new string[4];
            profileArray[0] = Convert.ToString(vm.Gender);
            profileArray[1] = vm.Name;
            profileArray[3] = vm.Birthday;

            MemberRecord.UpdateFirst(m => m.MemberGuid == MemberGuid, vm, entity =>
            {
                entity.MemberPocket.FirstOrDefault(m => m.CurrencyId == (int)CurrencyType.PurchasePoint).Amount = vm.Deposit;
                entity.MemberPocket.FirstOrDefault(m => m.CurrencyId == (int)CurrencyType.PurchasePoint).UpdateDateTime = DateTime.UtcNow;

                if (string.IsNullOrEmpty(vm.Birthday) == false)
                    entity.BirthDay = DateTime.ParseExact(vm.Birthday, "yyyy/MM/dd", null);


                if (entity.MemberMarkDetail == null)

                    entity.MemberMarkDetail = new MemberMarkDetail
                    {
                        MemberId = entity.MemberId,
                        Status = vm.MarkStatus,
                        Memo = vm.MarkMemo
                    };
                else
                {
                    entity.MemberMarkDetail.Status = vm.MarkStatus;
                    entity.MemberMarkDetail.Memo = vm.MarkMemo;
                }


            });
        }

        public static void DscGiftPocket(string account)
        {
            int currencyType = (int)CurrencyType.SystemPoint;
            int transactionType = (int)TransactionType.GameSystm;
            var member = MemberRecord.First<MemberPocketList>(m => m.Account == account, (entity, vm) =>
            {
                vm.List = entity.MemberPocket.ToList();
            });

            if (member.List.Any(m => m.Amount > 0) == false)
            {
                throw new Exception("The amount is not enough ");
            }
            else
            {
                int[] intArray = new int[] { 1, 2, 4 };
                var pointData = member.List.OrderBy(x => x.CurrencyId).Where(x => intArray.Contains(x.CurrencyId) && x.Amount > 0).FirstOrDefault();
                if (pointData != null)
                {
                    switch (pointData.CurrencyId)
                    {
                        case 1:
                            currencyType = (int)CurrencyType.SystemPoint;
                            transactionType = (int)TransactionType.GameSystm;
                            break;
                        case 2:
                            currencyType = (int)CurrencyType.PurchasePoint;
                            transactionType = (int)TransactionType.GamePurchase;
                            break;
                        case 4:
                            currencyType = (int)CurrencyType.StorePoint;
                            transactionType = (int)TransactionType.VirtualGameStorePoint;
                            break;
                    }
                }

                //if (member.List.FirstOrDefault(e => e.CurrencyId == (int)CurrencyType.SystemPoint).Amount > 0)
                //{
                //    currencyType = (int)CurrencyType.SystemPoint;
                //    transactionType = (int)TransactionType.GameSystm;
                //}
                //else
                //{
                //    currencyType = (int)CurrencyType.PurchasePoint;
                //    transactionType = (int)TransactionType.GamePurchase;
                //}
            }

            MemberRecord.UpdateFirstEntity
                (
                    m => m.Account == account && m.MemberPocket.FirstOrDefault(e => e.CurrencyId == currencyType).Amount > 0,
                    entity =>
                    {
                        entity.CumNum += 1;
                        entity.MemberPocket.FirstOrDefault(m => m.CurrencyId == currencyType).Amount -= 1;
                        entity.MemberPocket.FirstOrDefault(m => m.CurrencyId == currencyType).UpdateDateTime = DateTime.UtcNow;
                        var memberPoc = entity.MemberPocket.FirstOrDefault(m => m.CurrencyId == currencyType);
                        entity.MemberPocketLog.Add(new MemberPocketLog { MemberId = memberPoc.MemberId, PocketId = memberPoc.PocketId, DecreaseAmount = 1, CreateDateTime = DateTime.UtcNow, TransactionId = transactionType });
                    }
                );
        }

        public static void AscBallPocket(string account, long ball_Id)
        {
            MemberRecord.UpdateFirstEntity(
                m => m.Account == account,
                entity =>
                {
                    if (entity.BallPocket.Any(m => m.Ball_Id == ball_Id) == false)
                        entity.BallPocket.Add(new BallPocket { Ball_Id = ball_Id, Amount = 0, CreateDateTime = DateTime.UtcNow, UpdateDateTime = DateTime.UtcNow });

                    entity.BallPocket.First(m => m.Ball_Id == ball_Id).Amount += 1;
                });
        }

        public static NewGetBallViewModel CostBallPocket(string account, int[] ball_Number)
        {
            int costballnum = 30;
            MemberRecord.UpdateFirstEntity(
                m => m.Account == account,

                entity =>
                {

                    foreach (var ball in ball_Number)
                    {
                        //檢核是否有此球種
                        if (BallRecord.Any(m => m.BallNumber == ball) == false)
                        {
                            throw new Exception(string.Format("The Ball({0}) Not Exist ... Must Register First Please", ball));
                        }

                        //檢核用戶是否有球且球數大於0
                        if (entity.BallPocket.Any(m => m.Ball.BallNumber == ball && m.Amount > 0) == false)
                        {
                            throw new Exception("Please Check Your Procket Again");
                        }
                        else
                        {

                            entity.BallPocket.First(m => m.Ball.BallNumber == ball && m.Amount > 0).Amount -= 1;
                            entity.BallPocketLog.Add(new BallPocketLog
                            {
                                MemberId = entity.MemberId,
                                BallNumber = ball,
                                DecreaseAmount = 1,
                                CreateDateTime = DateTime.UtcNow,
                                CoinCurrency = costballnum
                            });
                        }
                    }
                    var CoinType = (int)CurrencyType.CoinPoint;
                    if (entity.MemberMarkDetail == null)
                    {
                        entity.MemberMarkDetail = new MemberMarkDetail
                        {
                            MemberId = entity.MemberId,
                            Status = 0,
                            BallAcc = ball_Number.Length % costballnum
                        };
                        entity.MemberPocket.First(m => m.CurrencyId == CoinType).Amount += ball_Number.Length / costballnum;
                    }
                    else
                    {
                        var ballacc = entity.MemberMarkDetail.BallAcc + ball_Number.Length;
                        entity.MemberPocket.First(m => m.CurrencyId == CoinType).Amount += ballacc / costballnum;
                        entity.MemberMarkDetail.BallAcc = ballacc % costballnum;
                    }

                });
            return NewGetBall(account);
        }

        public GetProfileViewModel Get(string account, string os)
        {
            MemberRecord.UpdateFirstEntity(m => m.Account == account, entity =>
            {
                if (entity.MemberMarkDetail == null)
                    entity.MemberMarkDetail = new MemberMarkDetail { Status = 0 };
            });
            APPVersionsViewModel appversion = new APPVersionsViewModel();
            using (APPVersionServant servant = new APPVersionServant())
            {
                appversion = servant.GetVersion(os).Value;
            }

            return MemberRecord.First<GetProfileViewModel>(m => m.Account == account, (entity, vm) =>
            {
                int ballCount = 0;
                int totalDeposit = 0;
                int coinDeposit = 0;

                ballCount = entity.BallPocket.Sum(x => x.Amount);
                totalDeposit = entity.MemberPocket.Where(x => x.CurrencyId != 3).Sum(x => x.Amount);
                coinDeposit = entity.MemberPocket.Where(x => x.CurrencyId == 3).Sum(x => x.Amount);

                var memberLvlMap = GetLvlByCumNum(entity.CumNum);

                vm.Account = account;
                vm.Gender = entity.Gender;
                vm.Name = entity.Name ?? "";
                vm.TotalDeposit = totalDeposit;
                vm.BirthDay = entity.BirthDay.Regular();
                vm.CreateDateTime = entity.CreateDateTime.Regular();
                vm.UpdateDateTime = entity.UpdateDateTime.Regular();
                vm.Lvl = memberLvlMap.Lvl;
                vm.BallCount = ballCount;
                vm.NickName = entity.NickName ?? "";
                vm.Status = entity.Status;
                vm.photo = entity.Photo;
                vm.MessageCount = GetMessageCount(account);
                vm.ActivityPrizeGUID = GetActivityPrizeGUID();
                vm.CoinDeposit = coinDeposit;
                vm.NoDataAmount = NoDataCount(account);
                vm.ChattingUnRead = GetChattingCount(account);
                vm.HasGotDailyFreeDeposit = HasGotDailyFreeDeposit(account);
                vm.APPVersion = appversion;
                vm.TouchRemind = entity.MemberMarkDetail == null ?
                new TouchRemindViewModel
                {
                    DailyDrawRemind = true,
                    BallBagRemind = false,
                    PrizeBagRemind = false,
                    MonsterRemind = true,
                    FourStarRemind = false,
                    BingoRemind = false,
                    CoinRemind = false,
                    DepositRecordRemind = false
                }
                :
                new TouchRemindViewModel
                {
                    DailyDrawRemind = totalDeposit > 0,
                    BallBagRemind = entity.MemberMarkDetail.BallBagRemind,
                    PrizeBagRemind = entity.MemberMarkDetail.PrizeBagRemind || NoDataCount(account) > 0,
                    MonsterRemind = totalDeposit > 0 || ballCount > 0 || coinDeposit > 0,
                    FourStarRemind = entity.MemberMarkDetail.FourStarRemind || CheckFourStarLine(entity.BallPocket.Where(x => x.Amount > 0).Select(x => x.Ball.BallNumber).ToList()),
                    BingoRemind = entity.MemberMarkDetail.BingoRemind || CheckBingoLine(entity.BallPocket.Where(x => x.Amount > 0).Select(x => x.Ball.BallNumber).ToList()),
                    CoinRemind = coinDeposit > 0,
                    DepositRecordRemind = entity.MemberMarkDetail.DepositRecordRemind
                };
            });
        }

        public Optional<MemberLevelViewModel> GetMemberLevel(string account)
        {
            return logger.Transaction(() =>
            {
                MemberLevelViewModel vm = new MemberLevelViewModel();
                var member = dataAccess.QueryByCondition(x => x.Account == account).SingleOrDefault();

                if (member != null)
                {
                    vm.Lvl = GetLvlByCumNum(member.CumNum).Lvl;
                    return Optional<MemberLevelViewModel>.Ok(vm);
                }

                return Optional<MemberLevelViewModel>.Error("會員未註冊", 205);
            });
        }

        private int GetMessageCount(string account)
        {
            int messageCount = memberMessageDataAccess.QueryByCondition(x => x.Account == account && x.IsRead == false && x.IsHidden == false).Count();
            return messageCount;
        }

        private int GetChattingCount(string account)
        {
            int singlecount = memberMessageDataAccess.QueryByCondition(x => x.Account == account && !x.IsRead).Count();
            int broadcastcount = memberMessageDataAccess.QueryByCondition(x => x.Account == "00000000" && !x.BroadCastRead.All(y => y.Account == account)).Count();
            return singlecount + broadcastcount;
        }

        private bool HasGotDailyFreeDeposit(string account)
        {
            DateTime nowday = Convert.ToDateTime(TimeZoneFactory.GetTimeZoneNow("Taipei").ToString("yyyy-MM-dd"));
            DateTime nextday = Convert.ToDateTime(nowday.AddDays(1).ToString("yyyy-MM-dd"));
            bool valid = dataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault()
            .MemberPocket.Where(x => x.CurrencyId == (int)CurrencyType.SystemPoint).FirstOrDefault()
            .DailyFreeDeposit.Where(x => x.CreateDateTime > nowday && x.CreateDateTime < nextday).Any();
            return valid;
        }

        private Guid GetActivityPrizeGUID()
        {
            int attribute = (int)ActivityPrizeAttributeName.Activity;
            var query = activityPrizeTitleDataAccess.QueryByCondition(x => x.StartDateTime.CompareTo(DateTime.UtcNow) < 0 && x.DueDateTime.CompareTo(DateTime.UtcNow) > 0 && x.Attribute == attribute).FirstOrDefault();
            if (query != null)
            {
                var prizeGUID = query.GUID;
                return prizeGUID;
            }
            return Guid.Empty;
        }

        public static long GetMemberId(string account)
        {
            return MemberRecord.First(m => m.Account == account, m => m.MemberId);
        }

        public static string SetMemberThumb(string account, string fileName)
        {
            string ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
            var PhotoUrl = "http://" + ftpPath + "/upload/Member/" + fileName;
            MemberRecord.UpdateFirstEntity(m => m.Account == account, entity => entity.Photo = PhotoUrl);

            return PhotoUrl;
        }

        public static string GetMemberThumb(string account)
        {
            string ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
            string fileName = MemberRecord.First(m => m.Account == account, m => m.Photo);
            string url = fileName;
            return url;
        }

        public static GetBallViewModel GetBall(string account)
        {
            return MemberRecord.First<GetBallViewModel>(m => m.Account == account, (entity, vm) =>
            {
                List<int> balls = new List<int>();
                foreach (var ballPocket in entity.BallPocket)
                {
                    for (int i = ballPocket.Amount; i > 0; i--)
                    {
                        balls.Add(ballPocket.Ball.BallNumber);
                    }
                }
                var ballsArray = balls.ToArray();
                Array.Sort(ballsArray);//排序

                var memberLvlMap = GetLvlByCumNum(entity.CumNum);
                var nextLevel = memberLvlMap.Lvl + 1;
                var nextLvlrequire = GetCumNumByLvl(nextLevel);

                vm.Lvl = memberLvlMap.Lvl;
                vm.BallUpper = memberLvlMap.BallUpper;
                vm.CumNum = entity.CumNum;
                vm.Balls = ballsArray;
                vm.NextLvlReq = nextLvlrequire.CumNum - entity.CumNum;
                vm.Coin = GetCoinAmont(account);
                vm.CumBall = entity.MemberMarkDetail != null ? entity.MemberMarkDetail.BallAcc : 0;
            });
        }

        public Optional<VIPRequest> NoteVip(string account)
        {
            return logger.Transaction(() =>
            {
                Byte[] bytes = new Byte[16];
                Guid TaskGuid = new Guid(bytes);
                var vm = new VIPRequest
                {

                    Guid = TaskGuid,
                    IsFirst = true
                };
                var member = dataAccess.QueryByCondition(m => m.Account == account).FirstOrDefault();
                var today = TimeZoneFactory.GetTimeZoneNow("Taipei");
                var task = vipDepositTaskDataAccess.QueryByCondition(x => x.Account == account)
                .Where(t => t.AvailableDateTime.Year == today.Year && t.AvailableDateTime.Month == today.Month && t.AvailableDateTime.Day == today.Day).FirstOrDefault();

                //是否有VIP
                if (task != null)
                {
                    //是否已經兌換過
                    if (task.Status != true)
                    {
                        task.Status = true;
                        task.UpdateDateTime = today;
                        vipDepositTaskDataAccess.Update(task);

                        var pocket = memberPocketDataAccess.QueryByCondition(p =>
                        p.MemberId == member.MemberId && p.CurrencyId == (int)CurrencyType.SystemPoint).FirstOrDefault();
                        var originalamount = pocket.Amount;

                        if (pocket.Amount < task.Deposit)
                        {
                            pocket.Amount = task.Deposit;
                            pocket.UpdateDateTime = DateTime.UtcNow;
                            memberPocketDataAccess.Update(pocket);

                            var log = new MemberPocketLog
                            {
                                PocketId = pocket.PocketId,
                                MemberId = member.MemberId,
                                IncreaseAmount = task.Deposit - originalamount,
                                CreateDateTime = DateTime.UtcNow,
                                TransactionId = (int)TransactionType.VirtualGameStorePoint,
                                Memo = "內購VIP(補滿水位次數)"
                            };
                            memberPocketLogDataAccess.Add(log);
                        }

                    }
                    else
                    {
                        vm.IsFirst = false;
                    }

                    vm.Guid = task.TaskGuid;
                }
                return Optional<VIPRequest>.Ok(vm);
            });
        }
        public class VIPRequest
        {
            public Guid Guid { get; set; }
            public bool IsFirst { get; set; }
        }

        public Optional<GetVIPListViewModel> GetVIP(VIPRequest request, string account)
        {
            var vm = new GetVIPListViewModel();
            if (request.Guid != Guid.Empty)
            {
                var tasklist = vipDepositTaskDataAccess.QueryByCondition(t => t.TaskGuid == request.Guid).OrderBy(t => t.AvailableDateTime);
                if (tasklist != null)
                {
                    var pack = vipPackInfoDataAccess.QueryByCondition(p => p.ProductId == tasklist.FirstOrDefault().ProductId).FirstOrDefault();
                    var index = 1;
                    var list = AutoMapperInstance.ConvertList<VIPDepositTask, DateStatusList>(tasklist, (from, to) =>
                    {
                        to.Order = index;
                        index++;
                    });

                    vm.DateStatusList = list;
                    vm.ProductId = pack.ProductId;
                    vm.StoreProductId = pack.StoreProductId;
                    vm.TaskGuid = request.Guid;
                    vm.Level = pack.Level;
                    vm.Deposit = tasklist.FirstOrDefault().Deposit;
                    vm.CreateDateTime = tasklist.FirstOrDefault().CreateDateTime;
                    vm.IsFirst = request.IsFirst;
                }
            }


            var member = dataAccess.QueryByCondition(m => m.Account == account).FirstOrDefault();
            var pockets = member.MemberPocket.Where(p => p.CurrencyId != (int)CurrencyType.CoinPoint);
            int memberdeposit = 0;
            foreach (var pocket in pockets)
            {
                memberdeposit += pocket.Amount;
            }
            vm.MemberDeposit = memberdeposit;

            return Optional<GetVIPListViewModel>.Ok(vm);
        }

        public class GetVipRemainRespond
        {
            public string StoreProductId { get; set; }
            public int RemainAmount { get; set; }
        }

        public Optional<List<GetVipRemainRespond>> GetVipRemain(string account)
        {
            return logger.Transaction(() =>
            {
                var vms = new List<GetVipRemainRespond>();
                DateTime nowday = TimeZoneFactory.GetTimeZoneNow("Taipei");

                vms = vipPackInfoDataAccess.QueryByCondition(p => true)
                .GroupJoin(vipDepositTaskDataAccess.QueryByCondition(t => t.AvailableDateTime > nowday && t.Account == account && t.Status == false),
                p => p.ProductId, t => t.ProductId, (p, t) => new { pack = p, task = t })
                .Select(x => new GetVipRemainRespond
                {
                    StoreProductId = x.pack.StoreProductId,
                    RemainAmount = x.task.Count()
                }).ToList();

                return Optional<List<GetVipRemainRespond>>.Ok(vms);
            });
        }

        public Optional<string> GetFreeDeposit(string account)
        {
            return logger.Transaction(() =>
            {
                int SendMount = 1;
                DateTime nowday = Convert.ToDateTime(TimeZoneFactory.GetTimeZoneNow("Taipei").ToString("yyyy-MM-dd"));
                DateTime nextday = Convert.ToDateTime(nowday.AddDays(1).ToString("yyyy-MM-dd"));
                bool valid = dataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault()
                .MemberPocket.FirstOrDefault(x => x.CurrencyId == (int)CurrencyType.SystemPoint)
                .DailyFreeDeposit.Any(x => x.CreateDateTime > nowday && x.CreateDateTime < nextday);
                if (valid)
                {
                    return Optional<string>.Error("今天已經領過了!");
                }
                else
                {
                    var member = dataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault();
                    member.MemberMarkDetail.DepositRecordRemind = true;
                    var pocket = member.MemberPocket.FirstOrDefault(x => x.CurrencyId == (int)CurrencyType.SystemPoint);
                    pocket.Amount += SendMount;
                    pocket.DailyFreeDeposit.Add(new DailyFreeDeposit
                    {
                        Amount = SendMount,
                        CreateDateTime = TimeZoneFactory.GetTimeZoneNow("Taipei"),
                        PocketId = pocket.PocketId
                    });
                    member.MemberPocketLog.Add(new MemberPocketLog
                    {
                        MemberId = member.MemberId,
                        CreateDateTime = DateTime.UtcNow,
                        IncreaseAmount = SendMount,
                        Memo = "領取內購免費次數",
                        PocketId = pocket.PocketId,
                        TransactionId = (int)TransactionType.GameSystm
                    });
                    depositTaskDataAccess.Add(new DepositTask
                    {
                        TaskId = DateTime.UtcNow.Ticks.ToString(),
                        TaskGUID = Guid.NewGuid(),
                        DepositTypeId = 1,
                        MemberAccount = account,
                        StoreGUID = Guid.Parse("E8B821C5-AA7B-4650-A3B1-4F83C66EC012"),
                        StatusId = 1,
                        Deposit = SendMount,
                        Updator = member.Name,
                        CreateDateTime = DateTime.UtcNow,
                        UpdateDateTime = DateTime.UtcNow,
                        CurrencyId = (int)CurrencyType.SystemPoint
                    });
                }
                return Optional<string>.Ok("成功領取內購免費次數1次 !");
            });
        }

        public static NewGetBallViewModel NewGetBall(string account)
        {
            ProfileServant servant = new ProfileServant();
            MemberRecord.UpdateFirstEntity(m => m.Account == account, entity =>
            {
                entity.MemberMarkDetail.BallBagRemind = false;
            });

            return MemberRecord.First<NewGetBallViewModel>(m => m.Account == account, (entity, vm) =>
            {
                List<string> balls = new List<string>();

                //取出會員所有的球列成LIST
                foreach (var ballPocket in entity.BallPocket)
                {
                    for (int i = ballPocket.Amount; i > 0; i--)
                    {

                        balls.Add(servant.CheckBallUse(ballPocket.Ball.BallNumber));
                    }
                }
                var ballsArray = balls.ToArray();
                Array.Sort(ballsArray);//排序

                //取得背包等級
                var memberLvlMap = GetLvlByCumNum(entity.CumNum);
                //下一級的等級
                var nextLevel = memberLvlMap.Lvl + 1;
                //下一級等級需要次數
                var nextLvlrequire = GetCumNumByLvl(nextLevel);

                vm.Lvl = memberLvlMap.Lvl;
                vm.BallUpper = ProfileServant.GetLvl(account).BallUpper;
                vm.CumNum = entity.CumNum;
                vm.Balls = ballsArray;
                vm.NextLvlReq = nextLvlrequire.CumNum - entity.CumNum <= 0 ? -1 : nextLvlrequire.CumNum - entity.CumNum;
                vm.Coin = GetCoinAmont(account);
                vm.CumBall = entity.MemberMarkDetail != null ? entity.MemberMarkDetail.BallAcc : 0;
                vm.PurchaseNextUpper = PurchaseNextUpper(entity.MemberMarkDetail == null ? 1 : entity.MemberMarkDetail.PurchaseBallPocketAmount + 1);
            });
        }

        public String CheckBallUse(int ball)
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


        public static GetLvlViewModel GetLvl(string account)
        {
            return MemberRecord.First<GetLvlViewModel>(m => m.Account == account, (entity, vm) =>
            {
                vm.CumNum = entity.CumNum;
                vm.LvlMap = LvlMapRecord.FindAll<LvlMap>();
                var memberLvlMap = GetLvlByCumNum(vm.CumNum, vm.LvlMap);
                vm.Lvl = memberLvlMap.Lvl;
                vm.BallUpper = memberLvlMap.BallUpper + (entity.MemberMarkDetail == null ? 0 : entity.MemberMarkDetail.PurchaseBallPocketAmount);
            });
        }

        public static LvlMap GetLvlByCumNum(int cumNum, List<LvlMap> LvlMap)
        {
            return LvlMap.Find(n => n.Lvl == LvlMap.Where(m => m.CumNum <= cumNum).Select(x => x.Lvl).Max());
        }


        public static int GetCoinAmont(string account)
        {
            var CoinType = (int)CurrencyType.CoinPoint;

            var MemberPocketData = MemberPocketRecord.First(x => x.Member.Account == account && x.CurrencyId == CoinType);

            return MemberPocketData.Amount;
        }

        public static LvlMap GetLvlByCumNum(int cumNum)
        {
            List<LvlMap> LvlMap = LvlMapRecord.FindAll<LvlMap>();
            return GetLvlByCumNum(cumNum, LvlMap);
        }

        public static LvlMap GetCumNumByLvl(int Lvl, List<LvlMap> LvlMap)
        {
            return LvlMap.Find(n => n.CumNum == LvlMap.Where(m => m.Lvl == Lvl).Select(x => x.CumNum).FirstOrDefault());
        }

        public static LvlMap GetCumNumByLvl(int Lvl)
        {
            List<LvlMap> LvlMap = LvlMapRecord.FindAll<LvlMap>();
            return GetCumNumByLvl(Lvl, LvlMap);
        }

        public static string PurchaseNextUpper(int stage)
        {
            var list = PurchaseBallPocketUpperRecord.FindAll<PurchaseBallPocketUpper>();
            string result = list == null || list.Count() <= 0 ? "0" :
                list.Take(stage).Count() < stage ? "0" :
                    list.Take(stage).OrderByDescending(x => x.Id).FirstOrDefault().CoinCost.ToString();
            return result;
        }

        public static Optional<string> Set(string account, SetProfileViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                string[] profileArray = new string[4];
                profileArray[0] = Convert.ToString(vm.Gender);
                profileArray[1] = vm.Name;
                profileArray[2] = vm.NickName;
                profileArray[3] = vm.Birthday;

                vm.BirthDay = DateTime.ParseExact(vm.Birthday, "yyyyMMddHHmmss", null);

                if (profileArray.Contains(null) || profileArray.Contains(""))
                {
                    MemberRecord.UpdateFirst(m => m.Account == account, vm);
                    return Optional<string>.Error("資料尚未完整，無法取得每日贈送", 410);
                }
                vm.Status = 1; //進階會員
                MemberRecord.UpdateFirst(m => m.Account == account, vm);
                return Optional<string>.Ok("success");
            });
        }
        private int NoDataCount(string account)
        {
            int count = View_PrizeExchangeRecord.Find<View_PrizeRecord>(x => x.Account == account)
                .Where(x =>
               // (x.Type == (int)ExchangeTypeName.PickUpYouself
               //&& x.DueDateTime >= DateTime.UtcNow
               //&& x.ShippingTime == null
               //&& (x.Status == (int)ExchangeStatusTypeCode.Prepareing
               //|| x.Status == (int)ExchangeStatusTypeCode.Cancel
               //|| x.Status == (int)ExchangeStatusTypeCode.PickUpYouself
               //|| x.Status == (int)ExchangeStatusTypeCode.DataError
               //|| x.Status == (int)ExchangeStatusTypeCode.Shippping))
               //||
               (
                        x.Type == (int)ExchangeTypeName.Delivery
                        && ((
                                x.ContactAddress == null
                               || x.ContactName == null
                               || x.ContactPhone == null
                               || x.PostalCode == null
                            )
                            && (
                                   x.Status == (int)ExchangeStatusTypeCode.Prepareing
                                   || x.Status == (int)ExchangeStatusTypeCode.Cancel
                                   || x.Status == (int)ExchangeStatusTypeCode.PickUpYouself
                                   || x.Status == (int)ExchangeStatusTypeCode.DataError
                                   || x.Status == (int)ExchangeStatusTypeCode.Shippping
                            )
                        )
                   || (
                        x.Type == (int)ExchangeTypeName.Both
                        && (
                               x.Status == (int)ExchangeStatusTypeCode.Prepareing
                               || x.Status == (int)ExchangeStatusTypeCode.Cancel
                               || x.Status == (int)ExchangeStatusTypeCode.PickUpYouself
                               || x.Status == (int)ExchangeStatusTypeCode.DataError
                               || x.Status == (int)ExchangeStatusTypeCode.Shippping
                        )
                     )
               )
            ).ToList().Count();


            return count;
        }

        private static bool IsExist(string account)
        {
            return MemberRecord.Any(m => m.Account == account);
        }

        public Optional<string> PurchaseBallPocketUpper(string account)
        {
            return logger.Transaction(() =>
            {
                var member = dataAccess.QueryByCondition(m => m.Account == account).FirstOrDefault();
                if (member == null)
                    return Optional<string>.Error("查無此人");

                var pocket = member.MemberPocket.Where(p => p.CurrencyId == (int)CurrencyType.CoinPoint).FirstOrDefault();
                if (pocket == null)
                    return Optional<string>.Error("無晶幣包包");

                if (member.MemberMarkDetail == null)
                {
                    member.MemberMarkDetail = new MemberMarkDetail
                    {
                        Status = 0,
                        BallAcc = 0,
                        PurchaseBallPocketAmount = 0
                    };
                    dataAccess.Update(member);
                }

                var purchasepocketupperlist = purchaseBallPocketUpperDataAccess.QueryByCondition(x => true).OrderBy(x => x.Id);
                if (purchasepocketupperlist == null)
                    return Optional<string>.Error("尚未開啟購買功能!!");

                int maxpurchaseupper = purchasepocketupperlist.Count();

                if (member.MemberMarkDetail.PurchaseBallPocketAmount >= maxpurchaseupper)
                    return Optional<string>.Error("已經達到購買上限!!");

                int purchaselevel = (member.MemberMarkDetail.PurchaseBallPocketAmount) + 1;
                int coincost = purchasepocketupperlist.Take(purchaselevel).OrderByDescending(x => x.Id).FirstOrDefault().CoinCost;

                if (coincost > pocket.Amount)
                    return Optional<string>.Error("晶幣不足");

                pocket.Amount -= coincost;
                member.MemberMarkDetail.PurchaseBallPocketAmount++;
                dataAccess.Update(member);
                memberPocketLogDataAccess.Add(new MemberPocketLog
                {
                    PocketId = pocket.PocketId,
                    MemberId = member.MemberId,
                    DecreaseAmount = coincost,
                    TransactionId = (int)TransactionType.Purchase,
                    Memo = "購買球背包至" + purchaselevel,
                    CreateDateTime = DateTime.UtcNow
                });

                return Optional<string>.Ok("Success !");
            });
        }

        public bool CheckBingoLine(List<int> userball)
        {
            BingoServant servant = new BingoServant();
            var result = servant.TrailBingo(userball.ToArray(), userball.ToArray());
            return result.Value.BingoResult > 0;
        }

        public bool CheckFourStarLine(List<int> userball)
        {
            var fourstarquery = fourStarSubjectDataAccess.QueryByCondition(x => x.Active).ToList();
            bool resultcheck = false, linecheck = true;
            foreach (var item in fourstarquery)
            {
                string[] dbBallStringArray = item.Value.Split(',');
                int[] dbBallIntArray = Array.ConvertAll(dbBallStringArray, x => Int32.Parse(x));
                linecheck = true;
                foreach (var ball in dbBallIntArray)
                {
                    if (!userball.Any(x => ball == x))
                    {
                        linecheck = false;
                    }
                }
                if (linecheck)
                    resultcheck = linecheck;
            }
            return resultcheck;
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
