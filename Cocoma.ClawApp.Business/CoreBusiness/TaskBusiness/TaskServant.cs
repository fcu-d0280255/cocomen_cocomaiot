using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Format.DateFormat;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Cocoma.ClawApp.Business.CoreBusiness.TaskBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;

namespace Cocoma.ClawApp.Business.CoreBusiness.TaskBusiness
{
    public class TaskServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<TaskList> dataAccess = null;
        private GenericDataAccess<TaskLog> taskLogDataAccess = null;
        private GenericDataAccess<TaskType> taskTypeDataAccess = null;
        private GenericDataAccess<Member.Entities.Member> memberDataAccess = null;
        private GenericDataAccess<CommTask> commTaskDataAccess = null;
        private GenericDataAccess<VirtualExchangeRecord> virtualExchangeRecordDataAccess = null;
        private GenericDataAccess<ExchangeRecord> exchangeRecordDataAccess = null;
        private GenericDataAccess<ActivityPrize> activityPrizeDataAccess = null;
        private GenericDataAccess<MemberPocket> memberPocketDataAccess = null;
        private GenericDataAccess<Currency> currencyDataAccess = null;
        private GenericDataAccess<Prize> prizeDataAccess = null;
        private GenericDataAccess<VirtualPrize> virtualPrizeDataAccess = null;
        private UserInfo user = null;
        private string account = null;
        private IUnitOfWork unitofWork = null;

        string picPath = WebConfigurationManager.AppSettings["FTPpath"];
        string path = null;

