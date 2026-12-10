
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Configuration;
using Cocoma.ClawApp.Business.CoreBusiness.LeaderboardBusiness.ViewModels;
using Binodata.IoT.Library.Format.DateFormat;
using System.Globalization;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;

namespace Cocoma.ClawApp.Business.CoreBusiness.LeaderboardBusiness
{
    public class LeaderboardServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<Leaderboard> dataAccess = null;
        private GenericDataAccess<Cocoma.Member.Entities.Member> MemberdataAccess = null;
        private GenericDataAccess<CommTask> CommTaskdataAccess = null;
        private GenericDataAccess<ExchangeRecord> ExchangeRecorddataAccess = null;
        private GenericDataAccess<Cocoma.Member.Entities.MascotProductLog> productLogDataAccess = null;
        private GenericDataAccess<Cocoma.Member.Entities.MascotProduct> mascotProductDataAccess = null;
        private GenericDataAccess<VIPDepositTask> vipDepositTaskDataAccess = null;
        private IUnitOfWork unitofWork = null;

        public LeaderboardServant()
        {
            InitDataAccess();
        }
        
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<Leaderboard>(unitofWork);
            MemberdataAccess = new GenericDataAccess<Member.Entities.Member>(unitofWork);
            CommTaskdataAccess = new GenericDataAccess<CommTask>(unitofWork);
            ExchangeRecorddataAccess = new GenericDataAccess<ExchangeRecord>(unitofWork);
            productLogDataAccess = new GenericDataAccess<Member.Entities.MascotProductLog>(unitofWork);
            mascotProductDataAccess = new GenericDataAccess<Member.Entities.MascotProduct>(unitofWork);
            vipDepositTaskDataAccess = new GenericDataAccess<VIPDepositTask>(unitofWork);
        }


        public Optional<List<LeaderboardListViewModel>> List(string timeZone)
        {
            return logger.TryCatch(() =>
            {
                var sundayOfWeek = GetSundayOfWeek(DateTime.UtcNow);
                var period = GetPeriods(sundayOfWeek);
                IQueryable<Leaderboard> query = dataAccess.QueryByCondition(x => x.Periods == period);

                List<LeaderboardListViewModel> vm = new List<LeaderboardListViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<Leaderboard, LeaderboardListViewModel>(query, (dbm, vms) =>
                    {
                        vms.Photo = GetMemberPhoto(dbm.Account);
                        vms.Account = GetPhoneLastThreeNum(dbm.Account);
                        vms.FullAccount = dbm.Account;
                        vms.MemberName = GetMemberName(dbm.Account);
                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone).Regular();
                    });
                }
                return Optional<List<LeaderboardListViewModel>>.Ok(vm);
            });
        }

        public Optional<List<LeaderboardListViewModel>> Search(LeaderboardApiViewModel vm, string timeZone)
        {
            return logger.TryCatch(() =>
            {
                DateTime searchTime= DateTime.Parse(vm.SearchDateTime);
                DateTime utcTime= TimeZoneFactory.GetUtcTimeByZoneInfo(searchTime, timeZone);
                var sundayOfWeek = GetSundayOfWeek(utcTime);
                var period = GetPeriods(sundayOfWeek);
                IQueryable<Leaderboard> query = dataAccess.QueryByCondition(x => x.Periods == period);

                List<LeaderboardListViewModel> Result = new List<LeaderboardListViewModel>();

                if (query != null)
                {
                    Result = AutoMapperInstance.ConvertList<Leaderboard, LeaderboardListViewModel>(query, (dbm, vms) =>
                    {
                        vms.Photo = GetMemberPhoto(dbm.Account);
                        vms.Account = GetPhoneLastThreeNum(dbm.Account);
                        vms.MemberName = GetMemberName(dbm.Account);
                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone).Regular();
                    });
                }
                return Optional<List<LeaderboardListViewModel>>.Ok(Result);
            });
        }

        public Optional<LeaderboardMemberInfoViewModel> DetailMemberInfo(string account,string timeZone)
        {
            return logger.TryCatch(() =>
            {
                LeaderboardMemberInfoViewModel vm = new LeaderboardMemberInfoViewModel();
                var query = MemberdataAccess.QueryByCondition(x => x.Account == account).SingleOrDefault();

                if (query!=null)
                {
                    vm.Account = query.Account;
                    vm.MemberName = query.Name;
                    vm.ExchangeNum = GetExchangeNum(query.Account);
                    vm.SuccessNum = GetSuccessNum(query.Account);
                    vm.FailNum = GetFailNum(query.Account);
                    vm.CumNum = vm.SuccessNum + vm.FailNum;
                    vm.SearchDateTime = TimeZoneFactory.GetTimeByZoneInfo(DateTime.UtcNow, timeZone).Regular();
                    vm.Photo = GetMemberPhoto(query.Account);
                    vm.Level = ProfileServant.GetLvl(account).Lvl;
                    vm.StoreDeposit = GetStoreDeposit(account);
                    return Optional<LeaderboardMemberInfoViewModel>.Ok(vm);
                }
                return Optional<LeaderboardMemberInfoViewModel>.Error("查無此會員");
            });
        }
        
        private string GetMemberPhoto(string account)
        {
            var photo = MemberdataAccess.QueryByCondition(x => x.Account == account).Select(x=>x.Photo).SingleOrDefault();
            if (photo != null)
                return photo;
            return null;
        }

        private DateTime GetSundayOfWeek(DateTime dateTime)
        {
            int delta = DayOfWeek.Sunday - dateTime.DayOfWeek;
            DateTime sunday = dateTime.AddDays(delta);
            return sunday;
        }

        private string GetPhoneLastThreeNum(string phone)
        {
            int PhoneLength = phone.Length;
            string PhoneStr = null;

            for (int i = 0; i < PhoneLength; i++)
            {
                bool IsNum = Char.IsNumber(phone, i);

                if (IsNum)
                {
                    PhoneStr += phone.Substring(i, 1);
                }
            }

            int start = PhoneStr.Length - 4;

            string result = "******" + PhoneStr.Substring(start);

            return result;
        }

        private int GetExchangeNum(string account)
        {
            var query = ExchangeRecorddataAccess.QueryByCondition(x=>x.Account==account);
            if (query!=null)
            {
                var exchangeNum = query.Where(x => x.ContactName != null&&x.ContactPhone!=null).Count();
                return exchangeNum;
            }
            return 0;
        }

        private int GetSuccessNum(string account)
        {
            var query = CommTaskdataAccess.QueryByCondition(x => x.MemberAccount == account);
            if (query != null)
            {
                var successNum = query.Where(x => x.Status == 1 && x.Result != "0").Count();
                return successNum;
            }
            return 0;
        }

        private int GetFailNum(string account)
        {
            var query = CommTaskdataAccess.QueryByCondition(x => x.MemberAccount == account);
            if (query != null)
            {
                var failNum = query.Where(x => x.Status == 1 && x.Result == "0").Count();
                return failNum;
            }
            return 0;
        }
        
        private string GetPeriods(DateTime date)
        {
            GregorianCalendar gc = new GregorianCalendar();
            var weekofYear = gc.GetWeekOfYear(date, CalendarWeekRule.FirstDay, DayOfWeek.Sunday).ToString();
            return date.ToString("yyyyMM")+ weekofYear.PadLeft(2, '0');
        }

        private string GetMemberName(string account)
        {
            var memberName = MemberdataAccess.QueryByCondition(x => x.Account == account).Select(x => x.NickName).FirstOrDefault();
            if (memberName == null)
                return "匿名";
            return memberName;
        }

        private int GetStoreDeposit(string account)
        {
            var log = productLogDataAccess.QueryByCondition(x => x.MemberAccount == account && x.Price > 0)
                .Join(mascotProductDataAccess.QueryByCondition(x => true), l => l.ProductId, m => m.ProductId, (l, m) => new
                {
                    l.ProductId,
                    m.PocketAmount
                }).ToList();

            int totalamount = 0;

            var task = vipDepositTaskDataAccess.QueryByCondition(x => true).ToList();
            foreach(var item in log)
            {
                if (task.All(x => x.ProductId == item.ProductId))
                    totalamount += item.PocketAmount * 30;
                else
                    totalamount += item.PocketAmount;
            }

            return totalamount;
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
