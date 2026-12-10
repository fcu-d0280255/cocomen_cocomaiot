using System;
using System.Collections.Generic;
using Cocoma.ClawApp.Business.CoreBusiness.HomeBusiness.ViewModels;
using Cocoma.ClawApp.Business.DBBusiness;
using NLog;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Cocoma.Member.Entities;
using System.Linq;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using System.Data.Entity;

namespace Cocoma.ClawApp.Business.CoreBusiness.HomeBusiness
{
    public class HomeServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        private static string timeZone = null;

        public HomeServant(UserInfo userInfo)
        {
            user = userInfo;
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }

        public HomeServant()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
        }


        public Optional<IndexViewModel> Index()
        {
            return logger.TryCatch<IndexViewModel>(() =>
            {
                var returnVM = ClientRecord.First<IndexViewModel>(m => m.ClientId == user.ClientId, (entity, vm) =>
                {
                    List<ClientPoc> tmp = new List<ClientPoc>();
                    foreach (var poc in entity.ClientPocket)
                    {
                        vm.ClientPoc.Add(
                            new ClientPoc
                            {
                                Type = poc.Currency.Type,
                                Amount = poc.Amount,
                                TypeId = poc.Currency.CurrencyId
                            });
                        vm.PocketAmountSum += poc.Amount;
                    }

                    foreach (var pocLog in entity.ClientPocketLog)
                    {
                        vm.ClientPocLog.Add(
                            new ClientPocLog
                            {
                                Type = pocLog.Transaction.Type,
                                IncreaseAmount = pocLog.IncreaseAmount.HasValue ? pocLog.IncreaseAmount.Value : 0,
                                DecreaseAmount = pocLog.DecreaseAmount.HasValue ? pocLog.DecreaseAmount.Value : 0,
                                CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(pocLog.CreateDateTime, timeZone),
                                Memo = pocLog.Memo
                            });
                    }


                    var clientDataAccess = new GenericDataAccess<Client>(unitofWork);
                    var client = clientDataAccess.QueryByCondition(x => x.ClientId == user.ClientId).Single();

                    var DepositTaskDataAccess = new GenericDataAccess<DepositTask>(unitofWork);
                    //var query = DepositTaskDataAccess.QueryByCondition(x => x.StoreGUID == client.ClientGUID);

                    //var purchasePoint = (int)CurrencyType.PurchasePoint;

                    var coinPoint = (int)CurrencyType.CoinPoint;

                    //vm.depositQRCodeListViewModel = AutoMapperInstance.ConvertModel<List<DepositTask>, List<DepositQRCodeListViewModel>>(query.Where(x => x.CurrencyId != coinPoint).ToList());

                    //vm.depositQRCodeListViewModel = ChangeTimezone(vm.depositQRCodeListViewModel);

                    //vm.depositCoinQRCodeListViewModel = AutoMapperInstance.ConvertModel<List<DepositTask>, List<DepositQRCodeListViewModel>>(query.Where(x => x.CurrencyId == coinPoint).ToList());

                    DateTime enddatetime = DateTime.UtcNow.AddMonths(-12);

                    vm.DepositQRCodeGroupViewModel = DepositTaskDataAccess.QueryByCondition(x => x.StoreGUID == client.ClientGUID && x.CreateDateTime > enddatetime && x.CurrencyId == (int)CurrencyType.PurchasePoint).AsNoTracking()
                    .GroupBy(x => new { x.CreateDateTime }, (key, details) => new DepositQRCodeGroupViewModel
                    {
                        Guid = details.FirstOrDefault().TaskGUID,
                        Deposit = details.FirstOrDefault().Deposit,
                        TotalBatch = details.Count(),
                        ChangedBatch = details.Where(x => x.StatusId == 1).Count(),
                        CreateDateTime = key.CreateDateTime,
                        DueDateTime = details.FirstOrDefault().DueDateTime
                    }).OrderByDescending(x => x.CreateDateTime).ToList();

                    vm.CoinQRCodeGroupViewModel = DepositTaskDataAccess.QueryByCondition(x => x.StoreGUID == client.ClientGUID && x.CurrencyId == coinPoint && x.CreateDateTime > enddatetime ).AsNoTracking()
                    .GroupBy(x => new { x.CreateDateTime }, (key, details) => new DepositQRCodeGroupViewModel
                    {
                        Guid = details.FirstOrDefault().TaskGUID,
                        Deposit = details.FirstOrDefault().Deposit,
                        TotalBatch = details.Count(),
                        ChangedBatch = details.Where(x => x.StatusId == 1).Count(),
                        CreateDateTime = key.CreateDateTime,
                        DueDateTime = details.FirstOrDefault().DueDateTime
                    }).OrderByDescending(x => x.CreateDateTime).ToList();



                    //vm.depositCoinQRCodeListViewModel = ChangeTimezone(vm.depositCoinQRCodeListViewModel);

                });

                returnVM.AccountType = ManagerRecord.First(x => x.Account == user.Account).AccountType;

                return Optional<IndexViewModel>.Ok(returnVM);
            });

        }

        public Optional<List<DepositQRCodeListViewModel>> DepositDetail(Guid guid)
        {
            return logger.Transaction(() =>
            {
                var dateTime = DepositTaskRecord.Find<DepositTask>(x => x.TaskGUID == guid).Select(x => x.CreateDateTime).FirstOrDefault();
                var year = dateTime.Year;
                var month = dateTime.Month;
                var day = dateTime.Day;
                var hour = dateTime.Hour;
                var min = dateTime.Minute;
                var sec = dateTime.Second;

                var query = DepositTaskRecord.Find<DepositTask>(x =>
                x.CreateDateTime.Year == year
                && x.CreateDateTime.Month == month
                && x.CreateDateTime.Day == day
                && x.CreateDateTime.Hour == hour
                && x.CreateDateTime.Minute == min
                && x.CreateDateTime.Second == sec
                && x.MemberAccount != null);

                List<DepositQRCodeListViewModel> vm = new List<DepositQRCodeListViewModel>();
                if(query != null)
                {
                    vm = AutoMapperInstance.ConvertModel<List<DepositTask>, List<DepositQRCodeListViewModel>>(query.ToList());
                }

                return Optional<List<DepositQRCodeListViewModel>>.Ok(vm);
            });
        }

        private List<DepositQRCodeListViewModel> ChangeTimezone(List<DepositQRCodeListViewModel> vm)
        {
            foreach (var depositQRCode in vm)
            {
                depositQRCode.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(depositQRCode.CreateDateTime, "Taipei");
                depositQRCode.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(depositQRCode.UpdateDateTime, "Taipei");
                if (depositQRCode.DueDateTime != null)
                {
                    depositQRCode.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(depositQRCode.DueDateTime.Value, "Taipei");
                }
            }
            return vm;
        }

        public void Dispose()
        {
        }
    }
}