        public TaskServant()
        {
            InitDataAccess();
        }
        public TaskServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
        }
        public TaskServant(string cellphone)
        {
            InitDataAccess();
            account = cellphone;
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<TaskList>(unitofWork);
            taskLogDataAccess = new GenericDataAccess<TaskLog>(unitofWork);
            taskTypeDataAccess = new GenericDataAccess<TaskType>(unitofWork);
            memberDataAccess = new GenericDataAccess<Member.Entities.Member>(unitofWork);
            commTaskDataAccess = new GenericDataAccess<CommTask>(unitofWork);
            virtualExchangeRecordDataAccess = new GenericDataAccess<VirtualExchangeRecord>(unitofWork);
            exchangeRecordDataAccess = new GenericDataAccess<ExchangeRecord>(unitofWork);
            activityPrizeDataAccess = new GenericDataAccess<ActivityPrize>(unitofWork);
            prizeDataAccess = new GenericDataAccess<Prize>(unitofWork);
            virtualPrizeDataAccess = new GenericDataAccess<VirtualPrize>(unitofWork);
        }

        public Optional<List<TaskListViewModel>> List()
        {
            return logger.Transaction(() =>
            {
                IQueryable<TaskList> query = dataAccess.QueryByCondition(x => true);

                List<TaskListViewModel> vm = new List<TaskListViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<TaskList, TaskListViewModel>(query, (dbm, vms) =>
                    {
                        vms.PrizeType = dbm.ActivityPrize.ActivityPrizeType.TypeName;
                        ActivityPrizeServant servanet = new ActivityPrizeServant();
                        vms.PrizeInfo = servanet.GetActivityPrizeDetail(dbm.ActivityPrize.GUID);
                        vms.TaskType = dbm.TaskType.TypeName;
                    });
                }

                return Optional<List<TaskListViewModel>>.Ok(vm);
            });
        }

        /// <summary>
        /// 回傳未完成任務列表(for api)
        /// </summary>
        /// <returns></returns>
        public Optional<List<TaskListApiViewModel>> TaskList()
        {
            return logger.Transaction(() =>
            {
                var logQuery = taskLogDataAccess.QueryByCondition(x => x.Account == account).Select(x => x.TaskId).ToList();
                var query = dataAccess.QueryByCondition(x => !logQuery.Contains(x.Id));

                List<TaskListApiViewModel> vm = new List<TaskListApiViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<TaskList, TaskListApiViewModel>(query, (dbm, vms) =>
                    {
                        vms.PrizeType = dbm.ActivityPrize.ActivityPrizeType.TypeName;
                        ActivityPrizeServant servanet = new ActivityPrizeServant();
                        vms.PrizeInfo = servanet.GetActivityPrizeDetail(dbm.ActivityPrize.GUID);
                        vms.TaskType = dbm.TaskType.TypeName;
                        vms.Status = CheckExchangeStatus(dbm);
                    });
                }

                return Optional<List<TaskListApiViewModel>>.Ok(vm);
            });
        }

        private bool CheckExchangeStatus(TaskList task)
        {
            bool status = false;

            if (task.Type == (int)TaskTypeCode.Upgrade)
                status = CheckUpgrade(task);

            if (task.Type == (int)TaskTypeCode.Play)
                status = CheckPlay(task);

            if (task.Type == (int)TaskTypeCode.Exchange)
                status = CheckExchange(task);

            if (task.Type == (int)TaskTypeCode.Fail)
                status = CheckFail(task);

            return status;
        }

        /// <summary>
        /// 判斷是否達到升級獎勵的要求
        /// </summary>
        /// <param name="account"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private bool CheckUpgrade(TaskList task)
        {
            var memberCumNum = memberDataAccess.QueryByCondition(x => x.Account == account).Single().CumNum;
            if (memberCumNum >= task.Count)
                return true;
            return false;
        }

        /// <summary>
        /// 判斷是否達到遊玩次數的要求
        /// </summary>
        /// <param name="account"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private bool CheckPlay(TaskList task)
        {
            var memberPlayNum = commTaskDataAccess.QueryByCondition(x => x.MemberAccount == account && x.Status == (int)CommTaskType.Success).Count();
            if (memberPlayNum >= task.Count)
                return true;
            return false;
        }

        /// <summary>
        /// 判斷是否達到領獎次數的要求
        /// </summary>
        /// <param name="account"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private bool CheckExchange(TaskList task)
        {
            var exchangeNum = exchangeRecordDataAccess.QueryByCondition(x => x.Account == account && x.ContactName != null && x.ContactPhone != null && x.ContactAddress != null).Count();
            exchangeNum += virtualExchangeRecordDataAccess.QueryByCondition(x => x.Account == account).Count();
            if (exchangeNum >= task.Count)
                return true;
            return false;
        }


        /// <summary>
        /// 判斷是否達到失敗次數的要求
        /// </summary>
        /// <param name="account"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private bool CheckFail(TaskList task)
        {
            var memberPlayNum = commTaskDataAccess.QueryByCondition(x => x.MemberAccount == account && x.Status == (int)CommTaskType.Success && x.Result == "0").Count();
            if (memberPlayNum >= task.Count)
                return true;
            return false;
        }

        public Optional<string> Create(TaskCreateViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                TaskList task = AutoMapperInstance.ConvertModel<TaskCreateViewModel, TaskList>(vm);
                dataAccess.Add(task);
                return Optional<string>.Ok("Task has been inserted");
            });
        }

        /// <summary>
        /// 領取任務完成獎勵(for api)
        /// </summary>
        /// <returns></returns>
        public Optional<BasicPrizeViewModel> ExchangeTask(TaskExchangeViewModel vm)
        {
            return logger.Transaction(() =>
            {
                var task = dataAccess.QueryByCondition(x => x.GUID == vm.GUID).Single();

                if (CheckExchangeStatus(task))
                {
                    var result = ExchangePrize(task);
                    return Optional<BasicPrizeViewModel>.Ok(result);
                }

                return Optional<BasicPrizeViewModel>.Error("未符合領取條件");
            });
        }

        private BasicPrizeViewModel ExchangePrize(TaskList task)
        {
            BasicPrizeViewModel vm = new BasicPrizeViewModel();

            var memberId = memberDataAccess.QueryByCondition(x => x.Account == account).Single().MemberId;
            var prize = activityPrizeDataAccess.QueryByCondition(X => X.Id == task.ActivityPrizeId).Single();

            if (prize.Type == (int)ActivityPrizeTypeName.Point)
                vm = ExchangePointPrize(prize, memberId);

            if (prize.Type == (int)ActivityPrizeTypeName.Gift)
                vm = ExchangeGiftPrize(prize, memberId);

            taskLogDataAccess.Add(new TaskLog() { LogId = DateTime.UtcNow.Ticks.ToString(), TaskId = task.Id, Account = account, CreateDateTime = DateTime.UtcNow, Memo = vm.Message});

            return vm;
        }

        private BasicPrizeViewModel ExchangePointPrize(ActivityPrize activityPrize, long memberId)
        {
            BasicPrizeViewModel vm = new BasicPrizeViewModel();
            memberPocketDataAccess = new GenericDataAccess<MemberPocket>(unitofWork);

            int currencyId = activityPrize.CurrencyId.Value;
            int amount = activityPrize.Amount;

            MemberPocket pocket = memberPocketDataAccess.QueryByCondition(x => x.MemberId == memberId && x.CurrencyId == currencyId).Single();
            pocket.Amount += amount;
            memberPocketDataAccess.Update(pocket);
            
           var currencyName = GetCurrencyName(currencyId);
            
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

        private BasicPrizeViewModel ExchangeGiftPrize(ActivityPrize activityPrize, long memberId)
        {
            BasicPrizeViewModel vm = new BasicPrizeViewModel();
            Guid prizeGUID = activityPrize.PrizeGUID.Value;
            var isVirtual = GetIsVirtual(prizeGUID); //判斷是否為虛擬兌換券

            if (isVirtual)
                vm = GetVirtualPrizeResult(activityPrize.Id, prizeGUID);

            if (!isVirtual)
                vm = GetPrizeResult(activityPrize.Id, prizeGUID);

            return vm;
        }

        private bool GetIsVirtual(Guid guid)
        {
            Prize prize = prizeDataAccess.QueryByCondition(x => x.GUID == guid).SingleOrDefault();
            if (prize == null)
                return true;
            return false;
        }

        private BasicPrizeViewModel GetVirtualPrizeResult(long activityPrizeId, Guid prizeGUID)
        {
            BasicPrizeViewModel vm = new BasicPrizeViewModel();
            VirtualPrize prize = virtualPrizeDataAccess.QueryByCondition(x => x.GUID == prizeGUID).FirstOrDefault();
            var taskType = (int)VirtualExchangeRecordTypeCode.Task;

            VirtualExchangeRecord data = new VirtualExchangeRecord
            {
                GUID = Guid.NewGuid(),
                Account = account,
                PrizeId = prize.Id,
                Memo = "Task"+ prize.Name,
                CreateDateTime = DateTime.UtcNow,
                UpdateDateTime = DateTime.UtcNow,
                Type = taskType
            };

            VirtualExchangeAccessRecord.Create(data);
            prize.Inventory -= 1;
            virtualPrizeDataAccess.Update(prize);

            vm.Prize = GetVirtualPrizeDetail(prize);
            vm.Message = "虛擬兌換券";

            return vm;
        }

        private BasicPrizeApiViewModel GetVirtualPrizeDetail(VirtualPrize prize)
        {
            BasicPrizeApiViewModel vm = new BasicPrizeApiViewModel();
            vm = AutoMapperInstance.ConvertModel<VirtualPrize, BasicPrizeApiViewModel>(prize);
            vm.PicUrl = prize.Picture.Select(m => path + m.FileName);
            vm.IsExchange = true;
            return vm;
        }

        private BasicPrizeViewModel GetPrizeResult(long activityPrizeId, Guid prizeGUID)
        {
            BasicPrizeViewModel vm = new BasicPrizeViewModel();
            Prize prize = prizeDataAccess.QueryByCondition(x => x.GUID == prizeGUID).FirstOrDefault();

            ExchangeRecord data = new ExchangeRecord
            {
                GUID = Guid.NewGuid(),
                Account = account,
                PrizeId = prize.Id,
                Memo = "Task",
                CreateDateTime = DateTime.UtcNow,
                UpdateDateTime = DateTime.UtcNow,
                PrizeName = prize.Name
            };
            ExchangeAccessRecord.Create(data);
            prize.Inventory -= 1;
            prizeDataAccess.Update(prize);

            vm.Prize = GetPrizeDetail(prize);
            vm.Message = "實體獎品";

            return vm;
        }

        private BasicPrizeApiViewModel GetPrizeDetail(Prize prize)
        {
            BasicPrizeApiViewModel vm = new BasicPrizeApiViewModel();
            vm = AutoMapperInstance.ConvertModel<Prize, BasicPrizeApiViewModel>(prize);
            vm.PicUrl = prize.Picture.Select(m => path + m.FileName);
            vm.IsExchange = true;
            return vm;
        }

        /// <summary>
        /// init add device view model with admin user
        /// </summary>
        /// <returns></returns>
        public Optional<TaskCreateViewModel> InitTaskAdd()
        {
            return logger.TryCatch(() =>
            {
                return InitTaskAdd(new TaskCreateViewModel());
            });
        }

        public Optional<TaskCreateViewModel> InitTaskAdd(TaskCreateViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                vm.TypeList = GetTypeListData();
                ActivityPrizeServant servant = new ActivityPrizeServant();
                vm.ActivityPrizeList = servant.GetActivityPrizeListData();
                return Optional<TaskCreateViewModel>.Ok(vm);
            });
        }

        private List<SelectListItem> GetTypeListData()
        {
            var typeList = taskTypeDataAccess.QueryByCondition(x => true).ToList();

            List<SelectListItem> initSelectList = new List<SelectListItem>();

            initSelectList.AddRange(typeList.Select(l => new SelectListItem()
            {
                Value = l.Id.ToString(),
                Text = l.TypeName
            }));

            return initSelectList;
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
