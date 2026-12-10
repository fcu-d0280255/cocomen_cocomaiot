
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.IssueTicketBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Configuration;

namespace Cocoma.ClawApp.Business.CoreBusiness.IssueTicketBusiness
{
    public class IssueTicketServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<IssueTicket> dataAccess = null;
        private GenericDataAccess<Member.Entities.Member> MemberdataAccess = null;
        private GenericDataAccess<MemberMessage> memberMessageDataAccess = null;
        private GenericDataAccess<Picture> PicturedataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        private string ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
        private string filePath = null;
        private string messagePath = null;
        private static string timeZone = null;

        public IssueTicketServant()
        {
            InitDataAccess();
            filePath = "http://" + ftpPath + "/upload/Issue/";
            messagePath = "http://" + ftpPath + "/upload/Message/";
        }
        public IssueTicketServant(UserInfo userInfo)
        {
            InitDataAccess();
            filePath = "http://" + ftpPath + "/upload/Issue/";
            messagePath = "http://" + ftpPath + "/upload/Message/";
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<IssueTicket>(unitofWork);
            MemberdataAccess = new GenericDataAccess<Member.Entities.Member>(unitofWork);
            PicturedataAccess = new GenericDataAccess<Picture>(unitofWork);
            memberMessageDataAccess = new GenericDataAccess<MemberMessage>(unitofWork);
        }


