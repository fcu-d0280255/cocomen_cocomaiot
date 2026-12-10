using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.MemberMessageBusiness.ViewModels;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Binodata.IoT.Library.Format.DateFormat;
using System.Web.Mvc;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.IssueTicketBusiness.ViewModels;
using System.Web.Configuration;
using Binodata.ClawDevice.Management.Business.CoreBusiness.PhotoBusiness.ViewModel;
using Cocoma.ClawApp.Business.ViewModels.Web;
using Cocoma.ClawApp.Business.Common.Web;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberMessageBusiness
{
    public class MemberMessageServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<MemberMessage> dataAccess = null;
        private GenericDataAccess<ActivityPrizeTitle> activityPrizeTitleDataAccess = null;
        private GenericDataAccess<Member.Entities.Member> memberDataAccess = null;
        private GenericDataAccess<IssueTicket> issueDataAccess = null;
        private GenericDataAccess<BroadCastRead> broadCastDataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        private static string timeZone = null;
        string picPath = WebConfigurationManager.AppSettings["FTPpath"];
        string messagepath = null;
        string issuepath = null;
        private string account = null;

        public MemberMessageServant()
        {
            InitDataAccess();
            messagepath = "http://" + picPath + "/upload/Message/";
            issuepath = "http://" + picPath + "/upload/Issue/";
        }
        public MemberMessageServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
            messagepath = "http://" + picPath + "/upload/Message/";
            issuepath = "http://" + picPath + "/upload/Issue/";
        }

        public MemberMessageServant(string cellphone)
        {
            InitDataAccess();
            account = cellphone;
            timeZone = "Taipei";
            messagepath = "http://" + picPath + "/upload/Message/";
            issuepath = "http://" + picPath + "/upload/Issue/";
        }
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<MemberMessage>(unitofWork);
            memberDataAccess = new GenericDataAccess<Member.Entities.Member>(unitofWork);
            activityPrizeTitleDataAccess = new GenericDataAccess<ActivityPrizeTitle>(unitofWork);
            issueDataAccess = new GenericDataAccess<IssueTicket>(unitofWork);
            broadCastDataAccess = new GenericDataAccess<BroadCastRead>(unitofWork);
        }

        /// <summary>
        /// 會員站內信列表(For Web)
        /// </summary>
        /// <returns></returns>
        public Optional<List<MemberMessageListViewModel>> List()
        {
            return logger.Transaction(() =>
            {
                IQueryable<MemberMessage> query = dataAccess.QueryByCondition(x => x.Account != null).OrderByDescending(x => x.Id).Take(200); //只顯示單獨發送的站內信
                
                return Optional<List<MemberMessageListViewModel>>.Ok(this._List(query));
            });
        }

        public Optional<List<MemberMessageListViewModel>> MemberSearch(MemberMessageSearchViewModel request)
        {
            return logger.Transaction(() =>
            {
                IQueryable<MemberMessage> query = dataAccess.QueryByCondition(x => (request.Account != null ? x.Account == request.Account : true)
                && x.CreateDateTime > request.StartTime && x.CreateDateTime < request.EndTime);

                return Optional<List<MemberMessageListViewModel>>.Ok(this._List(query));
            });
        }

        public List<MemberMessageListViewModel> _List(IQueryable<MemberMessage> query)
        {
            List<MemberMessageListViewModel> vm = new List<MemberMessageListViewModel>();

            if (query != null)
            {
                vm = AutoMapperInstance.ConvertList<MemberMessage, MemberMessageListViewModel>(query, (dbm, vms) =>
                {
                    vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone);
                    vms.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.UpdateDateTime, timeZone);
                    vms.ActivityPrizeTitle = GetActivityPrizeTitleByGUID(dbm.ActivityPrizeGUID.Value);
                });
            }
            return vm;
        }

        public Optional<MemberMessageDetailViewModel> Detail(long id)
        {
            return logger.Transaction(() =>
            {
                var memberMessage = dataAccess.QueryByCondition(x => x.Id == id).SingleOrDefault();
                MemberMessageDetailViewModel vm = new MemberMessageDetailViewModel();

                if (memberMessage != null)
                {
                    vm = AutoMapperInstance.ConvertModel<MemberMessage, MemberMessageDetailViewModel>(memberMessage);
                    vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.CreateDateTime, timeZone);
                    vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.UpdateDateTime, timeZone);
                    vm.Photos = memberMessage.Picture.Select(m => new Photo { Id = m.Id, FileName = m.FileName, Src = messagepath + m.FileName }).ToList();
                }

                return Optional<MemberMessageDetailViewModel>.Ok(vm);
            });
        }

        

        private string GetActivityPrizeTitleByGUID(Guid guid)
        {
            var prize = activityPrizeTitleDataAccess.QueryByCondition(x => x.GUID == guid).SingleOrDefault();
            if (prize != null)
            {
                return prize.Title;
            }
            return "";
        }

        /// <summary>
        /// 會員站內信列表(For API)
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public Optional<List<MemberMessageListApiViewModel>> List(string account, string timeZone)
        {
            return logger.Transaction(() =>
            {
                IQueryable<MemberMessage> query = dataAccess.QueryByCondition(x => x.Account == account).OrderByDescending(X => X.CreateDateTime);

                List<MemberMessageListApiViewModel> vm = new List<MemberMessageListApiViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<MemberMessage, MemberMessageListApiViewModel>(query, (dbm, vms) =>
                    {
                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone).Regular();
                        vms.PicUrl = dbm.Picture.Select(m => messagepath + m.FileName);
                    });
                }

                return Optional<List<MemberMessageListApiViewModel>>.Ok(vm);
            });
        }

        public Optional<ListResult<MemberChattingListViewModel>> ChattingList(int amount)
        {
            return logger.Transaction(() =>
            {
                
                var cocomaquery = dataAccess.QueryByCondition(x => x.Account == account);
                var userquery = issueDataAccess.QueryByCondition(x => x.MemberAccount == account);
                var broadcastquery = dataAccess.QueryByCondition(x => x.Account == "00000000");
                List<MemberChattingListViewModel> CocomaList = new List<MemberChattingListViewModel>();
                List<MemberChattingListViewModel> UserList = new List<MemberChattingListViewModel>();
                List<MemberChattingListViewModel> BroadcastList = new List<MemberChattingListViewModel>();

                if (cocomaquery != null)
                {
                    CocomaList = AutoMapperInstance.ConvertList<MemberMessage, MemberChattingListViewModel>(cocomaquery, (dbm, vm) =>
                      {
                          vm.Source = 0;
                          vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, "Taipei");
                          vm.PicUrl = dbm.Picture.Select(m => messagepath + m.FileName);
                      });

                    if (cocomaquery.Where(x => !x.IsRead).Any())
                    {
                        var tempquery = cocomaquery.Where(x => !x.IsRead).ToList();
                        foreach (var item in tempquery)
                        {
                            item.IsRead = true;
                        }
                        dataAccess.Update(tempquery);
                    }
                }

                if (userquery != null)
                {
                    UserList = AutoMapperInstance.ConvertList<IssueTicket, MemberChattingListViewModel>(userquery, (dbm, vm) =>
                     {
                         vm.GUID = dbm.IssueGUID;
                         vm.Account = dbm.MemberAccount;
                         vm.StatusName = dbm.IssueStatus.TypeName;
                         vm.CategoryName = dbm.IssueCategory.CategoryName;
                         vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, "Taipei");
                         vm.PicUrl = dbm.Picture.Select(m => issuepath + m.FileName);
                         vm.Source = 1;
                     });
                }

                if (broadcastquery != null)
                {
                    BroadcastList = AutoMapperInstance.ConvertList<MemberMessage, MemberChattingListViewModel>(broadcastquery, (dbm, vm) =>
                    {
                        vm.Source = 2;
                        vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, "Taipei");
                        vm.PicUrl = dbm.Picture.Select(m => messagepath + m.FileName);
                        vm.IsRead = BroadCastRead(dbm, account);
                    });
                }

                var FinalList = CocomaList.Concat(UserList).Concat(BroadcastList).OrderByDescending(x => x.CreateDateTime).ToList();
                int totalamount = FinalList.Count();
                int currentamount = amount > totalamount ? totalamount : amount;
                bool overunread = FinalList.Skip(currentamount).Where(x => x.Source != 1 && !x.IsRead).Any();

                int position = 0,i = 0;
                foreach (var item in FinalList)
                {
                    i++;
                    if (!item.IsRead && item.Source != 1)
                        position = i;
                }


                ListResult<MemberChattingListViewModel> result = new ListResult<MemberChattingListViewModel>
                {
                    Value = FinalList.Take(currentamount).ToList(),
                    TotalAmount = totalamount,
                    CurrentAmount = currentamount,
                    OverUnRead = overunread,
                    NoReadPosition = position
                };


                return Optional<ListResult<MemberChattingListViewModel>>.Ok(result);
            });
        }

        public bool BroadCastRead(MemberMessage message, string memberaccount)
        {
            if (message.BroadCastRead.All(x => x.Account == memberaccount))
                return true;

            else
            {
                broadCastDataAccess.Add(new BroadCastRead
                {
                    MessageId = message.Id,
                    Account = memberaccount
                });
                return false;
            }

        }

        public Optional<MemberMessageCreateViewModel> InitActivityPrizeAdd()
        {
            return logger.TryCatch(() =>
            {
                return InitActivityPrizeAdd(new MemberMessageCreateViewModel());
            });
        }

        public Optional<MemberMessageCreateViewModel> InitActivityPrizeAdd(MemberMessageCreateByIssueViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                return InitActivityPrizeAdd(new MemberMessageCreateViewModel() { Account = vm.Account });
            });
        }

        public Optional<MemberMessageCreateViewModel> InitActivityPrizeAdd(MemberMessageCreateViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                vm.ActivityPrizeList = GetActivityPrizeListData();
                return Optional<MemberMessageCreateViewModel>.Ok(vm);
            });
        }

        private List<SelectListItem> GetActivityPrizeListData()
        {
            int attribute = (int)ActivityPrizeAttributeName.Message;
            var prizeList = activityPrizeTitleDataAccess.QueryByCondition(x => x.Attribute == attribute && x.ActivityPrizeRule.Count != 0 && x.DueDateTime > DateTime.UtcNow).OrderByDescending(x => x.Id).ToList();

            var PrizeSelectList = InitSelectList();

            PrizeSelectList.AddRange(prizeList.Select(l => new SelectListItem()
            {
                Value = l.GUID.ToString(),
                Text = l.Title + " ( " + l.StartDateTime + /*" - " + l.DueDateTime +*/ " ) "
            }));

            return PrizeSelectList;
        }

        private List<SelectListItem> InitSelectList()
        {
            List<SelectListItem> initSelectList = new List<SelectListItem>();
            initSelectList.Add(new SelectListItem() { Value = Guid.Empty.ToString(), Text = "無" });

            return initSelectList;
        }

        public Optional<string> Create(MemberMessageCreateViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {

                if (vm.Account == "00000000")  //全體會員
                    CreateMessage(vm);
                else  //特定會員
                {
                    var member = memberDataAccess.QueryByCondition(x => x.Account == vm.Account);
                    if (!member.Any())
                        return Optional<string>.Error("查無此會員");

                    CreateMessageByAccount(vm);
                }
               
                    

                return Optional<string>.Ok("Message has been inserted");

            });
        }

        private void CreateMessageByAccount(MemberMessageCreateViewModel vm)
        {
            MemberMessage message = AutoMapperInstance.ConvertModel<MemberMessageCreateViewModel, MemberMessage>(vm);
            message.Creator = user.Account;
            message.Single = true;
            dataAccess.Add(message);
            if (vm.ThumbList != null)
            {
                PhotoRecord.Update(m => vm.ThumbList.Contains(m.Id), entity => entity.MessageId = message.Id);
            }
        }

        private void CreateMessage(MemberMessageCreateViewModel vm)
        {
            MemberMessage message = AutoMapperInstance.ConvertModel<MemberMessageCreateViewModel, MemberMessage>(vm);
            message.Creator = user.Account;
            dataAccess.Add(message);

        }

        /// <summary>
        /// 開啟信件(For API)
        /// </summary>
        /// <returns></returns>
        public Optional<string> UpdateRead(MemberMessageUpdateViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                var message = dataAccess.QueryByCondition(x => x.GUID == vm.GUID.FirstOrDefault()).SingleOrDefault();

                if (message != null)
                {
                    message.IsRead = true;
                    message.UpdateDateTime = DateTime.UtcNow;
                    dataAccess.Update(message);

                    return Optional<string>.Ok("Success");
                }
                return Optional<string>.Error("查無此信件", 414);
            });
        }

        /// <summary>
        /// 隱藏信件(For API)
        /// </summary>
        /// <returns></returns>
        public Optional<string> UpdateHidden(MemberMessageUpdateViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                var query = dataAccess.QueryByCondition(x => true);

                foreach (var item in vm.GUID)
                {
                    var message = query.Where(x => x.GUID == item).SingleOrDefault();

                    if (message == null)
                        return Optional<string>.Error("查無此信件", 414);

                    message.IsHidden = true;
                    message.UpdateDateTime = DateTime.UtcNow;
                    dataAccess.Update(message);
                }
                return Optional<string>.Ok("Success");
            });
        }

        public class ListResult<T> where T : class
        {
            public List<T> Value { get; set; }
            public int TotalAmount { get; set; }
            public int CurrentAmount { get; set; }
            public bool OverUnRead { get; set; }
            public int NoReadPosition { get; set; }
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
