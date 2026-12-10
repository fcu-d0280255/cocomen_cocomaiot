using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Helper;
using Binodata.Libary.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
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
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness
{
    public class ActivityPrizeServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        private string account = null;
        private GenericDataAccess<ActivityPrize> activityPrizeDataAccess = null;
        private GenericDataAccess<ActivityPrizeType> activityPrizeTypeDataAccess = null;
        private GenericDataAccess<ActivityPrizeLog> activityPrizeLogDataAccess = null;
        private GenericDataAccess<ActivityPrizeRule> activityPrizeRuleDataAccess = null;
        private GenericDataAccess<ActivityPrizeTitle> activityPrizeTitleDataAccess = null;
        private GenericDataAccess<ActivityPrizeAttribute> activityPrizeAttributeDataAccess = null;
        private GenericDataAccess<MemberPocket> memberPocketDataAccess = null;
        private GenericDataAccess<Prize> prizeDataAccess = null;
        private GenericDataAccess<VirtualPrize> virtualPrizeDataAccess = null;
        private GenericDataAccess<VirtualExchangeRecord> virtualExchangeRecordDataAccess = null;
        private GenericDataAccess<VirtualExchangeRecordDetail> virtualExchangeRecordDetailDataAccess = null;
        private GenericDataAccess<ExchangeRecord> exchangeRecordDataAccess = null;
        private GenericDataAccess<Cocoma.Member.Entities.Member> memberDataAccess = null;
        private GenericDataAccess<Currency> currencyDataAccess = null;
        private IUnitOfWork unitofWork = null;

        string picPath = WebConfigurationManager.AppSettings["FTPpath"];
        string path = null;
        private static string timeZone = null;
        private UserInfo user = null;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="cellphone">使用者手機</param>
        public ActivityPrizeServant(string cellphone)
        {
            InitDataAccess();
            account = cellphone;
            path = "http://" + picPath + "/upload/Prize/";
        }

        public ActivityPrizeServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
            path = "http://" + picPath + "/upload/Prize/";
        }

        public ActivityPrizeServant()
        {
            InitDataAccess();
            path = "http://" + picPath + "/upload/Prize/";
        }

        /// <summary>
        /// 初始化資料存取
        /// </summary>
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            activityPrizeDataAccess = new GenericDataAccess<ActivityPrize>(unitofWork);
            activityPrizeLogDataAccess = new GenericDataAccess<ActivityPrizeLog>(unitofWork);
            activityPrizeRuleDataAccess = new GenericDataAccess<ActivityPrizeRule>(unitofWork);
            activityPrizeTitleDataAccess = new GenericDataAccess<ActivityPrizeTitle>(unitofWork);
            activityPrizeAttributeDataAccess = new GenericDataAccess<ActivityPrizeAttribute>(unitofWork);
            memberDataAccess = new GenericDataAccess<Cocoma.Member.Entities.Member>(unitofWork);
            prizeDataAccess = new GenericDataAccess<Prize>(unitofWork);
            virtualPrizeDataAccess = new GenericDataAccess<VirtualPrize>(unitofWork);
            virtualExchangeRecordDataAccess = new GenericDataAccess<VirtualExchangeRecord>(unitofWork);
            virtualExchangeRecordDetailDataAccess = new GenericDataAccess<VirtualExchangeRecordDetail>(unitofWork);
            exchangeRecordDataAccess = new GenericDataAccess<ExchangeRecord>(unitofWork);
        }

        /// <summary>
        /// 領取活動獎勵 api
        /// </summary>
        /// <param name="guid"></param>
        /// <returns></returns>
        public Optional<BasicPrizeViewModel> ExchangeActivityPrize(Guid guid)
        {
            return logger.Transaction(() =>
            {
                BasicPrizeViewModel vm = new BasicPrizeViewModel();
                var prizeTitle = activityPrizeTitleDataAccess.QueryByCondition(x => x.GUID == guid).SingleOrDefault();

                if (prizeTitle != null)
                {
                    long activityPrizeId = CheckActivityPrizeCondition(prizeTitle);

                    if (activityPrizeId != 0)
                    {
                        vm = ExchangePrize(prizeTitle, activityPrizeId);
                        return Optional<BasicPrizeViewModel>.Ok(vm);
                    }

                    return Optional<BasicPrizeViewModel>.Error("已領取獎勵或獎勵時效已過", 412);
                }
                return Optional<BasicPrizeViewModel>.Error("查無可兌換獎勵", 411);
            });
        }

        private BasicPrizeViewModel ExchangePrize(ActivityPrizeTitle prizeTitle, long activityPrizeId)
        {
            BasicPrizeViewModel vm = new BasicPrizeViewModel();
            var memberId = memberDataAccess.QueryByCondition(x => x.Account == account).Select(x => x.MemberId).Single();
            var prize = activityPrizeDataAccess.QueryByCondition(X => X.Id == activityPrizeId).Single();

            if (prize.Type == (int)ActivityPrizeTypeName.Point)
                vm = ExchangePointPrize(prize, memberId, prizeTitle.Id);

            if (prize.Type == (int)ActivityPrizeTypeName.Gift)
                vm = ExchangeGiftPrize(prize, memberId, prizeTitle);

            vm.ActivityDays = CumulateMemberCount(prizeTitle.Id) - 1; //該會員所累積參加的天數

            return vm;
        }

        private long CheckActivityPrizeCondition(ActivityPrizeTitle prizeTitle)
        {
            int count = CumulateMemberCount(prizeTitle.Id); //活動累積兌換次數
            bool checkDueDatetime = CheckPrizeDateTime(prizeTitle); //活動時效確認
            bool checkHasExchanged = CheckHasExchanged(prizeTitle.Id); //確認當日是否已領取

            if (checkDueDatetime && !checkHasExchanged)
            {
                long prizeId = GetActivityPrizeId(prizeTitle.Id, count); //取得獎品Id
                return prizeId;
            }

            return 0;
        }

        private bool CheckPrizeDateTime(ActivityPrizeTitle prizeTitle)
        {
            if (prizeTitle.Attribute == (int)ActivityPrizeAttributeName.Message) //信件獎勵不限時間
                return true;

            if (prizeTitle.StartDateTime.CompareTo(DateTime.UtcNow) < 0 && prizeTitle.DueDateTime.CompareTo(DateTime.UtcNow) > 0)
                return true;

            return false;
        }

        private BasicPrizeViewModel ExchangePointPrize(ActivityPrize activityPrize, long memberId, int titleId)
        {
            BasicPrizeViewModel vm = new BasicPrizeViewModel();
            memberPocketDataAccess = new GenericDataAccess<MemberPocket>(unitofWork);

            int currencyId = activityPrize.CurrencyId.Value;
            int amount = activityPrize.Amount;

            MemberPocket pocket = memberPocketDataAccess.QueryByCondition(x => x.MemberId == memberId && x.CurrencyId == currencyId).Single();
            pocket.Amount += amount;
            memberPocketDataAccess.Update(pocket);

            var currencyName = GetCurrencyName(currencyId);

            CreateExchangeActivityPrizeLog(activityPrize.Id, titleId, "次數", currencyName, amount.ToString() + "次");

            vm.Prize = new BasicPrizeApiViewModel();
            vm.Message = currencyName + " X " + amount.ToString();
            return vm;
        }

        private string GetCurrencyName(int currencyId)
        {
            currencyDataAccess = new GenericDataAccess<Currency>(unitofWork);
            var currencyName = currencyDataAccess.QueryByCondition(X => X.CurrencyId == currencyId).Select(X => X.Type).SingleOrDefault();
            return currencyName;
        }

        private BasicPrizeViewModel ExchangeGiftPrize(ActivityPrize activityPrize, long memberId, ActivityPrizeTitle title)
        {
            BasicPrizeViewModel vm = new BasicPrizeViewModel();
            Guid prizeGUID = activityPrize.PrizeGUID.Value;
            var isVirtual = GetIsVirtual(prizeGUID); //判斷是否為虛擬兌換券

            if (isVirtual)
                vm = GetVirtualPrizeResult(activityPrize.Id, title, prizeGUID);

            if (!isVirtual)
                vm = GetPrizeResult(activityPrize.Id, title.Id, prizeGUID);

            return vm;
        }

        private BasicPrizeViewModel GetVirtualPrizeResult(long activityPrizeId, ActivityPrizeTitle title, Guid prizeGUID)
        {
            BasicPrizeViewModel vm = new BasicPrizeViewModel();
            VirtualPrize prize = virtualPrizeDataAccess.QueryByCondition(x => x.GUID == prizeGUID).FirstOrDefault();
            var activityPrize = (int)ActivityPrizeAttributeName.Activity;
            var activityType = (int)VirtualExchangeRecordTypeCode.Activity;
            var messageType = (int)VirtualExchangeRecordTypeCode.Message;

            VirtualExchangeRecord data = new VirtualExchangeRecord
            {
                GUID = Guid.NewGuid(),
                Account = account,
                PrizeId = prize.Id,
                Memo = "ActivityPrize:" + title.Id + "-" + activityPrizeId,
                CreateDateTime = DateTime.UtcNow,
                UpdateDateTime = DateTime.UtcNow,
                DueDateTime = DateTime.UtcNow.AddDays(prize.KeepDays),
                Type = title.Attribute == activityPrize ? activityType : messageType
            };

            var record = VirtualExchangeAccessRecord.Create(data);

            virtualExchangeRecordDetailDataAccess.Add(new VirtualExchangeRecordDetail
            {
                Id = record.Id,
                Type = prize.ShippingType,
                Status = (int)ExchangeStatusTypeCode.Prepareing
            });
            
            prize.Inventory -= 1;
            virtualPrizeDataAccess.Update(prize);

            CreateExchangeActivityPrizeLog(activityPrizeId, title.Id, prize.PrizeAttribute.AttributeName, prize.Title, prize.Name);

            vm.Prize = GetVirtualPrizeDetail(prize);
            vm.Message = "虛擬兌換券";

            return vm;
        }

        private BasicPrizeApiViewModel GetVirtualPrizeDetail(VirtualPrize prize)
        {
            BasicPrizeApiViewModel vm = new BasicPrizeApiViewModel();
            vm = AutoMapperInstance.ConvertModel<VirtualPrize, BasicPrizeApiViewModel>(prize);
            vm.ShippingType = prize.ShippingType;
            vm.PicUrl = prize.Picture.Select(m => path + m.FileName);
            vm.IsExchange = true;
            return vm;
        }

        private BasicPrizeViewModel GetPrizeResult(long activityPrizeId, int titleId, Guid prizeGUID)
        {
            BasicPrizeViewModel vm = new BasicPrizeViewModel();
            Prize prize = prizeDataAccess.QueryByCondition(x => x.GUID == prizeGUID).FirstOrDefault();

            ExchangeRecord data = new ExchangeRecord
            {
                GUID = Guid.NewGuid(),
                Account = account,
                PrizeId = prize.Id,
                Memo = "ActivityPrize:" + titleId + "-" + activityPrizeId,
                Status = (int)ExchangeStatusTypeCode.Prepareing,
                Type = prize.ShippingType,
                CreateDateTime = DateTime.UtcNow,
                UpdateDateTime = DateTime.UtcNow,
                DueDateTime = DateTime.UtcNow.AddDays(prize.KeepDays),
                PrizeName = prize.Name
            };
            ExchangeAccessRecord.Create(data);
            prize.Inventory -= 1;
            prizeDataAccess.Update(prize);

            CreateExchangeActivityPrizeLog(activityPrizeId, titleId, prize.PrizeAttribute.AttributeName, prize.Title, prize.Name);

            vm.Prize = GetPrizeDetail(prize);
            vm.Message = "實體獎品";

            return vm;
        }

        private BasicPrizeApiViewModel GetPrizeDetail(Prize prize)
        {
            BasicPrizeApiViewModel vm = new BasicPrizeApiViewModel();
            vm = AutoMapperInstance.ConvertModel<Prize, BasicPrizeApiViewModel>(prize);
            vm.ShippingType = prize.ShippingType;
            vm.PicUrl = prize.Picture.Select(m => path + m.FileName);
            vm.IsExchange = true;
            return vm;
        }

        private void CreateExchangeActivityPrizeLog(long activityPrizeId, int titleId, string prizeAttribute, string prizeTitle, string prizeName)
        {
            ActivityPrizeLog prizeLog = new ActivityPrizeLog();
            prizeLog.LogId = DateTime.UtcNow.Ticks.ToString();
            prizeLog.Account = account;
            prizeLog.TitleId = titleId;
            prizeLog.ActivityPrizeId = activityPrizeId;
            prizeLog.CreateDateTime = DateTime.UtcNow;
            prizeLog.Memo = prizeAttribute + " - " + prizeTitle + " - " + prizeName;
            activityPrizeLogDataAccess.Add(prizeLog);
        }

        private int GetActivityDays(DateTime startDateTime)
        {
            int day = DateTime.UtcNow.Subtract(startDateTime).Days;
            return day;
        }

        private long GetActivityPrizeId(int titleId, int count)
        {
            var prize = activityPrizeRuleDataAccess.QueryByCondition(x => x.TitleId == titleId && x.Count == count).FirstOrDefault();
            if (prize != null)
                return prize.ActivityPrizeId;
            return 0;
        }

        private int CumulateMemberCount(int titleId)
        {
            int count = activityPrizeLogDataAccess.QueryByCondition(x => x.TitleId == titleId && x.Account == account).Count();
            return count;
        }


        private bool CheckHasExchanged(int titleId)
        {
            var query = activityPrizeLogDataAccess.QueryByCondition(x => x.TitleId == titleId && x.Account == account).OrderByDescending(x => x.CreateDateTime).FirstOrDefault();
            if (query != null)
            {
                return query.CreateDateTime.ToString("yyyyMMdd") == DateTime.UtcNow.ToString("yyyyMMdd") ? true : false;
            }
            return false;
        }

        private bool GetIsVirtual(Guid guid)
        {
            Prize prize = prizeDataAccess.QueryByCondition(x => x.GUID == guid).SingleOrDefault();
            if (prize == null)
                return true;
            return false;
        }

        public Optional<List<ActivityPrizeListViewModel>> PrizeList()
        {
            return logger.TryCatch(() =>
            {
                List<ActivityPrizeListViewModel> vm = new List<ActivityPrizeListViewModel>();
                var query = activityPrizeDataAccess.QueryByCondition(x => true);
                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<ActivityPrize, ActivityPrizeListViewModel>(query, (dbm, vms) =>
                    {
                        vms.PrizeInfo = GetActivityPrizeDetail(dbm.GUID);
                        vms.Type = dbm.ActivityPrizeType.TypeName;
                        vms.Currency = (dbm.CurrencyId != null) ? GetCurrencyName(dbm.CurrencyId.Value) : null;
                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vms.CreateDateTime, timeZone);
                        //vms.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vms.UpdateDateTime, timeZone);
                    });
                }
                return Optional<List<ActivityPrizeListViewModel>>.Ok(vm);
            });
        }

        public Optional<List<ActivityPrizeTitleViewModel>> TitleList()
        {
            return logger.TryCatch(() =>
            {
                List<ActivityPrizeTitleViewModel> vm = new List<ActivityPrizeTitleViewModel>();
                var query = activityPrizeTitleDataAccess.QueryByCondition(x => true);
                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<ActivityPrizeTitle, ActivityPrizeTitleViewModel>(query, (dbm, vms) =>
                    {
                        vms.Attribute = dbm.ActivityPrizeAttribute.AttributeName;
                        vms.StartDatetime = TimeZoneFactory.GetTimeByZoneInfo(vms.StartDatetime, timeZone);
                        vms.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(vms.DueDateTime, timeZone);
                    });
                }
                return Optional<List<ActivityPrizeTitleViewModel>>.Ok(vm);
            });
        }

        public Optional<List<ActivityPrizeRuleViewModel>> RuleList()
        {
            return logger.TryCatch(() =>
            {
                List<ActivityPrizeRuleViewModel> vm = new List<ActivityPrizeRuleViewModel>();
                var query = activityPrizeRuleDataAccess.QueryByCondition(x => true);
                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<ActivityPrizeRule, ActivityPrizeRuleViewModel>(query, (dbm, vms) =>
                    {
                        vms.PrizeInfo = GetActivityPrizeDetail(dbm.ActivityPrize.GUID);
                        vms.TitleName = dbm.ActivityPrizeTitle.Title;
                        vms.ActivityPrizeType = dbm.ActivityPrize.ActivityPrizeType.TypeName;

                        if (dbm.ActivityPrize.PrizeGUID != null)
                            vms.ActivityPrizeId = dbm.ActivityPrizeId;

                    });
                }
                return Optional<List<ActivityPrizeRuleViewModel>>.Ok(vm);
            });
        }

        public Optional<string> CreateTitle(ActivityPrizeCreateTitleViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                ActivityPrizeTitle prizeTitle = new ActivityPrizeTitle();
                prizeTitle.GUID = Guid.NewGuid();
                prizeTitle.Title = vm.Title;
                prizeTitle.Attribute = vm.Attribute;
                prizeTitle.StartDateTime = TimeZoneFactory.GetUtcTimeByZoneInfo(vm.StartDateTime, "Taipei");
                prizeTitle.DueDateTime = TimeZoneFactory.GetUtcTimeByZoneInfo(vm.DueDateTime, "Taipei");
                activityPrizeTitleDataAccess.Add(prizeTitle);
                return Optional<string>.Ok("PrizeTitle has been inserted");
            });
        }

        public Optional<string> CreateRule(ActivityPrizeCreateRuleViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                ActivityPrizeRule prizeRule = new ActivityPrizeRule();
                prizeRule.TitleId = vm.TitleId;
                prizeRule.ActivityPrizeId = vm.ActivityPrizeId;
                prizeRule.Count = vm.Count;
                activityPrizeRuleDataAccess.Add(prizeRule);
                return Optional<string>.Ok("PrizeRule has been inserted");
            });
        }

        public Optional<string> CreatePrize(ActivityPrizeCreatePrizeViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                ActivityPrize prize = new ActivityPrize();
                prize.GUID = Guid.NewGuid();
                prize.Type = GetTypeIdByTypeName(vm.TypeName);
                prize.PrizeGUID = vm.PrizeGUID;
                prize.Amount = vm.Amount;
                prize.CreateDateTime = DateTime.UtcNow;
                prize.UpdateDateTime = DateTime.UtcNow;
                activityPrizeDataAccess.Add(prize);
                return Optional<string>.Ok("Prize has been inserted");
            });
        }

        public Optional<string> CreatePoint(ActivityPrizeCreatePrizeViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                ActivityPrize prize = new ActivityPrize();
                prize.GUID = Guid.NewGuid();
                prize.Type = GetTypeIdByTypeName(vm.TypeName);
                prize.CurrencyId = vm.CurrencyId;
                prize.Amount = vm.Amount;
                prize.CreateDateTime = DateTime.UtcNow;
                prize.UpdateDateTime = DateTime.UtcNow;
                activityPrizeDataAccess.Add(prize);
                return Optional<string>.Ok("Prize has been inserted");
            });
        }

        /// <summary>
        /// 活動兌換Log紀錄(for web)
        /// </summary>
        /// <returns></returns>
        public Optional<List<ActivityPrizeLogListViewModel>> LogList()
        {
            return logger.TryCatch(() =>
            {
                IQueryable<ActivityPrizeLog> query = activityPrizeLogDataAccess.QueryByCondition(x => true).OrderByDescending(x => x.CreateDateTime);

                List<ActivityPrizeLogListViewModel> vm = new List<ActivityPrizeLogListViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<ActivityPrizeLog, ActivityPrizeLogListViewModel>(query, (dbm, vms) =>
                    {
                        var activityPrize = activityPrizeDataAccess.QueryByCondition(x => x.Id == dbm.ActivityPrizeId).SingleOrDefault();
                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone);
                        vms.TitleName = GetTitleNameByTitleId(dbm.TitleId);
                        vms.ActivityPrizeType = activityPrize.ActivityPrizeType.TypeName;
                        vms.Amount = activityPrize.Amount;
                        vms.MemberName = GetMemberNameByAccount(dbm.Account);
                        vms.ActivityPrizeName = dbm.Memo;
                    });
                }

                return Optional<List<ActivityPrizeLogListViewModel>>.Ok(vm);
            });
        }

        /// <summary>
        /// 驗證活動名稱是否重複
        /// </summary>
        /// <param name="title">活動名稱</param>
        /// <returns></returns>
        public VOptional<bool> HasPrizeTitle(string title)
        {
            var prizeTitle = activityPrizeTitleDataAccess.QueryByCondition(m => m.Title == title).SingleOrDefault();
            bool result = (prizeTitle == null ? true : false);

            return VOptional<bool>.Ok(result);
        }

        public Optional<string> DeleteTitle(Guid guid)
        {
            return logger.Transaction(() =>
            {
                ActivityPrizeTitle title = activityPrizeTitleDataAccess.QueryByCondition(x => x.GUID == guid).Single();

                activityPrizeTitleDataAccess.Delete(title);

                return Optional<string>.Ok("PrizeTitle has been deleted");
            });
        }

        public Optional<string> DeletePrize(Guid guid)
        {
            return logger.Transaction(() =>
            {
                ActivityPrize prize = activityPrizeDataAccess.QueryByCondition(x => x.GUID == guid).Single();

                activityPrizeDataAccess.Delete(prize);

                return Optional<string>.Ok("Prize has been deleted");
            });
        }

        public Optional<string> DeleteRule(int id)
        {
            return logger.Transaction(() =>
            {
                ActivityPrizeRule rule = activityPrizeRuleDataAccess.QueryByCondition(x => x.Id == id).Single();

                activityPrizeRuleDataAccess.Delete(rule);

                return Optional<string>.Ok("PrizeRule has been deleted");
            });
        }

        /// <summary>
        /// init add device view model with admin user
        /// </summary>
        /// <returns></returns>
        public Optional<ActivityPrizeCreateRuleViewModel> InitRuleAdd()
        {
            return logger.TryCatch(() =>
            {
                return InitRuleAdd(new ActivityPrizeCreateRuleViewModel());
            });
        }

        public Optional<ActivityPrizeCreateRuleViewModel> InitRuleAdd(ActivityPrizeCreateRuleViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                vm.TitleList = GetTitleListData();
                vm.ActivityPrizeList = GetActivityPrizeListData();
                return Optional<ActivityPrizeCreateRuleViewModel>.Ok(vm);
            });
        }

        /// <summary>
        /// init add device view model with admin user
        /// </summary>
        /// <returns></returns>
        public Optional<ActivityPrizeCreatePrizeViewModel> InitPrizeAdd()
        {
            return logger.TryCatch(() =>
            {
                return InitPrizeAdd(new ActivityPrizeCreatePrizeViewModel());
            });
        }

        public Optional<ActivityPrizeCreatePrizeViewModel> InitPrizeAdd(ActivityPrizeCreatePrizeViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                vm.TypeName = GetTypeNameByTypeId((int)ActivityPrizeTypeName.Gift); //送禮
                vm.CurrencyList = GetCurrencyListData();
                vm.PrizeList = GetPrizeListData();
                return Optional<ActivityPrizeCreatePrizeViewModel>.Ok(vm);
            });
        }

        public Optional<ActivityPrizeCreatePrizeViewModel> InitPointAdd()
        {
            return logger.TryCatch(() =>
            {
                return InitPointAdd(new ActivityPrizeCreatePrizeViewModel());
            });
        }

        public Optional<ActivityPrizeCreatePrizeViewModel> InitPointAdd(ActivityPrizeCreatePrizeViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                vm.TypeName = GetTypeNameByTypeId((int)ActivityPrizeTypeName.Point); //贈點
                vm.CurrencyList = GetCurrencyListData();
                vm.PrizeList = GetPrizeListData();
                return Optional<ActivityPrizeCreatePrizeViewModel>.Ok(vm);
            });
        }

        /// <summary>
        /// init add device view model with admin user
        /// </summary>
        /// <returns></returns>
        public Optional<ActivityPrizeCreateTitleViewModel> InitAttributeAdd()
        {
            return logger.TryCatch(() =>
            {
                return InitAttributeAdd(new ActivityPrizeCreateTitleViewModel());
            });
        }

        public Optional<ActivityPrizeCreateTitleViewModel> InitAttributeAdd(ActivityPrizeCreateTitleViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                vm.AttributeList = GetAttributeListData();
                return Optional<ActivityPrizeCreateTitleViewModel>.Ok(vm);
            });
        }

        private List<SelectListItem> GetAttributeListData()
        {

            var attributeList = activityPrizeAttributeDataAccess.QueryByCondition(x => true).ToList();

            List<SelectListItem> initSelectList = new List<SelectListItem>();

            initSelectList.AddRange(attributeList.Select(l => new SelectListItem()
            {
                Value = l.Id.ToString(),
                Text = l.AttributeName
            }));

            return initSelectList;
        }

        private List<SelectListItem> GetTitleListData()
        {

            var titleList = activityPrizeTitleDataAccess.QueryByCondition(x => true).OrderByDescending(x => x.StartDateTime).ToList();

            List<SelectListItem> initSelectList = new List<SelectListItem>();

            initSelectList.AddRange(titleList.Select(l => new SelectListItem()
            {
                Value = l.Id.ToString(),
                Text = l.Title + " ( " + l.StartDateTime.ToString("yyyy/MM/dd") + " - " + l.DueDateTime.ToString("yyyy/MM/dd") + " )"
            }));

            return initSelectList;
        }

        internal List<SelectListItem> GetActivityPrizeListData()
        {
            var prizeList = activityPrizeDataAccess.QueryByCondition(x => true).ToList();

            List<SelectListItem> initSelectList = new List<SelectListItem>();

            initSelectList.AddRange(prizeList.Select(l => new SelectListItem()
            {
                Value = l.Id.ToString(),
                Text = l.ActivityPrizeType.TypeName + " - " + GetActivityPrizeDetail(l.GUID)
            }));

            return initSelectList;
        }

        private List<SelectListItem> GetTypeListData()
        {
            activityPrizeTypeDataAccess = new GenericDataAccess<ActivityPrizeType>(unitofWork);

            var typeList = activityPrizeTypeDataAccess.QueryByCondition(x => true).ToList();

            List<SelectListItem> initSelectList = new List<SelectListItem>();

            initSelectList.AddRange(typeList.Select(l => new SelectListItem()
            {
                Value = l.Id.ToString(),
                Text = l.TypeName
            }));

            return initSelectList;
        }

        private List<SelectListItem> GetCurrencyListData()
        {
            currencyDataAccess = new GenericDataAccess<Currency>(unitofWork);

            var currencyList = currencyDataAccess.QueryByCondition(x => true).ToList();

            var locactionSelectList = InitSelectList();

            locactionSelectList.AddRange(currencyList.Select(l => new SelectListItem()
            {
                Value = l.CurrencyId.ToString(),
                Text = l.Type
            }));

            return locactionSelectList;
        }

        private List<SelectListItem> GetPrizeListData()
        {
            var prizeList = prizeDataAccess.QueryByCondition(x => true).ToList();
            var virtualPrizeList = virtualPrizeDataAccess.QueryByCondition(x => true).ToList();

            var locactionSelectList = InitSelectList();

            locactionSelectList.AddRange(prizeList.Select(l => new SelectListItem()
            {
                Value = l.GUID.ToString(),
                Text = "實體獎 : " + l.Title + " - " + l.Name
            }));

            locactionSelectList.AddRange(virtualPrizeList.Select(l => new SelectListItem()
            {
                Value = l.GUID.ToString(),
                Text = "虛擬獎 :" + l.Title + " - " + l.Name
            }));

            return locactionSelectList;
        }

        private List<SelectListItem> InitSelectList()
        {
            List<SelectListItem> initSelectList = new List<SelectListItem>();
            initSelectList.Add(new SelectListItem() { Value = "", Text = "無" });

            return initSelectList;
        }

        internal string GetActivityPrizeDetail(Guid activityguid)
        {
            string prizeName = null;
            string attribute = null;
            var activityPrize = activityPrizeDataAccess.QueryByCondition(x => x.GUID == activityguid).SingleOrDefault();

            if (activityPrize.PrizeGUID == null && activityPrize.CurrencyId != null)
                return GetCurrencyName(activityPrize.CurrencyId.Value) + "次數增加" + activityPrize.Amount + "次";

            bool isVirtual = GetIsVirtual(activityPrize.PrizeGUID.Value);

            if (!isVirtual)
            {
                prizeName = GetPrizeByGUID(activityPrize.PrizeGUID.Value).Name;
                attribute = GetPrizeByGUID(activityPrize.PrizeGUID.Value).PrizeAttribute.AttributeName;
            }
            if (isVirtual)
            {
                prizeName = GetVirtualPrizeByGUID(activityPrize.PrizeGUID.Value).Name;
                attribute = GetVirtualPrizeByGUID(activityPrize.PrizeGUID.Value).PrizeAttribute.AttributeName;
            }
            return " ( " + attribute + " ) " + prizeName + " - " + activityPrize.Amount + " 個";
        }

        private Prize GetPrizeByGUID(Guid guid)
        {
            var prize = prizeDataAccess.QueryByCondition(x => x.GUID == guid).SingleOrDefault();
            return prize;
        }

        private VirtualPrize GetVirtualPrizeByGUID(Guid guid)
        {
            var virtualPrize = virtualPrizeDataAccess.QueryByCondition(x => x.GUID == guid).SingleOrDefault();
            return virtualPrize;
        }

        private string GetMemberNameByAccount(string account)
        {
            string memberName = memberDataAccess.QueryByCondition(x => x.Account == account).Select(x => x.Name).SingleOrDefault();
            return memberName;
        }

        private string GetTitleNameByTitleId(int titleId)
        {
            string prizeTitle = activityPrizeTitleDataAccess.QueryByCondition(x => x.Id == titleId).Select(x => x.Title).SingleOrDefault();
            return prizeTitle;
        }

        private int GetTypeIdByTypeName(string typeName)
        {
            activityPrizeTypeDataAccess = new GenericDataAccess<ActivityPrizeType>(unitofWork);
            int typeId = activityPrizeTypeDataAccess.QueryByCondition(x => x.TypeName == typeName).Select(x => x.Id).SingleOrDefault();
            return typeId;
        }

        private string GetTypeNameByTypeId(int typeId)
        {
            activityPrizeTypeDataAccess = new GenericDataAccess<ActivityPrizeType>(unitofWork);
            string typeName = activityPrizeTypeDataAccess.QueryByCondition(x => x.Id == typeId).Select(x => x.TypeName).SingleOrDefault();
            return typeName;
        }

        public void Dispose()
        {
            if (activityPrizeDataAccess != null)
            {
                activityPrizeDataAccess.Dispose();
            }
        }
    }
}
