using System;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.CommTaskBusiness.ViewModels;
using Cocoma.Member.Entities;
using Cocoma.ClawApp.Business.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.CommServerBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Service;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness.ViewModels;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness;
using Binodata.IoT.Library.DBAccess.UnitOfWork;

namespace Cocoma.ClawApp.Business.CoreBusiness.CommTaskBusiness
{
    public class CommTaskServant
    {
        private IUnitOfWork unitofWork = null;
        private GenericDataAccess<Member.Entities.Member> MemberDataAccess = null;
        private GenericDataAccess<MemberPocket> MemberPocketDataAccess = null;
        private GenericDataAccess<MemberPocketLog> MemberPocketLogDataAccess = null;
        private UserInfo user = null;

        public CommTaskServant()
        {
            InitDataAccess();
        }

        public CommTaskServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            MemberDataAccess = new GenericDataAccess<Member.Entities.Member>(unitofWork);
            MemberPocketDataAccess = new GenericDataAccess<MemberPocket>(unitofWork);
        }

        public static List<CommTaskIndexViewModel> Index(string deviceGuid, int page, int pageSize, string timeZone)
        {
            var guid = Guid.Parse(deviceGuid);

            return CommTaskRecord.Page(m => m.DeviceGuid == guid, m => m.TaskId, page, pageSize, entity =>

                   new CommTaskIndexViewModel
                   {
                       TaskId = entity.TaskId,
                       MemberAccount = entity.MemberAccount,
                       DeviceMacAddress = entity.DeviceMacAddress,
                       Status = entity.Status == 0 ? "啟動" : "完成",
                       Command = "尋寶機啟動",
                       Result = entity.Result == "0" ? "未中獎" : entity.Result,
                       timeZone = timeZone,
                       CreateUTCDateTime = entity.CreateDateTime,
                       CommTaskLog = (from log in entity.CommTaskLog
                                      select new CommTaskLogIndexViewModel
                                      {
                                          TaskId = log.TaskId,
                                          LogId = log.LogId,
                                          Status = log.Status == 0 ? "啟動" : "完成",
                                          CreateUTCDateTime = log.CreateDateTime,
                                          timeZone = timeZone
                                      }).ToList()

                   }
                );
        }

        public static string Create(CreateViewModel vm)
        {
            return CommTaskRecord.Create(vm, entity =>
            {
                entity.CommTaskLog.Add(new CommTaskLog { LogId = DateTime.UtcNow.Ticks.ToString(), Status = 0, CreateDateTime = DateTime.UtcNow });
            }).TaskId;
        }

        public static Optional<string> GameStartValidate(string phone)
        {
            MemberServant service = new MemberServant();
            var member = service.GetMemeberbyAccount(phone);
            int amount = 0;

            //檢核遊戲次數
            if (member.MemberPocket.Where(m => m.CurrencyId != 3).Any(m => m.Amount > 0) == false)
            {
                //ToDo Allen 錯誤訊息調整
                return Optional<string>.Error("檢核遊戲次數失敗");
            }

            //檢核持球是否已達上限
            foreach (var ballPocket in member.BallPocket)
            {
                amount += ballPocket.Amount;
            }
            var memverLvl = ProfileServant.GetLvl(phone);
            if (memverLvl.BallUpper <= amount)
            {
                //ToDo Allen 錯誤訊息調整
                return Optional<string>.Error("檢核持球數量已達上限");
            }

            return Optional<string>.Ok("success");
        }

        public Optional<string> VirtualGameStartValidate(string phone, int currency)
        {
            MemberServant service = new MemberServant();
            var member = service.GetMemeberbyAccount(phone);
            int amount = 0;
            var memberPocket = MemberPocketDataAccess.QueryByCondition(GetQueryCondition(member.MemberId, currency));

            //檢核遊戲次數
            if (memberPocket.Any(m => m.Amount > 0) == false)
            {
                var currencyType = GetCurrencyType(currency);
                return Optional<string>.Error(currencyType + "不足");
            }

            //檢核持球是否已達上限
            foreach (var ballPocket in member.BallPocket)
            {
                amount += ballPocket.Amount;
            }
            var memverLvl = ProfileServant.GetLvl(phone);
            if (memverLvl.BallUpper <= amount)
            {
                //ToDo Allen 錯誤訊息調整
                return Optional<string>.Error("檢核持球數量已達上限");
            }

            return Optional<string>.Ok("success");
        }

        private static System.Linq.Expressions.Expression<Func<MemberPocket, bool>> GetQueryCondition(long memberId, int currency)
        {
            var CoinPoint = (int)CurrencyType.CoinPoint;

            if (currency == CoinPoint)
                return x => x.MemberId == memberId && x.CurrencyId == CoinPoint;
            else
                return x => x.MemberId == memberId && x.CurrencyId != CoinPoint;
        }