        public Optional<List<IssueTicketListViewModel>> Index(int IssueStatus)
        {
            return logger.Transaction(() =>
            {
                IQueryable<IssueTicket> query = dataAccess.QueryByCondition(x => x.Status == IssueStatus);
                List<IssueTicketListViewModel> vm = new List<IssueTicketListViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<IssueTicket, IssueTicketListViewModel>(query, (dbm, vms) =>
                    {
                        vms.MemberName = GetMemberName(dbm.MemberAccount);
                        vms.CategoryName = dbm.IssueCategory.CategoryName;
                        vms.Status = dbm.IssueStatus.TypeName;
                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone);
                        vms.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.UpdateDateTime.Value, timeZone);
                    });
                }
                return Optional<List<IssueTicketListViewModel>>.Ok(vm);
            });
        }

        public string GetMemberName(string account)
        {
            var memberName = MemberdataAccess.QueryByCondition(x => x.Account == account).Select(x => x.Name).FirstOrDefault();
            return memberName;
        }

        public Optional<List<ChattingHallViewModel>> ChattingHall()
        {
            return logger.Transaction(() =>
            {
                List<ChattingHallViewModel> vm = new List<ChattingHallViewModel>();

                //var query = dataAccess.QueryByCondition(x => true).GroupBy(x => x.MemberAccount, (key, detail) => new {
                //    account = key,
                //    time = detail.Max(x => x.CreateDateTime)
                //});
                vm = dataAccess.QueryByCondition(x => true)
                .Join(dataAccess.QueryByCondition(x => true).GroupBy(x => x.MemberAccount,
                        (key, detail) => new { account = key, time = detail.Max(x => x.CreateDateTime) }),
                    x => new { account = x.MemberAccount, time = x.CreateDateTime },
                    y => new { y.account, y.time },
                    (x, y) => new { issue = x })
                .Join(MemberdataAccess.QueryByCondition(x => true), x => x.issue.MemberAccount, y => y.Account,
                (x, y) => new { x.issue, member = y })
                .GroupJoin(memberMessageDataAccess.QueryByCondition(x => true), x => x.issue.MemberAccount, y => y.Account,
                (x, y) => new { x.issue, x.member, PublicLastReplyDateTime = y.Max(z => z.CreateDateTime) })
                .GroupJoin(dataAccess.QueryByCondition(x => true), x => x.issue.MemberAccount, y => y.MemberAccount,
                (x, y) => new ChattingHallViewModel
                {
                    Id = x.member.MemberId,
                    Account = x.issue.MemberAccount,
                    Content = x.issue.Content,
                    InCharge = x.issue.InCharge,
                    Memo = x.issue.Memo,
                    Name = x.member.Name,
                    UserLastReplyDateTime = x.issue.CreateDateTime,
                    PublicLastReplyDateTime = x.PublicLastReplyDateTime,
                    UnProcessedAmount = y.Where(z => z.Status == 0).Count(),
                    ProcessingAmount = y.Where(z => z.Status == 1).Count()
                }).ToList();

                foreach (var item in vm)
                {
                    item.UserLastReplyDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.UserLastReplyDateTime, "Taipei");
                    item.PublicLastReplyDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.PublicLastReplyDateTime, "Taipei");
                }

                return Optional<List<ChattingHallViewModel>>.Ok(vm.OrderByDescending(x => x.UserLastReplyDateTime).ToList());
            });
        }

        public Optional<ChattingListByAccountViewModel> ChattingDetail(string account)
        {
            bool unproccessedstatuscheck = false;
            bool proccessingstatuscheck = false;
            var member = MemberdataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault();
            ChattingListByAccountViewModel vm = new ChattingListByAccountViewModel
            {
                
                Account = account,
                Name = member.Name,
                MemberId = member.MemberId,
                MemberGuid = (Guid)member.MemberGuid,
                UnproccessedStatusCheck = unproccessedstatuscheck,
                ProccessingStatusCheck = proccessingstatuscheck
            };

            return Optional<ChattingListByAccountViewModel>.Ok(vm);
        }


        public Optional<ChattingListByAccountViewModel> ChattingDetailForAppend(string account, int currentpage)
        {
            int PageSize = 20, totalpage = 0, _currentpage = 1;
            bool unproccessedstatuscheck = false;
            bool proccessingstatuscheck = false;
            var member = MemberdataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault();
            var cocomaquery = memberMessageDataAccess.QueryByCondition(x => x.Account == account);
            var userquery = dataAccess.QueryByCondition(x => x.MemberAccount == account);
            var broadcastquery = memberMessageDataAccess.QueryByCondition(x => x.Account == "00000000");
            List<ChattingDetail> CocomaList = new List<ChattingDetail>();
            List<ChattingDetail> UserList = new List<ChattingDetail>();
            List<ChattingDetail> BroadcastList = new List<ChattingDetail>();

            if (cocomaquery != null)
            {
                CocomaList = AutoMapperInstance.ConvertList<MemberMessage, ChattingDetail>(cocomaquery, (dbm, vms) =>
                {
                    vms.Source = 0;
                    //vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, "Taipei");
                    vms.Photos = dbm.Picture.Select(m => new Photo { Id = m.Id, FileName = m.FileName, Src = messagePath + m.FileName }).ToList();
                });
            }

            if (userquery != null)
            {
                UserList = AutoMapperInstance.ConvertList<IssueTicket, ChattingDetail>(userquery, (dbm, vms) =>
                {
                    vms.GUID = dbm.IssueGUID;
                    vms.StatusName = dbm.IssueStatus.TypeName;
                    //vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, "Taipei");
                    vms.Photos = dbm.Picture.Select(m => new Photo { Id = m.Id, FileName = m.FileName, Src = filePath + m.FileName }).ToList();
                    vms.Source = 1;
                    if (dbm.Status == 0)
                        unproccessedstatuscheck = true;
                    if (dbm.Status == 1 || dbm.Status == 0)
                        proccessingstatuscheck = true;
                });
            }

            if (broadcastquery != null)
            {
                BroadcastList = AutoMapperInstance.ConvertList<MemberMessage, ChattingDetail>(broadcastquery, (dbm, vms) =>
                {
                    vms.Source = 2;
                    //vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, "Taipei");
                    vms.Photos = dbm.Picture.Select(m => new Photo { Id = m.Id, FileName = m.FileName, Src = messagePath + m.FileName }).ToList();
                    vms.IsRead = BroadCastRead(dbm, account);
                });
            }

            var finallist = CocomaList.Concat(UserList).Concat(BroadcastList).OrderByDescending(x => x.CreateDateTime).ToList();

            if (finallist.Count() > 0)
            {
                totalpage = finallist.Count() % PageSize == 0 ? finallist.Count() / PageSize : (finallist.Count() / PageSize) + 1;
                _currentpage = currentpage < 1 ? 1 : totalpage <= currentpage ? totalpage : currentpage;

                finallist = finallist.Skip((_currentpage - 1) * PageSize).Take(PageSize).ToList();
            }

            ChattingListByAccountViewModel vm = new ChattingListByAccountViewModel
            {
                Details = finallist,
                Account = account,
                Name = member.Name,
                MemberId = member.MemberId,
                MemberGuid = (Guid)member.MemberGuid,
                UnproccessedStatusCheck = unproccessedstatuscheck,
                ProccessingStatusCheck = proccessingstatuscheck,
                CurrentPage = _currentpage,
                TotalPage = totalpage
            };

            return Optional<ChattingListByAccountViewModel>.Ok(vm);
        }

        public bool BroadCastRead(MemberMessage message, string memberaccount)
        {
            if (message.BroadCastRead.All(x => x.Account == memberaccount))
                return true;

            else
            {
                return false;
            }

        }

        public Optional<string> UpdateStatus(string account)
        {
            return logger.Transaction(() =>
            {
                var query = dataAccess.QueryByCondition(x => x.MemberAccount == account && x.Status == 0);
                foreach (var item in query)
                {
                    item.Status = 1;
                }
                dataAccess.Update(query.ToList());
                return Optional<string>.Ok("Success !!");
            });
        }

        public Optional<string> FinishStatus(string account)
        {
            return logger.Transaction(() =>
            {
                var query = dataAccess.QueryByCondition(x => x.MemberAccount == account && (x.Status == 1 || x.Status == 0));
                foreach (var item in query)
                {
                    item.Status = 2;
                }
                dataAccess.Update(query.ToList());
                return Optional<string>.Ok("Success !!");
            });
        }

        public Optional<IssueTicketDetailViewModel> Detail(long id)
        {
            return logger.Transaction(() =>
            {
                IssueTicket issueTicket = dataAccess.QueryByCondition(x => x.Id == id).Single();

                var vm = AutoMapperInstance.ConvertModel<IssueTicket, IssueTicketDetailViewModel>(issueTicket);

                vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.CreateDateTime, timeZone);
                vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.UpdateDateTime, timeZone);
                vm.CategoryName = issueTicket.IssueCategory.CategoryName;
                vm.Status = issueTicket.IssueStatus.TypeName;

                IQueryable<Picture> query = PicturedataAccess.QueryByCondition(x => x.IssueId == id);

                if (query != null)
                {
                    vm.Photos = query.Select(m => new Photo { Id = m.Id, FileName = m.FileName }).ToList();

                    foreach (var photo in vm.Photos)
                    {
                        photo.Src = filePath + photo.FileName;

                    }
                }
                return Optional<IssueTicketDetailViewModel>.Ok(vm);
            });
        }

        public Optional<IssueTicketUpdateViewModel> Update(long id)
        {
            return logger.Transaction(() =>
            {
                IssueTicket issue = dataAccess.QueryByCondition(x => x.Id == id).Single();

                var vm = AutoMapperInstance.ConvertModel<IssueTicket, IssueTicketUpdateViewModel>(issue);

                return Optional<IssueTicketUpdateViewModel>.Ok(vm);
            });
        }

        public Optional<string> Update(IssueTicketUpdateViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                IssueTicket issue = dataAccess.QueryByCondition(x => x.Id == vm.Id).Single();
                issue.Status = vm.Status;
                issue.InCharge = vm.InCharge;
                issue.UpdateDateTime = vm.UpdateDateTime;
                dataAccess.Update(issue);
                return Optional<string>.Ok("issue has been updated");

            });
        }

        public Optional<string> CreateIssue(string account, IssueTicketCreateViewModel value)
        {
            return logger.Transaction(() =>
            {
                IssueTicket issueTicket = AutoMapperInstance.ConvertModel<IssueTicketCreateViewModel, IssueTicket>(value);
                issueTicket.MemberAccount = account;
                dataAccess.Add(issueTicket);

                if (value.Photos.Count() != 0)
                {
                    var issueId = dataAccess.QueryByCondition(x => x.IssueGUID == issueTicket.IssueGUID).Select(x => x.Id).First();
                    Picture picture = new Picture();
                    foreach (var photo in value.Photos)
                    {
                        picture.IssueId = issueId;
                        picture.FileName = photo;
                        picture.CreateDateTime = DateTime.UtcNow;
                        PicturedataAccess.Add(picture);
                    }
                }
                return Optional<string>.Ok("Success");
            });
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
