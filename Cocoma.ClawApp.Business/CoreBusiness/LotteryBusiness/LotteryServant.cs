using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Format.DateFormat;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness.ViewModels;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel;
using Binodata.IoT.Library.Helper;

namespace Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness
{
    public class LotteryServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<LotteryManagement> dataAccess = null;
        private GenericDataAccess<LotteryPocket> LotteryPocketDataAccess = null;
        private GenericDataAccess<Prize> PrizeDataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        private static string timeZone = null;

        public LotteryServant()
        {
            InitDataAccess();
        }
        public LotteryServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<LotteryManagement>(unitofWork);
            LotteryPocketDataAccess = new GenericDataAccess<LotteryPocket>(unitofWork);
            PrizeDataAccess = new GenericDataAccess<Prize>(unitofWork);
        }

        public Optional<string> Create(LotteryManagementCreateViewModel vm)
        {
            return logger.Transaction(() =>
            {
                string LotteryValue = vm.FirstLotteryNumber + "," + vm.SecondLotteryNumber + "," + vm.ThirdLotteryNumber + "," + vm.FourthLotteryNumber + "," + vm.FifthLotteryNumber + "," + vm.SixthLotteryNumber;

                LotteryManagement lotteryManagement = new LotteryManagement();

                lotteryManagement.GUID = Guid.NewGuid();
                lotteryManagement.Value = LotteryValue;
                lotteryManagement.CreateDateTime = DateTime.UtcNow;

                dataAccess.Add(lotteryManagement);

                return Optional<string>.Ok("Data has been inserted.");
            });
        }


        public Optional<bool> LotteryNumDuplicate(LotteryManagementCreateViewModel vm)
        {
            return logger.Transaction(() =>
            {
                bool result = false;

                int[] LotteryList = new int[6];

                LotteryList[0] = vm.FirstLotteryNumber;
                LotteryList[1] = vm.SecondLotteryNumber;
                LotteryList[2] = vm.ThirdLotteryNumber;
                LotteryList[3] = vm.FourthLotteryNumber;
                LotteryList[4] = vm.FifthLotteryNumber;
                LotteryList[5] = vm.SixthLotteryNumber;

                int[] LotteryUniqueList = LotteryList.Distinct().ToArray();

                if (LotteryList.Length != LotteryUniqueList.Length)
                {
                    result = true;
                }

                return Optional<bool>.Ok(result);
            });
        }


        public Optional<List<LotteryManagementListViewModel>> List()
        {
            return logger.TryCatch(() =>
            {
                IQueryable<LotteryManagement> query = dataAccess.QueryByCondition(x => true).OrderByDescending(x => x.CreateDateTime);

                List<LotteryManagementListViewModel> vm = new List<LotteryManagementListViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<LotteryManagement, LotteryManagementListViewModel>(query, (dbm, vms) =>
                    {
                        var convertDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone);
                        vms.LotteryDate = CalculateLotteryDate(convertDateTime);
                        GetLotteryNumList(dbm, vms);
                        vms.LotteryRecord = HasCreatedLotteryRecord(vms.LotteryDate);
                    });
                }

                return Optional<List<LotteryManagementListViewModel>>.Ok(vm);
            });
        }

        private bool HasCreatedLotteryRecord(DateTime LotteryDate)
        {
            var hasLotteryRecord = false;

            if (CalculateLotteryDate(DateTime.UtcNow) == LotteryDate)
            {
                hasLotteryRecord = true;
            }

            return hasLotteryRecord;
        }

        private static void GetLotteryNumList(LotteryManagement dbm, LotteryManagementListViewModel vms)
        {
            string[] LotteryValue = dbm.Value.Split(',');
            int[] LotterySplitValue = Array.ConvertAll(LotteryValue, x => Int32.Parse(x));

            Array.Sort(LotterySplitValue);

            vms.FirstLotteryNumber = LotterySplitValue[0];
            vms.SecondLotteryNumber = LotterySplitValue[1];
            vms.ThirdLotteryNumber = LotterySplitValue[2];
            vms.FourthLotteryNumber = LotterySplitValue[3];
            vms.FifthLotteryNumber = LotterySplitValue[4];
            vms.SixthLotteryNumber = LotterySplitValue[5];
        }

        public DateTime GetLotteryDate(DateTime CreateTime, DayOfWeek dayofWeek)
        {
            var NowDayofWeek = CreateTime.DayOfWeek;
            TimeSpan timespan = new TimeSpan(20, 00, 0);

            int DayDiff = NowDayofWeek - dayofWeek;
            var Day = CreateTime.AddDays(-1 * DayDiff).Date + timespan;

            return Day;
        }


        /// <summary>
        /// 由 後台樂透的新增日期, 推得樂透實際開獎日
        /// </summary>
        /// <param name="CreateTime"></param>
        /// <returns></returns>
        public DateTime CalculateLotteryDate(DateTime CreateTime)
        {
            var TuesdayLotteryDay = GetLotteryDate(CreateTime, DayOfWeek.Tuesday);
            var FridayLotteryDay = GetLotteryDate(CreateTime, DayOfWeek.Friday);

            if (CreateTime > TuesdayLotteryDay)
            {
                if (CreateTime < FridayLotteryDay)
                {
                    return TuesdayLotteryDay;
                }

                return FridayLotteryDay;
            }

            return FridayLotteryDay.AddDays(-7);
        }


        public Optional<LotteryApiResultViewModel> GetLotteryPrizeList(string MemberAccount)
        {
            return logger.TryCatch(() =>
            {
                LotteryApiResultViewModel Apivm = new LotteryApiResultViewModel();

                var period = 1;

                IQueryable<LotteryManagement> LotteryQuery = dataAccess.QueryByCondition(x => true).OrderByDescending(x => x.CreateDateTime).Take(4);

                Apivm.Value = AutoMapperInstance.ConvertList<LotteryManagement, LotteryPrizeListApiViewModel>(LotteryQuery, (dbm, vms) =>
                {
                    period = GetLotteryPeriodValue(dbm, vms, period);
                    GetLotteryPocketValue(dbm, vms, MemberAccount);
                });

                AddLatestPeriodLottery(MemberAccount, Apivm);

                var valueSort = Apivm.Value.OrderBy(x => x.LotteryPeriod).ToList();
                Apivm.Value = valueSort;

                return Optional<LotteryApiResultViewModel>.Ok(Apivm);
            });
        }

        private void AddLatestPeriodLottery(string MemberAccount, LotteryApiResultViewModel Apivm)
        {
            var LatestLotteryDate = CalculateLotteryPrizeDate(DateTime.UtcNow);
            IQueryable<LotteryPocket> LotteryPocketQuery = GetMemberLotteryPocketQuery(LatestLotteryDate, MemberAccount);

            var LatestLotteryPrizePocketList = AutoMapperInstance.ConvertList<LotteryPocket, LotteryPrizePocketListApiViewModel>(LotteryPocketQuery, (pocketdbm, pocketvms) =>
            {
                GetLotteryDefaultValue(pocketdbm, pocketvms);
            });

            var LatestLotteryPrize = new LotteryPrizeListApiViewModel
            {
                LotteryPeriod = 0,
                LotteryDate = LatestLotteryDate.Regular(),
                LotteryPocket = LatestLotteryPrizePocketList
            };

            Apivm.Value.Add(LatestLotteryPrize);
        }

        private void GetLotteryPocketValue(LotteryManagement dbm, LotteryPrizeListApiViewModel vms, string memberaccount)
        {
            var LotteryManageDate = CalculateLotteryDate(dbm.CreateDateTime);

            IQueryable<LotteryPocket> LotteryPocketQuery = GetMemberLotteryPocketQuery(LotteryManageDate, memberaccount);

            vms.LotteryPocket = AutoMapperInstance.ConvertList<LotteryPocket, LotteryPrizePocketListApiViewModel>(LotteryPocketQuery, (pocketdbm, pocketvms) =>
            {
                GetLotteryDefaultValue(pocketdbm, pocketvms);
                LotteryIsNotExchanged(dbm.Value, pocketdbm, pocketvms);
            }).OrderByDescending(x => x.ShowStatus == "兌換").ThenByDescending(x => x.ShowStatus == "已兌換").ToList();
        }

        private IQueryable<LotteryPocket> GetMemberLotteryPocketQuery(DateTime LotteryTime, string memberaccount)
        {
            var memberDataAccess = new GenericDataAccess<Cocoma.Member.Entities.Member>(unitofWork);
            var memberId = memberDataAccess.QueryByCondition(x => x.Account == memberaccount).SingleOrDefault().MemberId;

            var LotteryIsOverdue = GeneralConstType.GetLotteryStatusId(LotteryStatusName.Overdue);

            IQueryable<LotteryPocket> LotteryPocketQuery = LotteryPocketDataAccess.QueryByCondition(x => x.StatusId != LotteryIsOverdue).Where(x => x.MemberId == memberId).Where(x => x.PrizeDateTime == LotteryTime);
            return LotteryPocketQuery;
        }

        private int GetLotteryPeriodValue(LotteryManagement dbm, LotteryPrizeListApiViewModel vms, int period)
        {
            vms.LotteryPeriod = period;
            vms.LotteryDate = CalculateLotteryDate(dbm.CreateDateTime).Regular();
            vms.LotteryNumber = dbm.Value;

            period++;

            return period;
        }

        private void GetLotteryDefaultValue(LotteryPocket pocketdbm, LotteryPrizePocketListApiViewModel pocketvms)
        {
            string[] LotteryValue = pocketdbm.Value.Split(',');
            int[] LotterySplitValue = Array.ConvertAll(LotteryValue, x => Int32.Parse(x));

            Array.Sort(LotterySplitValue);

            pocketvms.LotteryId = pocketdbm.Id;
            pocketvms.Number = LotterySplitValue[0] + "," + LotterySplitValue[1] + "," + LotterySplitValue[2] + "," + LotterySplitValue[3] + "," + LotterySplitValue[4] + "," + LotterySplitValue[5];
            pocketvms.CreateTime = pocketdbm.CreateDateTime.Regular();
            pocketvms.IsExchange = false;

            GetPocketPrizeData(pocketdbm, pocketvms);
        }

        private void GetPocketPrizeData(LotteryPocket pocketdbm, LotteryPrizePocketListApiViewModel pocketvms)
        {
            pocketvms.PrizeId = Guid.Empty;
            pocketvms.ShowStatus = null;
            pocketvms.AttributeId = 0;
            pocketvms.PrizeName = null;

            if (pocketdbm.PrizeTitle != null)
            {
                Prize Prize = PrizeDataAccess.QueryByCondition(x => x.Title == pocketdbm.PrizeTitle).FirstOrDefault();

                pocketvms.PrizeId = Prize.GUID;
                pocketvms.ShowStatus = "已兌換";
                pocketvms.AttributeId = Prize.AttributeId;
                pocketvms.PrizeName = Prize.Name;

            }
        }

        private void LotteryIsNotExchanged(string lotteryPrizeValue, LotteryPocket pocketdbm, LotteryPrizePocketListApiViewModel pocketvms)
        {
            var LotteryIsExchanged = GeneralConstType.GetLotteryStatusId(LotteryStatusName.Exchanged);

            if (pocketdbm.StatusId != LotteryIsExchanged)
            {
                int[] LotteryPrizeNumberArray = ConvertValueToArray(lotteryPrizeValue);
                int[] PocketNumberArray = ConvertValueToArray(pocketdbm.Value);

                var TheSameNumber = LotteryPrizeNumberArray.Intersect(PocketNumberArray).Count();

                if (TheSameNumber >= 3)
                {
                    pocketvms.IsExchange = true;
                    pocketvms.ShowStatus = "兌換";
                    var PrizeTitleName = TheSameNumber + "顆球";
                    pocketvms.PrizeTitle = PrizeTitleName;

                    var UnUsedPrize = PrizeDataAccess.QueryByCondition(x => x.Title == PrizeTitleName).FirstOrDefault();
                    pocketvms.PrizeId = UnUsedPrize.GUID;
                    pocketvms.AttributeId = UnUsedPrize.AttributeId;
                    pocketvms.PrizeName = UnUsedPrize.Name;
                }
            }
        }

        private int[] ConvertValueToArray(string LotteryNumber)
        {
            string[] NumberStringArray = LotteryNumber.Split(',');
            int[] LotteryNumberArray = Array.ConvertAll(NumberStringArray, x => Int32.Parse(x));

            return LotteryNumberArray;
        }

        public Optional<ExchangeLotteryRespViewModel> CreateExchangeRecord(LotteryExchangeRecordViewModel vm, string MemberAccount)
        {
            return logger.TryCatch(() =>
            {
                ExchangeLotteryRespViewModel Respvm = new ExchangeLotteryRespViewModel();
                LotteryPocket LotteryPocket = LotteryPocketDataAccess.QueryByCondition(x => x.Member.Account == MemberAccount).Where(x => x.Id == vm.LotteryId).FirstOrDefault();

                bool lotteryCanBeExchanged = LotteryCanBeExchanged(vm, LotteryPocket);

                if (lotteryCanBeExchanged)
                {
                    Prize prize = PrizeDataAccess.QueryByCondition(x => x.GUID == vm.PrizeId).Where(x => x.Publish == true).FirstOrDefault();

                    Respvm.AwardRecordGuid = CreateExchangeRecord(MemberAccount, prize);
                    UpdateLotteryPocket(LotteryPocket, prize);

                    return Optional<ExchangeLotteryRespViewModel>.Ok(Respvm);
                }

                return Optional<ExchangeLotteryRespViewModel>.Error("無法兌換", 409);
            });
        }

        private void UpdateLotteryPocket(LotteryPocket LotteryPocket, Prize prize)
        {
            var LotteryHasBeenExchanged = GeneralConstType.GetLotteryStatusId(LotteryStatusName.Exchanged);

            LotteryPocket.PrizeTitle = prize.Title;
            LotteryPocket.StatusId = LotteryHasBeenExchanged;

            LotteryPocketDataAccess.Update(LotteryPocket);
        }

        private Guid CreateExchangeRecord(string MemberAccount, Prize prize)
        {
            var ExchangeRecordDataAccess = new GenericDataAccess<ExchangeRecord>(unitofWork);

            ExchangeRecord exchangeRecord = new ExchangeRecord();

            var ExchangeRecordGUID = Guid.NewGuid();

            exchangeRecord.GUID = ExchangeRecordGUID;
            exchangeRecord.Account = MemberAccount;
            exchangeRecord.PrizeId = prize.Id;
            exchangeRecord.Status = (int)ExchangeStatusTypeCode.Prepareing;
            exchangeRecord.CreateDateTime = DateTime.UtcNow;
            exchangeRecord.UpdateDateTime = DateTime.UtcNow;

            ExchangeRecordDataAccess.Add(exchangeRecord);

            return ExchangeRecordGUID;
        }

        private bool LotteryCanBeExchanged(LotteryExchangeRecordViewModel vm, LotteryPocket LotteryPocket)
        {
            var LotteryIsUnUsed = GeneralConstType.GetLotteryStatusId(LotteryStatusName.Unused);
            var PrizeDate = LotteryPocket.PrizeDateTime;
            var NowTime = DateTime.UtcNow;
            var result = false;

            if (NowTime > PrizeDate && LotteryPocket.StatusId == LotteryIsUnUsed)
            {
                result = true;
            }

            return result;
        }
        /// <summary>
        /// 由 使用者取得樂透求時間,推得下一期樂透開獎日
        /// </summary>
        /// <param name="CreateTime"></param>
        /// <returns></returns>
        public DateTime CalculateLotteryPrizeDate(DateTime CreateTime)
        {
            var TuesdayLotteryDay = GetLotteryDate(CreateTime, DayOfWeek.Tuesday);
            var FridayLotteryDay = GetLotteryDate(CreateTime, DayOfWeek.Friday);

            if (CreateTime > TuesdayLotteryDay && CreateTime < FridayLotteryDay)
            {
                return FridayLotteryDay;
            }

            return TuesdayLotteryDay;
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