        private static string GetCurrencyType(int currency)
        {
            var CoinPoint = (int)CurrencyType.CoinPoint;

            return currency == CoinPoint ? "晶幣" : "次數";
        }

        /// <summary>
        /// 更新遊戲狀態和扣點
        /// </summary>
        public static void GameComplete(GameResultViewModel vm)
        {
            using (TransactionScope scope = new TransactionScope())
            {
                string account = UpdateTaskStatus(vm);

                ProfileServant.DscGiftPocket(account);

                GameResultPushViewModel vmp = new GameResultPushViewModel();

                var title = "遊戲結果";
                var text = "再接再厲";
                var pushtoken = GetPushToken(account);
                vmp.gameresult = "再接再厲";
                vmp.Type = "Game";

                if (vm.Result != "0")
                {
                    long ball_Id = ParseBall(vm);
                    ProfileServant.AscBallPocket(account, ball_Id);

                    int ballNumber = Convert.ToInt32(vm.Result);
                    text = (ballNumber < 100 ? "恭喜獲得彩色探吉球" + ballNumber + "號" : "恭喜獲得橘色探吉球" + (ballNumber - 100) + "號");
                    vmp.gameresult = (ballNumber < 100 ? "恭喜獲得彩色探吉球" + ballNumber + "號" : "恭喜獲得橘色探吉球" + (ballNumber - 100) + "號");

                    MemberServant service = new MemberServant();
                    var member = service.GetMemeberbyAccount(account);
                    if (member.CumNum % 5 == 0)   //每玩5次產生一組樂透
                        CreateLotteryBall(account);
                }

                PushService servant = new PushService();
                servant.SendPushNotification(pushtoken, title, text, vmp);

                scope.Complete();
            }
        }

        internal static void CreateLotteryBall(string account)
        {
            var rnd = new Random();
            var randomNumbers = Enumerable.Range(1, 49).OrderBy(x => rnd.Next()).Take(6).ToArray();

            var LotteryValues = randomNumbers[0] + "," + randomNumbers[1] + "," + randomNumbers[2] + "," + randomNumbers[3] + "," + randomNumbers[4] + "," + randomNumbers[5];

            var LotteryIsUnused = GeneralConstType.GetLotteryStatusId(LotteryStatusName.Unused);

            LotteryPocketViewModel lotteryVm = new LotteryPocketViewModel();

            lotteryVm.MemberId = GetMemberId(account);
            lotteryVm.StatusId = LotteryIsUnused;
            lotteryVm.Value = LotteryValues;
            lotteryVm.CreateDateTime = DateTime.UtcNow;
            LotteryServant servant = new LotteryServant();

            lotteryVm.PrizeDateTime = servant.CalculateLotteryPrizeDate(DateTime.UtcNow);

            LotteryPocketRecord.Create(lotteryVm);
        }

        private static string GetPushToken(string account)
        {
            var result = "";

            if (MemberRecord.Any(m => m.Account == account))
            {
                result = MemberRecord.First(m => m.Account == account).PushToken;
            }

            return result;
        }

        private static long GetMemberId(string account)
        {
            long MemberId = 0;

            if (MemberRecord.Any(m => m.Account == account))
            {
                MemberId = MemberRecord.First(m => m.Account == account).MemberId;
            }

            return MemberId;
        }



        private static long ParseBall(GameResultViewModel vm)
        {
            int ball_Number = int.Parse(vm.Result);
            if (BallRecord.Any(m => m.BallNumber == ball_Number))
                return BallRecord.First(m => m.BallNumber == ball_Number).Id;
            else
                throw new Exception(string.Format("The Ball({0}) Not Exist ... Must Register First Please", vm.Result));
        }

        private static string UpdateTaskStatus(GameResultViewModel vm)
        {
            string account = string.Empty;

            CommTaskRecord.UpdateFirst(
                m => m.TaskId == vm.TaskId && m.Status == 0,
                vm,
                entity =>
                {
                    entity.CommTaskLog.Add(new CommTaskLog { LogId = DateTime.UtcNow.Ticks.ToString(), Status = vm.Status, CreateDateTime = DateTime.UtcNow });
                    account = entity.MemberAccount;
                });

            return account;
        }
    }
}

namespace Cocoma.ClawApp.Business.CoreBusiness.CommTaskBusiness.ViewModels
{
    public partial class GameResultViewModel
    {
        /// <summary>
        ///  Status 1 : 成功結束
        ///  Status 2 : 失敗結束
        ///  Status 0 : 遊戲啟動
        /// </summary>
        public int Status
        {
            get
            {
                if (ResultCode == 0)
                    return 1;
                else
                    return 2;
            }
        }

        public string Result
        {
            get
            {
                return Value;
            }
        }
    }
}
