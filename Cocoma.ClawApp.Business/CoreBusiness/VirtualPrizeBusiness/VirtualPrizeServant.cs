using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Helper;
using Binodata.Libary.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualPrizeBusiness.ViewModels;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Transactions;
using System.Collections.Generic;
using Cocoma.ClawApp.Business.ViewModels.Mall;
using Cocoma.ClawApp.Business.CoreBusiness.Service;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualPrizeBusiness
{
    public class VirtualPrizeServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<VirtualPrize> dataAccess = null;
        private GenericDataAccess<Prize> prizeDataAccess = null;
        private GenericDataAccess<PrizeRule> PrizeRuledataAccess = null;
        private GenericDataAccess<Picture> PicturedataAccess = null;
        private GenericDataAccess<Client> ClientdataAccess = null;
        private GenericDataAccess<Manager> managerDataAccess = null;
        private GenericDataAccess<Member.Entities.Member> memberDataAccess = null;
        private GenericDataAccess<ExchangeStatus> ExchangeStatusdataAccess = null;
        private GenericDataAccess<ExchangeType> ExchangeTypedataAccess = null;
        private GenericDataAccess<VirtualExchangeType> virtualTypeDataAccess = null;
        private GenericDataAccess<VirtualExchangeRecord> virtualexchangerecorddataAccess = null;
        private GenericDataAccess<ExchangeRecord> exchangeDataAccess = null;
        private GenericDataAccess<View_VirtualExchangeRecord> view_virtualexchangerecord = null;
        private GenericDataAccess<PrizeBundleInfo> prizeBundleInfoDataAccess = null;
        private GenericDataAccess<PrizeBundleRelationship> prizeBundleRelationshipDataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        private static string timeZone = null;
        private string ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
        private string filePath = null;

        public VirtualPrizeServant()
        {
            InitDataAccess();
            filePath = "http://" + ftpPath + "/upload/Prize/";
        }
        public VirtualPrizeServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
            filePath = "http://" + ftpPath + "/upload/Prize/";
        }
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<VirtualPrize>(unitofWork);
            prizeDataAccess = new GenericDataAccess<Prize>(unitofWork);
            PicturedataAccess = new GenericDataAccess<Picture>(unitofWork);
            ClientdataAccess = new GenericDataAccess<Client>(unitofWork);
            managerDataAccess = new GenericDataAccess<Manager>(unitofWork);
            memberDataAccess = new GenericDataAccess<Member.Entities.Member>(unitofWork);
            ExchangeStatusdataAccess = new GenericDataAccess<ExchangeStatus>(unitofWork);
            ExchangeTypedataAccess = new GenericDataAccess<ExchangeType>(unitofWork);
            virtualTypeDataAccess = new GenericDataAccess<VirtualExchangeType>(unitofWork);
            PrizeRuledataAccess = new GenericDataAccess<PrizeRule>(unitofWork);
            virtualexchangerecorddataAccess = new GenericDataAccess<VirtualExchangeRecord>(unitofWork);
            exchangeDataAccess = new GenericDataAccess<ExchangeRecord>(unitofWork);
            view_virtualexchangerecord = new GenericDataAccess<View_VirtualExchangeRecord>(unitofWork);
            prizeBundleInfoDataAccess = new GenericDataAccess<PrizeBundleInfo>(unitofWork);
            prizeBundleRelationshipDataAccess = new GenericDataAccess<PrizeBundleRelationship>(unitofWork);
        }

        public Optional<List<VirtualPrizeListViewModel>> List(long clientId)
        {
            return logger.Transaction(() =>
            {
                var virtualAttribute = (int)PrizeAttributeName.Virtual;

                IQueryable<VirtualPrize> query = dataAccess.QueryByCondition(x => x.AttributeId == virtualAttribute && x.DueDateTime > DateTime.UtcNow).OrderByDescending(x => x.CreateDateTime);

                List<VirtualPrizeListViewModel> vm = new List<VirtualPrizeListViewModel>();

                if (query != null)
                {

                    var client = ClientdataAccess.QueryByCondition(x => x.ClientId == clientId).Single();

                    if (client.ClientType == 2) //特約商
                    {
                        query = query.Where(x => x.ClientGUID == client.ClientGUID);
                    }

                    vm = AutoMapperInstance.ConvertList<VirtualPrize, VirtualPrizeListViewModel>(query, (dbm, vms) =>
                    {
                        vms.ClientName = GetClientNameByGUID(dbm.ClientGUID);
                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone);
                        vms.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.UpdateDateTime.Value, timeZone);
                        vms.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.DueDateTime.Value, timeZone);
                        GetNewsPic(dbm, vms);
                        vms.Attribute = dbm.PrizeAttribute.AttributeName;
                        vms.PrizeRuleType = dbm.PrizeRule.PrizeRuleType.TypeName;
                    });
                }

                return Optional<List<VirtualPrizeListViewModel>>.Ok(vm);
            });
        }

        public VirtualCategorySelectViewModel VirtualPrizeItem()
        {

            List<SelectListItem> prizelist = new List<SelectListItem>();
            var query = virtualexchangerecorddataAccess.QueryByCondition(x =>
                        x.VirtualExchangeRecordDetail != null
                        && x.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Arrival
                        && x.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Overtime
                        && x.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.ApprovedCancel
                        && x.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Reject
                        && x.VirtualExchangeRecordDetail.Type != (int)ExchangeTypeName.PickUpYouself
                        && x.VirtualExchangeRecordDetail.Type != (int)ExchangeTypeName.SerialNumber
                        && x.Account != "0000000000"
                        && x.VirtualExchangeRecordDetail.IsRecycle == false);

            if (query != null)
            {
                prizelist = query.GroupBy(x => x.PrizeId, (key, detail) => new { PrizeId = key })
                     .Join(dataAccess.QueryByCondition(x => true), e => e.PrizeId, p => p.Id,
                     (e, p) => new { p.GUID, PrizeName = p.Name })
                     .Select(x => new SelectListItem
                     {
                         Value = x.GUID.ToString(),
                         Text = x.PrizeName
                     }).ToList();

            }

            var entity_query = exchangeDataAccess.QueryByCondition(x =>
                  x.Status != (int)ExchangeStatusTypeCode.Arrival
               && x.Status != (int)ExchangeStatusTypeCode.Overtime
               && x.Status != (int)ExchangeStatusTypeCode.ApprovedCancel
               && x.Status != (int)ExchangeStatusTypeCode.Reject
               && x.Type != (int)ExchangeTypeName.PickUpYouself
               && x.Type != (int)ExchangeTypeName.SerialNumber
               && x.IsRecycle == false
               && x.Prize.AttributeId == 1);

            if (entity_query != null)
            {
                var templist = entity_query.GroupBy(x => x.PrizeId, (key, detail) => new { prizeid = key })
                    .Join(prizeDataAccess.QueryByCondition(x => true), e => e.prizeid, p => p.Id,
                    (e, p) => new { p.GUID, PrizeName = p.Name })
                    .Select(x => new SelectListItem
                    {
                        Value = x.GUID.ToString(),
                        Text = x.PrizeName
                    }).ToList();
                prizelist = prizelist.Concat(templist).ToList();
            }

            VirtualCategorySelectViewModel vm = new VirtualCategorySelectViewModel
            {
                Prize = prizelist,
                Status = StatusList(),
                InnerStatus = InnerStatusList()
            };


            return vm;
        }

        public Optional<List<View_VirtualRecordListViewModel>> CheckedList(string[] check, long[] status, int[] innerstatus, bool? spacecancel)
        {
            return logger.Transaction(() =>
            {

                List<Guid> prizeguid = new List<Guid>();
                List<long> statusid = new List<long>();
                List<int> innerstatusid = new List<int>();

                bool nochecked = true;
                bool nostatus = true;
                bool noinnerstatus = true;
                List<View_VirtualRecordListViewModel> vm = new List<View_VirtualRecordListViewModel>();

                if (check != null)
                {
                    foreach (var item in check)
                    {
                        prizeguid.Add(Guid.Parse(item));
                    }
                    nochecked = false;
                }

                if (status != null)
                {
                    foreach (var item in status)
                    {
                        statusid.Add((Int64)item);
                    }
                    nostatus = false;
                }

                if (innerstatus != null)
                {
                    foreach (var item in innerstatus)
                    {
                        innerstatusid.Add(item);
                    }
                    noinnerstatus = false;
                }

                vm = view_virtualexchangerecord.QueryByCondition(x =>
                         x.Status != (int)ExchangeStatusTypeCode.Arrival
                         && x.Status != (int)ExchangeStatusTypeCode.Overtime
                         && x.Status != (int)ExchangeStatusTypeCode.ApprovedCancel
                         && x.Status != (int)ExchangeStatusTypeCode.Reject
                         && x.Type != (int)ExchangeTypeName.PickUpYouself
                         && x.Type != (int)ExchangeTypeName.SerialNumber
                         && x.Account != "0000000000"
                         && x.IsRecycle == false)

                 .Where(x => spacecancel == true ? x.ContactAddress != null : true)

                .Where(x => nostatus ? true : statusid.Contains((long)x.Status))

                .Where(x => noinnerstatus ? true : innerstatusid.Contains((int)x.InnerStatus))

                .Join(dataAccess.QueryByCondition(x => nochecked ? true : prizeguid.Contains(x.GUID)), e => e.PrizeId, p => p.Id,
                (e, p) => new { exchange = e, prize = p })

                .Join(ClientdataAccess.QueryByCondition(x => true), p => p.prize.ClientGUID, c => c.ClientGUID,
                (p, c) => new { exchange1 = p.exchange, prize1 = p.prize, client = c })

               .Join(ExchangeStatusdataAccess.QueryByCondition(x => true),
                e => e.exchange1.Status, s => s.ExchangeStatusId,
                (e, s) => new { exchange2 = e.exchange1, prize2 = e.prize1, client2 = e.client, status = s })

                .Join(ExchangeTypedataAccess.QueryByCondition(x => true),
                e => e.exchange2.Type, t => t.ExchangeTypeId,
                (e, t) => new { exchange3 = e.exchange2, prize3 = e.prize2, client3 = e.client2, status3 = e.status, type = t })

                .Join(virtualTypeDataAccess.QueryByCondition(x => true), e => e.exchange3.GetSource, vt => vt.Id,
                (e, vt) => new { finalexchange = e.exchange3, finalprize = e.prize3, finalclient = e.client3, finalstaus = e.status3, finaltype = e.type, finalvirtualtype = vt })

                .Select(x => new View_VirtualRecordListViewModel
                {
                    Id = (long)x.finalexchange.Id,
                    GUID = x.finalexchange.GUID,
                    Account = x.finalexchange.Account,
                    PrizeTitle = x.finalprize.Title,
                    PrizeName = x.finalprize.Name,
                    PrizeType = x.finalvirtualtype.TypeName,
                    CreateDateTime = (DateTime)x.finalexchange.CreateDateTime,
                    UpdateDateTime = (DateTime)x.finalexchange.UpdateDateTime,
                    DueDateTime = (DateTime)x.finalexchange.DueDateTime,
                    ContactName = x.finalexchange.ContactName,
                    ContactPhone = x.finalexchange.ContactPhone,
                    ContactAddress = x.finalexchange.ContactAddress,
                    PostalCode = x.finalexchange.PostalCode,
                    Type = (int)x.finalexchange.Type,
                    Status = (int)x.finalexchange.Status,
                    InnerStatus = (int)x.finalexchange.InnerStatus,
                    GetSource = (int)x.finalexchange.GetSource,
                    TypeName = x.finaltype.TypeName,
                    StatusName = x.finalstaus.StatusName,
                    ClientName = x.finalclient.Name
                }).OrderByDescending(x => x.CreateDateTime).ToList();

                var vms = exchangeDataAccess.QueryByCondition(x =>
                         x.Status != (int)ExchangeStatusTypeCode.Arrival
                         && x.Status != (int)ExchangeStatusTypeCode.Overtime
                         && x.Status != (int)ExchangeStatusTypeCode.ApprovedCancel
                         && x.Status != (int)ExchangeStatusTypeCode.Reject
                         && x.Type != (int)ExchangeTypeName.PickUpYouself
                         && x.Type != (int)ExchangeTypeName.SerialNumber
                         && x.IsRecycle == false
                         && x.Prize.AttributeId == 1
                         && nochecked ? true : prizeguid.Contains(x.Prize.GUID))

                 .Where(x => spacecancel == true ? x.ContactAddress != null : true)

                .Where(x => nostatus ? true : statusid.Contains((long)x.Status))

                .Where(x => noinnerstatus ? true : innerstatusid.Contains((int)x.InnerStatus))

                .Join(ClientdataAccess.QueryByCondition(x => true), p => p.Prize.ClinetGUID, c => c.ClientGUID,
                (p, c) => new { exchange = p, client = c })

                .Select(x => new View_VirtualRecordListViewModel
                {
                    Id = x.exchange.Id,
                    GUID = x.exchange.GUID,
                    Account = x.exchange.Account,
                    PrizeTitle = x.exchange.Prize.Title,
                    PrizeName = x.exchange.Prize.Name,
                    PrizeType = x.exchange.Prize.PrizeRule.PrizeRuleType.TypeName,
                    CreateDateTime = (DateTime)x.exchange.CreateDateTime,
                    UpdateDateTime = (DateTime)x.exchange.UpdateDateTime,
                    DueDateTime = (DateTime)x.exchange.DueDateTime,
                    ContactName = x.exchange.ContactName,
                    ContactPhone = x.exchange.ContactPhone,
                    ContactAddress = x.exchange.ContactAddress,
                    PostalCode = x.exchange.PostalCode,
                    Type = (int)x.exchange.Type,
                    Status = (int)x.exchange.Status,
                    InnerStatus = (int)x.exchange.InnerStatus,
                    GetSource = 0,
                    TypeName = x.exchange.ExchangeType.TypeName,
                    StatusName = x.exchange.ExchangeStatus.StatusName,
                    ClientName = x.client.Name
                }).OrderByDescending(x => x.CreateDateTime).ToList();
                vm = vm.Concat(vms).ToList();

                foreach (var item in vm)
                {
                    item.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.CreateDateTime, "Taipei");
                    item.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.UpdateDateTime, "Taipei");
                    item.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.DueDateTime, "Taipei");
                }

                return Optional<List<View_VirtualRecordListViewModel>>.Ok(vm);
            });
        }

        public Optional<List<View_VirtualRecordListViewModel>> ChangeStatusList(FormCollection collection)
        {
            return logger.Transaction(() =>
            {
                List<String> list = new List<String>();
                List<String> recordguidlist = new List<String>();

                //從FormCollection取出Guid
                string Pattern = "[a-fA-F0-9]{8}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{12}";
                foreach (var item in System.Text.RegularExpressions.Regex.Matches(collection.GetValue("Check").AttemptedValue, Pattern))
                {
                    list.Add(item.ToString());
                }

                foreach (var item in System.Text.RegularExpressions.Regex.Matches(collection.GetValue("GUID").AttemptedValue, Pattern))
                {
                    recordguidlist.Add(item.ToString());
                }
                var status = Int32.Parse(collection.GetValue("Status").AttemptedValue);
                var innerstatus = Int32.Parse(collection.GetValue("InnerStatus").AttemptedValue);

                var query = virtualexchangerecorddataAccess.QueryByCondition(x =>
                list.Contains(x.GUID.ToString()));

                var entity_query = exchangeDataAccess.QueryByCondition(x => list.Contains(x.GUID.ToString()));

                if (innerstatus == 0)
                {
                    if (query != null)
                    {
                        foreach (var item in query)
                        {
                            if (item.VirtualExchangeRecordDetail == null)
                            {
                                item.VirtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                                {
                                    Id = item.Id,
                                    Type = (int)ExchangeTypeName.Delivery
                                };
                            }
                            item.VirtualExchangeRecordDetail.Status = status;
                            virtualexchangerecorddataAccess.Update(item);
                        }
                    }

                    if (entity_query != null)
                    {
                        foreach (var item in entity_query)
                        {
                            item.Status = status;
                            exchangeDataAccess.Update(item);
                        }
                    }
                }
                else
                {
                    if (query != null)
                    {
                        foreach (var item in query)
                        {
                            if (item.VirtualExchangeRecordDetail == null)
                            {
                                item.VirtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                                {
                                    Id = item.Id,
                                    Type = (int)ExchangeTypeName.Delivery
                                };
                            }
                            item.VirtualExchangeRecordDetail.InnerStatus = innerstatus;
                            virtualexchangerecorddataAccess.Update(item);
                        }
                    }

                    if (entity_query != null)
                    {
                        foreach (var item in entity_query)
                        {
                            item.InnerStatus = innerstatus;
                            exchangeDataAccess.Update(item);
                        }
                    }
                }

                List<View_VirtualRecordListViewModel> vm = new List<View_VirtualRecordListViewModel>();

                vm = view_virtualexchangerecord.QueryByCondition(x =>
                         recordguidlist.Contains(x.GUID.ToString()))

                .Join(dataAccess.QueryByCondition(x => true), e => e.PrizeId, p => p.Id,
                (e, p) => new { exchange = e, prize = p })

                .Join(ClientdataAccess.QueryByCondition(x => true), p => p.prize.ClientGUID, c => c.ClientGUID,
                (p, c) => new { exchange1 = p.exchange, prize1 = p.prize, client = c })

               .Join(ExchangeStatusdataAccess.QueryByCondition(x => true),
                e => e.exchange1.Status, s => s.ExchangeStatusId,
                (e, s) => new { exchange2 = e.exchange1, prize2 = e.prize1, client2 = e.client, status = s })

                .Join(ExchangeTypedataAccess.QueryByCondition(x => true),
                e => e.exchange2.Type, t => t.ExchangeTypeId,
                (e, t) => new { exchange3 = e.exchange2, prize3 = e.prize2, client3 = e.client2, status3 = e.status, type = t })

                .Join(virtualTypeDataAccess.QueryByCondition(x => true), e => e.exchange3.GetSource, vt => vt.Id,
                (e, vt) => new { finalexchange = e.exchange3, finalprize = e.prize3, finalclient = e.client3, finalstaus = e.status3, finaltype = e.type, finalvirtualtype = vt })

                .Select(x => new View_VirtualRecordListViewModel
                {
                    Id = (long)x.finalexchange.Id,
                    GUID = x.finalexchange.GUID,
                    Account = x.finalexchange.Account,
                    PrizeTitle = x.finalprize.Title,
                    PrizeName = x.finalprize.Name,
                    PrizeType = x.finalvirtualtype.TypeName,
                    CreateDateTime = (DateTime)x.finalexchange.CreateDateTime,
                    UpdateDateTime = (DateTime)x.finalexchange.UpdateDateTime,
                    DueDateTime = (DateTime)x.finalexchange.DueDateTime,
                    ContactName = x.finalexchange.ContactName,
                    ContactPhone = x.finalexchange.ContactPhone,
                    ContactAddress = x.finalexchange.ContactAddress,
                    PostalCode = x.finalexchange.PostalCode,
                    Type = (int)x.finalexchange.Type,
                    Status = (int)x.finalexchange.Status,
                    InnerStatus = (int)x.finalexchange.InnerStatus,
                    GetSource = (int)x.finalexchange.GetSource,
                    TypeName = x.finaltype.TypeName,
                    StatusName = x.finalstaus.StatusName,
                    ClientName = x.finalclient.Name
                }).OrderByDescending(x => x.CreateDateTime).ToList();

                var vms = exchangeDataAccess.QueryByCondition(x =>
                         recordguidlist.Contains(x.GUID.ToString()))
                .Join(ClientdataAccess.QueryByCondition(x => true), p => p.Prize.ClinetGUID, c => c.ClientGUID,
                (p, c) => new { exchange = p, client = c })

                .Select(x => new View_VirtualRecordListViewModel
                {
                    Id = x.exchange.Id,
                    GUID = x.exchange.GUID,
                    Account = x.exchange.Account,
                    PrizeTitle = x.exchange.Prize.Title,
                    PrizeName = x.exchange.Prize.Name,
                    PrizeType = x.exchange.Prize.PrizeRule.PrizeRuleType.TypeName,
                    CreateDateTime = (DateTime)x.exchange.CreateDateTime,
                    UpdateDateTime = (DateTime)x.exchange.UpdateDateTime,
                    DueDateTime = (DateTime)x.exchange.DueDateTime,
                    ContactName = x.exchange.ContactName,
                    ContactPhone = x.exchange.ContactPhone,
                    ContactAddress = x.exchange.ContactAddress,
                    PostalCode = x.exchange.PostalCode,
                    Type = (int)x.exchange.Type,
                    Status = (int)x.exchange.Status,
                    InnerStatus = (int)x.exchange.InnerStatus,
                    GetSource = 0,
                    TypeName = x.exchange.ExchangeType.TypeName,
                    StatusName = x.exchange.ExchangeStatus.StatusName,
                    ClientName = x.client.Name
                }).OrderByDescending(x => x.CreateDateTime).ToList();

                vm = vm.Concat(vms).ToList();

                foreach (var item in vm)
                {
                    item.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.CreateDateTime, "Taipei");
                    item.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.UpdateDateTime, "Taipei");
                    item.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.DueDateTime, "Taipei");
                }

                return Optional<List<View_VirtualRecordListViewModel>>.Ok(vm);
            });
        }

        public Optional<List<View_VirtualRecordListViewModel>> RecordList(long clientId)
        {
            return logger.Transaction(() =>
            {

                List<View_VirtualRecordListViewModel> vm = new List<View_VirtualRecordListViewModel>();
                List<View_VirtualRecordListViewModel> vms = new List<View_VirtualRecordListViewModel>();
                var client = ClientdataAccess.QueryByCondition(x => x.ClientId == clientId).FirstOrDefault();

                vm = view_virtualexchangerecord.QueryByCondition(x =>
                     x.Status != (int)ExchangeStatusTypeCode.Arrival
                     && x.Status != (int)ExchangeStatusTypeCode.Overtime
                     && x.Status != (int)ExchangeStatusTypeCode.ApprovedCancel
                     && x.Status != (int)ExchangeStatusTypeCode.Reject
                     && x.Type != (int)ExchangeTypeName.PickUpYouself
                     && x.Type != (int)ExchangeTypeName.SerialNumber
                     && x.Account != "0000000000"
                     && x.IsRecycle == false)

                     .Join(dataAccess.QueryByCondition(x => true), e => e.PrizeId, p => p.Id,
                     (e, p) => new { exchange = e, prize = p })

                     .Join(ClientdataAccess.QueryByCondition(x => true), p => p.prize.ClientGUID, c => c.ClientGUID,
                     (p, c) => new { exchange1 = p.exchange, prize1 = p.prize, client = c })

                     .Join(ExchangeStatusdataAccess.QueryByCondition(x => true),
                     e => e.exchange1.Status, s => s.ExchangeStatusId,
                     (e, s) => new { exchange2 = e.exchange1, prize2 = e.prize1, client2 = e.client, status = s })

                     .Join(ExchangeTypedataAccess.QueryByCondition(x => true),
                     e => e.exchange2.Type, t => t.ExchangeTypeId,
                     (e, t) => new { exchange3 = e.exchange2, prize3 = e.prize2, client3 = e.client2, status3 = e.status, type = t })

                     .Join(virtualTypeDataAccess.QueryByCondition(x => true), e => e.exchange3.GetSource, vt => vt.Id,
                     (e, vt) => new { finalexchange = e.exchange3, finalprize = e.prize3, finalclient = e.client3, finalstaus = e.status3, finaltype = e.type, finalvirtualtype = vt })

                     .Join(memberDataAccess.QueryByCondition(x => true), e => e.finalexchange.Account, m => m.Account,
                     (e, m) => new { e.finalexchange, e.finalclient, e.finalprize, e.finalstaus, e.finaltype, e.finalvirtualtype, finalmember = m })

                     .Where(x => client.ClientType == 2 ? x.finalclient.ClientId == client.ClientId : true)
                     .Select(x => new View_VirtualRecordListViewModel
                     {
                         Id = (long)x.finalexchange.Id,
                         GUID = x.finalexchange.GUID,
                         Account = x.finalexchange.Account,
                         MemberGuid = (Guid)x.finalmember.MemberGuid,
                         PrizeTitle = x.finalprize.Title,
                         PrizeName = x.finalprize.Name,
                         PrizeType = x.finalvirtualtype.TypeName,
                         CreateDateTime = (DateTime)x.finalexchange.CreateDateTime,
                         UpdateDateTime = (DateTime)x.finalexchange.UpdateDateTime,
                         DueDateTime = (DateTime)x.finalexchange.DueDateTime,
                         ContactName = x.finalexchange.ContactName,
                         ContactPhone = x.finalexchange.ContactPhone,
                         ContactAddress = x.finalexchange.ContactAddress,
                         PostalCode = x.finalexchange.PostalCode,
                         Type = (int)x.finalexchange.Type,
                         Status = (int)x.finalexchange.Status,
                         InnerStatus = (int)x.finalexchange.InnerStatus,
                         GetSource = (int)x.finalexchange.GetSource,
                         TypeName = x.finaltype.TypeName,
                         StatusName = x.finalstaus.StatusName,
                         ClientName = x.finalclient.Name
                     }).OrderByDescending(x => x.CreateDateTime).ToList();

                vms = exchangeDataAccess.QueryByCondition(x =>
                        x.Status != (int)ExchangeStatusTypeCode.Arrival
                     && x.Status != (int)ExchangeStatusTypeCode.Overtime
                     && x.Status != (int)ExchangeStatusTypeCode.ApprovedCancel
                     && x.Status != (int)ExchangeStatusTypeCode.Reject
                     && x.Type != (int)ExchangeTypeName.PickUpYouself
                     && x.Type != (int)ExchangeTypeName.SerialNumber
                     && x.Account != "0000000000"
                     && x.IsRecycle == false
                     && x.Prize.AttributeId == 1)
                     .Join(ClientdataAccess.QueryByCondition(x => true), e => e.Prize.ClinetGUID, c => c.ClientGUID,
                     (e, c) => new { record = e, client = c })

                     .Join(ExchangeStatusdataAccess.QueryByCondition(x => true),
                     e => e.record.Status, s => s.ExchangeStatusId,
                     (e, s) => new { record = e.record, client = e.client, status = s })

                     .Join(ExchangeTypedataAccess.QueryByCondition(x => true),
                     e => e.record.Type, t => t.ExchangeTypeId,
                     (e, t) => new { record = e.record, client = e.client, status = e.status, type = t })

                     .Join(memberDataAccess.QueryByCondition(x => true), e => e.record.Account, m => m.Account,
                     (e, m) => new { e.record, e.status, e.type, e.client, member = m })
                     .Where(x => client.ClientType == 2 ? x.client.ClientId == client.ClientId : true)
                     .Select(x => new View_VirtualRecordListViewModel
                     {
                         Id = x.record.Id,
                         GUID = x.record.GUID,
                         Account = x.record.Account,
                         MemberGuid = (Guid)x.member.MemberGuid,
                         PrizeTitle = x.record.Prize.Title,
                         PrizeName = x.record.Prize.Name,
                         PrizeType = x.record.Prize.PrizeRule.PrizeRuleType.TypeName,
                         CreateDateTime = x.record.CreateDateTime,
                         UpdateDateTime = (DateTime)x.record.UpdateDateTime,
                         DueDateTime = (DateTime)x.record.DueDateTime,
                         ContactName = x.record.ContactName,
                         ContactPhone = x.record.ContactPhone,
                         ContactAddress = x.record.ContactAddress,
                         PostalCode = x.record.PostalCode,
                         GetSource = 0,
                         Type = x.record.Type,
                         Status = x.record.Status,
                         InnerStatus = 0,
                         TypeName = x.type.TypeName,
                         StatusName = x.status.StatusName,
                         ClientName = x.client.Name
                     }).OrderByDescending(x => x.CreateDateTime).ToList();

                vm = vm.Concat(vms).OrderByDescending(x => x.CreateDateTime).ToList();
                foreach (var item in vm)
                {
                    item.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.CreateDateTime, "Taipei");
                    item.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.UpdateDateTime, "Taipei");
                    item.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.DueDateTime, "Taipei");
                }

                return Optional<List<View_VirtualRecordListViewModel>>.Ok(vm);
            });
        }

        public Optional<List<PickUpSelfListViewModel>> PickUpSelfList(long clientId)
        {
            return logger.Transaction(() =>
            {

                List<PickUpSelfListViewModel> vm = new List<PickUpSelfListViewModel>();

                var client = ClientdataAccess.QueryByCondition(x => x.ClientId == clientId).FirstOrDefault();

                vm = view_virtualexchangerecord.QueryByCondition(x =>
                     x.Type == (int)ExchangeTypeName.PickUpYouself
                     && x.Account != "0000000000"
                     && x.IsRecycle == false
                     && x.InnerStatus == 0)

                     .Join(dataAccess.QueryByCondition(x => true), e => e.PrizeId, p => p.Id,
                     (e, p) => new { exchange = e, prize = p })

                     .Join(ClientdataAccess.QueryByCondition(x => client.ClientType == 2 ? x.ClientId == client.ClientId : true), p => p.prize.ClientGUID, c => c.ClientGUID,
                     (p, c) => new { p.exchange, p.prize, client = c })

                     .Join(ExchangeStatusdataAccess.QueryByCondition(x => true),
                     e => e.exchange.Status, s => s.ExchangeStatusId,
                     (e, s) => new { e.exchange, e.prize, e.client, status = s })

                     .Join(ExchangeTypedataAccess.QueryByCondition(x => true),
                     e => e.exchange.Type, t => t.ExchangeTypeId,
                     (e, t) => new { e.exchange, e.prize, e.client, e.status, type = t })
                     
                     .Join(virtualTypeDataAccess.QueryByCondition(x => true), e => e.exchange.GetSource, vt => vt.Id,
                     (e, vt) => new { e.exchange, e.prize, e.client, e.status, e.type, virtualtype = vt })

                     .Join(memberDataAccess.QueryByCondition(x => true), e => e.exchange.Account, m => m.Account,
                     (e, m) => new { e.exchange, e.prize, e.client, e.status, e.type, e.virtualtype, member = m })

                     .GroupJoin(managerDataAccess.QueryByCondition(x => true),
                     e => e.exchange.ManagerId, m => m.Id,
                     (e, m) => new { e.exchange, e.prize, e.client, e.status, e.type, e.virtualtype, e.member, manager = m })

                     .SelectMany(m => m.manager.DefaultIfEmpty(),(x, y) => new PickUpSelfListViewModel
                     {
                         Id = (long)x.exchange.Id,
                         GUID = x.exchange.GUID,
                         MemberName = x.member.Name,
                         Account = x.exchange.Account,
                         MemberGuid = (Guid)x.member.MemberGuid,
                         PrizeTitle = x.prize.Title,
                         PrizeName = x.prize.Name,
                         PrizeType = x.virtualtype.TypeName,
                         CreateDateTime = (DateTime)x.exchange.CreateDateTime,
                         UpdateDateTime = (DateTime)x.exchange.UpdateDateTime,
                         DueDateTime = (DateTime)x.exchange.DueDateTime,
                         Type = x.exchange.Type,
                         Status = x.exchange.Status,
                         InnerStatus = x.exchange.InnerStatus,
                         GetSource = x.exchange.GetSource,
                         TypeName = x.type.TypeName,
                         StatusName = x.status.StatusName == "已經出貨" ? "已兌換" : "未兌換",
                         ClientName = x.client.Name,
                         ManagerName = y.Name,
                     }).ToList();

                var vms = exchangeDataAccess.QueryByCondition(x =>
                    x.Type == (int)ExchangeTypeName.PickUpYouself
                     && x.Account != "0000000000"
                     && x.IsRecycle == false
                     && x.Prize.AttributeId == 1
                     && x.InnerStatus == 0)

                     .Join(ClientdataAccess.QueryByCondition(x => client.ClientType == 2 ? x.ClientId == client.ClientId : true), p => p.Prize.ClinetGUID, c => c.ClientGUID,
                     (p, c) => new { record = p, client = c })

                     .Join(memberDataAccess.QueryByCondition(x => true),
                     e => e.record.Account, m => m.Account,
                     (e, m) => new { e.record, e.client, member = m })

                     .GroupJoin(managerDataAccess.QueryByCondition(x => true),
                     e => e.record.ManagerId, m => m.Id,
                     (e, m) => new { e.record, e.client, e.member, manager = m })
                     
                     .SelectMany(m => m.manager.DefaultIfEmpty(), (x,y) => new PickUpSelfListViewModel
                     {
                         Id = (long)x.record.Id,
                         GUID = x.record.GUID,
                         MemberName = x.member.Name,
                         Account = x.record.Account,
                         MemberGuid = (Guid)x.member.MemberGuid,
                         PrizeTitle = x.record.Prize.Title,
                         PrizeName = x.record.Prize.Name,
                         PrizeType = x.record.Prize.PrizeRule.PrizeRuleType.TypeName,
                         CreateDateTime = (DateTime)x.record.CreateDateTime,
                         UpdateDateTime = (DateTime)x.record.UpdateDateTime,
                         DueDateTime = (DateTime)x.record.DueDateTime,
                         Type = (int)x.record.Type,
                         Status = (int)x.record.Status,
                         InnerStatus = x.record.InnerStatus,
                         GetSource = 0,
                         TypeName = x.record.ExchangeType.TypeName,
                         StatusName = x.record.ExchangeStatus.StatusName == "已經出貨" ? "已兌換" : "未兌換",
                         ClientName = x.client.Name,
                         ManagerName = y.Name,
                     }).ToList();

                vm = vm.Concat(vms).OrderByDescending(x => x.CreateDateTime).ToList();


                foreach (var item in vm)
                {
                    item.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.CreateDateTime, "Taipei");
                    item.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.UpdateDateTime, "Taipei");
                    item.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.DueDateTime, "Taipei");
                }

                return Optional<List<PickUpSelfListViewModel>>.Ok(vm);
            });
        }

        public Optional<string> PickUpSelfList(FormCollection collection)
        {
            return logger.Transaction(() =>
            {
                List<string> list = new List<string>();
                string Pattern = "[a-fA-F0-9]{8}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{12}";

                foreach (var item in System.Text.RegularExpressions.Regex.Matches(collection.GetValue("Check").AttemptedValue, Pattern))
                {
                    list.Add(item.ToString());
                }

                var query = virtualexchangerecorddataAccess.QueryByCondition(x =>
                list.Contains(x.GUID.ToString()));

                if (query != null)
                {
                    foreach (var item in query)
                    {
                        if (item.VirtualExchangeRecordDetail == null)
                        {
                            item.VirtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                            {
                                Id = item.Id,
                                Type = (int)ExchangeTypeName.PickUpYouself,
                                Status = (int)ExchangeStatusTypeCode.Arrival
                            };
                        }

                        item.VirtualExchangeRecordDetail.InnerStatus = 1;
                        virtualexchangerecorddataAccess.Update(item);
                    }
                }

                var entity_query = exchangeDataAccess.QueryByCondition(x =>
                list.Contains(x.GUID.ToString()));

                if (entity_query != null)
                {
                    foreach (var item in entity_query)
                    {
                        item.InnerStatus = 1;
                        exchangeDataAccess.Update(item);
                    }
                }

                return Optional<string>.Ok("Success !!");
            });
        }

        public Optional<List<PickUpSelfListViewModel>> AuditPickUpSelfList(long clientId)
        {
            return logger.Transaction(() =>
            {

                List<PickUpSelfListViewModel> vm = new List<PickUpSelfListViewModel>();

                var client = ClientdataAccess.QueryByCondition(x => x.ClientId == clientId).FirstOrDefault();

                vm = view_virtualexchangerecord.QueryByCondition(x =>
                     x.Type == (int)ExchangeTypeName.PickUpYouself
                     && x.Account != "0000000000"
                     && x.IsRecycle == false
                     && x.InnerStatus != 0)

                     .Join(dataAccess.QueryByCondition(x => true), e => e.PrizeId, p => p.Id,
                     (e, p) => new { exchange = e, prize = p })

                     .Join(ClientdataAccess.QueryByCondition(x => client.ClientType == 2 ? x.ClientId == client.ClientId : true), p => p.prize.ClientGUID, c => c.ClientGUID,
                     (p, c) => new { p.exchange, p.prize, client = c })

                     .Join(ExchangeStatusdataAccess.QueryByCondition(x => true),
                     e => e.exchange.Status, s => s.ExchangeStatusId,
                     (e, s) => new { e.exchange, e.prize, e.client, status = s })

                     .Join(ExchangeTypedataAccess.QueryByCondition(x => true),
                     e => e.exchange.Type, t => t.ExchangeTypeId,
                     (e, t) => new { e.exchange, e.prize, e.client, e.status, type = t })

                     .Join(virtualTypeDataAccess.QueryByCondition(x => true), e => e.exchange.GetSource, vt => vt.Id,
                     (e, vt) => new { e.exchange, e.prize, e.client, e.status, e.type, virtualtype = vt })

                     .Join(memberDataAccess.QueryByCondition(x => true), e => e.exchange.Account, m => m.Account,
                     (e, m) => new { e.exchange, e.prize, e.client, e.status, e.type, e.virtualtype, member = m })

                     .GroupJoin(managerDataAccess.QueryByCondition(x => true),
                     e => e.exchange.ManagerId, m => m.Id,
                     (e, m) => new { e.exchange, e.prize, e.client, e.status, e.type, e.virtualtype, e.member, manager = m })

                     .SelectMany(m => m.manager.DefaultIfEmpty(), (x, y) => new PickUpSelfListViewModel
                     {
                         Id = (long)x.exchange.Id,
                         GUID = x.exchange.GUID,
                         MemberName = x.member.Name,
                         Account = x.exchange.Account,
                         MemberGuid = (Guid)x.member.MemberGuid,
                         PrizeTitle = x.prize.Title,
                         PrizeName = x.prize.Name,
                         PrizeType = x.virtualtype.TypeName,
                         CreateDateTime = (DateTime)x.exchange.CreateDateTime,
                         UpdateDateTime = (DateTime)x.exchange.UpdateDateTime,
                         DueDateTime = (DateTime)x.exchange.DueDateTime,
                         Type = x.exchange.Type,
                         Status = x.exchange.Status,
                         InnerStatus = x.exchange.InnerStatus,
                         GetSource = x.exchange.GetSource,
                         TypeName = x.type.TypeName,
                         StatusName = x.status.StatusName == "已經出貨" ? "已兌換" : "未兌換",
                         ClientName = x.client.Name,
                         ManagerName = y.Name,
                     }).ToList();

                var vms = exchangeDataAccess.QueryByCondition(x =>
                    x.Type == (int)ExchangeTypeName.PickUpYouself
                     && x.Account != "0000000000"
                     && x.IsRecycle == false
                     && x.Prize.AttributeId == 1
                     && x.InnerStatus != 0)

                     .Join(ClientdataAccess.QueryByCondition(x => client.ClientType == 2 ? x.ClientId == client.ClientId : true), p => p.Prize.ClinetGUID, c => c.ClientGUID,
                     (p, c) => new { record = p, client = c })

                     .Join(memberDataAccess.QueryByCondition(x => true),
                     e => e.record.Account, m => m.Account,
                     (e, m) => new { e.record, e.client, member = m })

                     .GroupJoin(managerDataAccess.QueryByCondition(x => true),
                     e => e.record.ManagerId, m => m.Id,
                     (e, m) => new { e.record, e.client, e.member, manager = m })

                     .SelectMany(m => m.manager.DefaultIfEmpty(), (x, y) => new PickUpSelfListViewModel
                     {
                         Id = (long)x.record.Id,
                         GUID = x.record.GUID,
                         MemberName = x.member.Name,
                         Account = x.record.Account,
                         MemberGuid = (Guid)x.member.MemberGuid,
                         PrizeTitle = x.record.Prize.Title,
                         PrizeName = x.record.Prize.Name,
                         PrizeType = x.record.Prize.PrizeRule.PrizeRuleType.TypeName,
                         CreateDateTime = (DateTime)x.record.CreateDateTime,
                         UpdateDateTime = (DateTime)x.record.UpdateDateTime,
                         DueDateTime = (DateTime)x.record.DueDateTime,
                         Type = (int)x.record.Type,
                         Status = (int)x.record.Status,
                         InnerStatus = x.record.InnerStatus,
                         GetSource = 0,
                         TypeName = x.record.ExchangeType.TypeName,
                         StatusName = x.record.ExchangeStatus.StatusName == "已經出貨" ? "已兌換" : "未兌換",
                         ClientName = x.client.Name,
                         ManagerName = y.Name,
                     }).ToList();

                vm = vm.Concat(vms).OrderByDescending(x => x.CreateDateTime).ToList();


                foreach (var item in vm)
                {
                    item.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.CreateDateTime, "Taipei");
                    item.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.UpdateDateTime, "Taipei");
                    item.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.DueDateTime, "Taipei");
                }

                return Optional<List<PickUpSelfListViewModel>>.Ok(vm);
            });
        }

        public Optional<String> RecordList(FormCollection collection)
        {
            return logger.Transaction(() =>
            {
                List<String> list = new List<String>();

                //從FormCollection取出Guid
                string Pattern = "[a-fA-F0-9]{8}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{12}";
                foreach (var item in System.Text.RegularExpressions.Regex.Matches(collection.GetValue("Check").AttemptedValue, Pattern))
                {
                    list.Add(item.ToString());
                }
                var status = Int32.Parse(collection.GetValue("Status").AttemptedValue);
                var innerstatus = Int32.Parse(collection.GetValue("InnerStatus").AttemptedValue);

                var query = virtualexchangerecorddataAccess.QueryByCondition(x =>
                list.Contains(x.GUID.ToString()));

                if (innerstatus == 0)
                {
                    if (query != null)
                    {
                        foreach (var item in query)
                        {
                            if (item.VirtualExchangeRecordDetail == null)
                            {
                                item.VirtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                                {
                                    Id = item.Id,
                                    Type = (int)ExchangeTypeName.Delivery
                                };
                            }

                            item.VirtualExchangeRecordDetail.Status = status;
                            virtualexchangerecorddataAccess.Update(item);

                        }

                    }

                    var entity_query = exchangeDataAccess.QueryByCondition(x =>
                    list.Contains(x.GUID.ToString()));

                    if (entity_query != null)
                    {
                        foreach (var item in entity_query)
                        {
                            item.Status = status;
                            exchangeDataAccess.Update(item);
                        }
                    }
                }
                else
                {
                    if (query != null)
                    {
                        foreach (var item in query)
                        {
                            if (item.VirtualExchangeRecordDetail == null)
                            {
                                item.VirtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                                {
                                    Id = item.Id,
                                    Type = (int)ExchangeTypeName.Delivery
                                };
                            }

                            item.VirtualExchangeRecordDetail.InnerStatus = innerstatus;
                            virtualexchangerecorddataAccess.Update(item);

                        }

                    }

                    var entity_query = exchangeDataAccess.QueryByCondition(x =>
                    list.Contains(x.GUID.ToString()));

                    if (entity_query != null)
                    {
                        foreach (var item in entity_query)
                        {
                            item.InnerStatus = innerstatus;
                            exchangeDataAccess.Update(item);
                        }
                    }

                }

                return Optional<String>.Ok("Success");
            });
        }

        public Optional<string> remindnodata(string[] collection)
        {
            return logger.Transaction(() =>
            {
                List<String> list = new List<String>();
                list = collection.ToList();

                var memberdata = virtualexchangerecorddataAccess.QueryByCondition(x =>
                list.Contains(x.GUID.ToString()))
                .Select(x => new { x.Account, x.VirtualPrize.Name })
                .Concat(
                    exchangeDataAccess.QueryByCondition(x =>
                    list.Contains(x.GUID.ToString()))
                    .Select(x => new { x.Account, Name = x.PrizeName })
                ).ToList();

                var pushdata = memberdata.Join(memberDataAccess.QueryByCondition(x => true),
                    r => r.Account, m => m.Account, (r, m) => new { PrizeName = r.Name, MemberName = m.Name, m.PushToken })
                    .ToList();

                foreach (var item in pushdata)
                {
                    if (item.PushToken != null)
                    {
                        var pushtoken = item.PushToken;
                        var title = "【資料未填】";
                        var text = String.Format("{0}提醒您！您的禮物({1})的資料未填！請盡速填寫", item.MemberName, item.PrizeName);
                        PushService servant = new PushService();
                        servant.SendPushNotification(pushtoken, title, text, new { });
                    }
                }



                return Optional<string>.Ok("Success");
            });
        }

        public Optional<List<View_VirtualRecordListViewModel>> CancelList(long clientId)
        {
            return logger.Transaction(() =>
            {

                List<View_VirtualRecordListViewModel> vm = new List<View_VirtualRecordListViewModel>();
                List<View_VirtualRecordListViewModel> vms = new List<View_VirtualRecordListViewModel>();
                var client = ClientdataAccess.QueryByCondition(x => x.ClientId == clientId).FirstOrDefault();

                vm = view_virtualexchangerecord.QueryByCondition(x =>
                     (x.Status == (int)ExchangeStatusTypeCode.Arrival
                     || x.Status == (int)ExchangeStatusTypeCode.Overtime
                     || x.Status == (int)ExchangeStatusTypeCode.ApprovedCancel
                     || x.Status == (int)ExchangeStatusTypeCode.Reject)
                     && x.Type != (int)ExchangeTypeName.PickUpYouself
                     && x.Type != (int)ExchangeTypeName.SerialNumber
                     && x.Account != "0000000000")

                     .Join(dataAccess.QueryByCondition(x => true), e => e.PrizeId, p => p.Id,
                     (e, p) => new { exchange = e, prize = p })

                     .Join(ClientdataAccess.QueryByCondition(x => true), p => p.prize.ClientGUID, c => c.ClientGUID,
                     (p, c) => new { exchange1 = p.exchange, prize1 = p.prize, client = c })

                     .Join(ExchangeStatusdataAccess.QueryByCondition(x => true),
                     e => e.exchange1.Status, s => s.ExchangeStatusId,
                     (e, s) => new { exchange2 = e.exchange1, prize2 = e.prize1, client2 = e.client, status = s })

                     .Join(ExchangeTypedataAccess.QueryByCondition(x => true),
                     e => e.exchange2.Type, t => t.ExchangeTypeId,
                     (e, t) => new { exchange3 = e.exchange2, prize3 = e.prize2, client3 = e.client2, status3 = e.status, type = t })

                     .Join(virtualTypeDataAccess.QueryByCondition(x => true), e => e.exchange3.GetSource, vt => vt.Id,
                     (e, vt) => new { finalexchange = e.exchange3, finalprize = e.prize3, finalclient = e.client3, finalstaus = e.status3, finaltype = e.type, finalvirtualtype = vt })
                     .Where(x => client.ClientType == 2 ? x.finalclient.ClientId == client.ClientId : true)
                     .Select(x => new View_VirtualRecordListViewModel
                     {
                         Id = (long)x.finalexchange.Id,
                         GUID = x.finalexchange.GUID,
                         Account = x.finalexchange.Account,
                         PrizeTitle = x.finalprize.Title,
                         PrizeName = x.finalprize.Name,
                         PrizeType = x.finalvirtualtype.TypeName,
                         CreateDateTime = (DateTime)x.finalexchange.CreateDateTime,
                         UpdateDateTime = (DateTime)x.finalexchange.UpdateDateTime,
                         DueDateTime = (DateTime)x.finalexchange.DueDateTime,
                         ContactName = x.finalexchange.ContactName,
                         ContactPhone = x.finalexchange.ContactPhone,
                         ContactAddress = x.finalexchange.ContactAddress,
                         PostalCode = x.finalexchange.PostalCode,
                         Type = (int)x.finalexchange.Type,
                         Status = (int)x.finalexchange.Status,
                         GetSource = (int)x.finalexchange.GetSource,
                         TypeName = x.finaltype.TypeName,
                         StatusName = (bool)x.finalexchange.IsRecycle ? "已回購" : x.finalstaus.StatusName,
                         ClientName = x.finalclient.Name
                     }).OrderByDescending(x => x.UpdateDateTime == null ? x.CreateDateTime : x.UpdateDateTime).ToList();

                vms = exchangeDataAccess.QueryByCondition(x =>
                     (x.Status == (int)ExchangeStatusTypeCode.Arrival
                     || x.Status == (int)ExchangeStatusTypeCode.Overtime
                     || x.Status == (int)ExchangeStatusTypeCode.ApprovedCancel
                     || x.Status == (int)ExchangeStatusTypeCode.Reject)
                     && x.Type != (int)ExchangeTypeName.PickUpYouself
                     && x.Type != (int)ExchangeTypeName.SerialNumber
                     && x.Account != "0000000000")

                     .Join(ClientdataAccess.QueryByCondition(x => true), p => p.Prize.ClinetGUID, c => c.ClientGUID,
                     (p, c) => new { record = p, client = c })

                     .Where(x => client.ClientType == 2 ? x.client.ClientId == client.ClientId : true)
                     .Select(x => new View_VirtualRecordListViewModel
                     {
                         Id = (long)x.record.Id,
                         GUID = x.record.GUID,
                         Account = x.record.Account,
                         PrizeTitle = x.record.Prize.Title,
                         PrizeName = x.record.Prize.Name,
                         PrizeType = x.record.Prize.PrizeRule.PrizeRuleType.TypeName,
                         CreateDateTime = (DateTime)x.record.CreateDateTime,
                         UpdateDateTime = (DateTime)x.record.UpdateDateTime,
                         DueDateTime = (DateTime)x.record.DueDateTime,
                         ContactName = x.record.ContactName,
                         ContactPhone = x.record.ContactPhone,
                         ContactAddress = x.record.ContactAddress,
                         PostalCode = x.record.PostalCode,
                         Type = (int)x.record.Type,
                         Status = (int)x.record.Status,
                         GetSource = 0,
                         TypeName = x.record.ExchangeType.TypeName,
                         StatusName = x.record.IsRecycle ? "已回購" : x.record.ExchangeStatus.StatusName,
                         ClientName = x.client.Name
                     }).OrderByDescending(x => x.UpdateDateTime == null ? x.CreateDateTime : x.UpdateDateTime).ToList();

                vm = vm.Concat(vms).OrderByDescending(x => x.CreateDateTime).ToList();

                foreach (var item in vm)
                {
                    item.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.CreateDateTime, "Taipei");
                    item.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.UpdateDateTime, "Taipei");
                    item.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.DueDateTime, "Taipei");
                }

                return Optional<List<View_VirtualRecordListViewModel>>.Ok(vm);
            });
        }
        private string GetClientNameByGUID(Guid guid)
        {
            var query = ClientdataAccess.QueryByCondition(x => x.ClientGUID == guid);
            string clientName = null;

            if (query != null)
                clientName = query.Select(x => x.Name).Single();

            return clientName;
        }

        private void GetNewsPic(VirtualPrize dbm, VirtualPrizeListViewModel vms)
        {
            Picture picture = PicturedataAccess.QueryByCondition(x => x.VirtualId == dbm.Id).FirstOrDefault();

            if (picture != null)
            {
                var url = filePath + picture.FileName;

                vms.Photo = url;
            }
        }

        public Optional<List<PrizeBundleListViewModel>> PrizeBundleList()
        {
            return logger.Transaction(() =>
            {
                var vm = prizeBundleInfoDataAccess.QueryByCondition(x => true)
                .Select(x => new PrizeBundleListViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Name = x.Name,
                    Description = x.Description
                }).ToList();
                return Optional<List<PrizeBundleListViewModel>>.Ok(vm);
            });
        }

        public Optional<BundleRelationListViewModel> BundleRelationList(long BundleId)
        {
            return logger.Transaction(() =>
            {
                BundleRelationListViewModel vm = new BundleRelationListViewModel();
                var data = prizeBundleInfoDataAccess.QueryByCondition(x => x.Id == BundleId).FirstOrDefault();
                vm.BundleId = BundleId;
                vm.BundleName = data.Name;
                vm.BundleTitle = data.Title;
                vm.BundleDescription = data.Description;
                vm.PrizeDetail = data.PrizeBundleRelationship
                .Join(dataAccess.QueryByCondition(x => true), x => x.PrizeGuid, y => y.GUID,
                (x, y) => new BundlePrizeDetail
                {
                    Id = x.Id,
                    Name = y.Name,
                    Title = y.Title,
                    IsMain = x.IsMain,
                    Publish = x.Publish
                }).ToList();

                return Optional<BundleRelationListViewModel>.Ok(vm);
            });
        }


        public Optional<string> Create(long clientId, VirtualPrizeCreateViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                VirtualPrize virtualPrize = AutoMapperInstance.ConvertModel<VirtualPrizeCreateViewModel, VirtualPrize>(vm);

                var clientGUID = ClientdataAccess.QueryByCondition(x => x.ClientId == clientId).Select(x => x.ClientGUID).Single();

                virtualPrize.ClientGUID = clientGUID.Value;
                virtualPrize.PrizeRuleId = 0;
                virtualPrize.DueDateTime = TimeZoneFactory.GetUtcTimeByZoneInfo(virtualPrize.DueDateTime.Value, timeZone);

                dataAccess.Add(virtualPrize);

                if (vm.ThumbList != null)
                {
                    PhotoRecord.Update(m => vm.ThumbList.Contains(m.Id), entity => entity.VirtualId = virtualPrize.Id);
                }

                return Optional<string>.Ok("VirtualPrize has been inserted");

            });
        }

        public Optional<string> PrizeBundleCreate(PrizeBundleCreateViewModel vm)
        {
            return logger.Transaction(() =>
            {
                prizeBundleInfoDataAccess.Add(new PrizeBundleInfo
                {
                    Title = vm.Title,
                    Name = vm.Name,
                    Description = vm.Description
                });

                return Optional<string>.Ok(" Success !");
            });
        }

        public Optional<BundleRelationCreateViewModel> BundleRelationCreate(long bundleid)
        {
            return logger.Transaction(() =>
            {
                BundleRelationCreateViewModel vm = new BundleRelationCreateViewModel();
                var bundleprize = prizeBundleRelationshipDataAccess.QueryByCondition(x => x.BundleId == bundleid).Select(x => x.PrizeGuid);
                var list = dataAccess.QueryByCondition(x => !bundleprize.Contains(x.GUID) && x.DueDateTime > DateTime.UtcNow).Select(x => new SelectListItem
                {
                    Value = x.GUID.ToString(),
                    Text = x.Title + " : " + x.Name
                }).ToList();
                vm.BundleId = bundleid;
                vm.PrizeList = list;
                return Optional<BundleRelationCreateViewModel>.Ok(vm);
            });
        }

        public Optional<long> BundleRelationCreate(BundleRelationCreateViewModel vm)
        {
            return logger.Transaction(() =>
            {
                prizeBundleRelationshipDataAccess.Add(new PrizeBundleRelationship
                {
                    BundleId = vm.BundleId,
                    PrizeGuid = vm.PrizeGuid,
                    CreateDateTime = vm.CreateDateTime,
                    UpdateDateTime = vm.UpdateDateTime
                });

                return Optional<long>.Ok(vm.BundleId);
            });
        }

        public Optional<long> BundleRelationSetMain(long relationid)
        {
            return logger.Transaction(() =>
            {
                var prize = prizeBundleRelationshipDataAccess.QueryByCondition(x => x.Id == relationid).FirstOrDefault();
                if (prizeBundleRelationshipDataAccess.QueryByCondition(x => prize.PrizeGuid == x.PrizeGuid && x.IsMain).Any())
                {
                    return Optional<long>.Ok(prize.BundleId);
                }
                prize.IsMain = true;
                prize.Publish = true;
                prizeBundleRelationshipDataAccess.Update(prize);
                var bundle = prizeBundleRelationshipDataAccess.QueryByCondition(x => x.BundleId == prize.BundleId && x.Id != prize.Id).ToList();
                foreach (var item in bundle)
                {
                    item.IsMain = false;
                }
                prizeBundleRelationshipDataAccess.Update(bundle);

                return Optional<long>.Ok(prize.BundleId);

            });
        }

        public Optional<long> BundleRelationPublish(long relationid)
        {
            return logger.Transaction(() =>
            {
                var prize = prizeBundleRelationshipDataAccess.QueryByCondition(x => x.Id == relationid).FirstOrDefault();
                if (prize.IsMain)
                {
                    return Optional<long>.Ok(prize.BundleId);
                }
                prize.Publish = !prize.Publish;
                prizeBundleRelationshipDataAccess.Update(prize);
                return Optional<long>.Ok(prize.BundleId);

            });
        }

        public Optional<VirtualPrizeUpdateViewModel> Update(Guid guid)
        {
            return logger.Transaction(() =>
            {
                VirtualPrize virtualPrize = dataAccess.QueryByCondition(x => x.GUID == guid).Single();

                var vm = AutoMapperInstance.ConvertModel<VirtualPrize, VirtualPrizeUpdateViewModel>(virtualPrize);

                IQueryable<Picture> query = PicturedataAccess.QueryByCondition(x => x.VirtualId == virtualPrize.Id);

                if (query != null)
                {
                    vm.Photos = query.Select(m => new Photo { Id = m.Id, FileName = m.FileName }).ToList();

                    foreach (var photo in vm.Photos)
                    {
                        photo.Src = filePath + photo.FileName;
                    }
                }

                return Optional<VirtualPrizeUpdateViewModel>.Ok(vm);
            });
        }

        public Optional<string> Update(VirtualPrizeUpdateViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                VirtualPrize virtualPrize = dataAccess.QueryByCondition(x => x.GUID == vm.GUID).Single();

                if (vm.IsAudit == false)
                {
                    virtualPrize.Name = vm.Name;
                    virtualPrize.Inventory = vm.Inventory;
                    virtualPrize.UpdateDateTime = vm.UpdateDateTime;
                    virtualPrize.DueDateTime = vm.DueDateTime;
                    long virtualId = virtualPrize.Id;
                    if (vm.ThumbList != null)
                        PhotoRecord.Update(m => vm.ThumbList.Contains(m.Id), entity => entity.VirtualId = virtualId);
                }

                virtualPrize.ShippingType = vm.ShippingType;
                virtualPrize.KeepDays = vm.KeepDays;
                virtualPrize.Description = vm.Description;
                virtualPrize.ExURL = vm.ExURL;
                virtualPrize.RecycleDeposit = vm.RecycleDeposit;
                virtualPrize.RecycleCoin = vm.RecycleCoin;
                virtualPrize.RecycleStatus = vm.RecycleStatus;
                dataAccess.Update(virtualPrize);

                return Optional<string>.Ok("VirtualPrize has been updated");

            });
        }

        public Optional<VirtualPrizeUpdateAuditViewModel> InitPrizeAudit(Guid guid)
        {
            return logger.TryCatch(() =>
            {
                VirtualPrizeUpdateAuditViewModel vm = new VirtualPrizeUpdateAuditViewModel();
                vm.GUID = guid;
                return InitPrizeAudit(vm);
            });
        }

        public Optional<VirtualPrizeUpdateAuditViewModel> InitPrizeAudit(VirtualPrizeUpdateAuditViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                vm.RuleList = GetRuleListData();
                return Optional<VirtualPrizeUpdateAuditViewModel>.Ok(vm);
            });
        }

        private List<SelectListItem> GetRuleListData()
        {

            var titleList = PrizeRuledataAccess.QueryByCondition(x => true).ToList();

            List<SelectListItem> initSelectList = new List<SelectListItem>();

            initSelectList.AddRange(titleList.Select(l => new SelectListItem()
            {
                Value = l.PrizeRuleId.ToString(),
                Text = l.Condition + " ( " + l.PrizeRuleType.TypeName + " )"
            }));

            return initSelectList;
        }

        public Optional<VirtualPrizeUpdateAuditViewModel> UpdatePrizeAudit(VirtualPrizeUpdateAuditViewModel vm)
        {
            return logger.Transaction(() =>
            {
                VirtualPrize virtualPrize = dataAccess.QueryByCondition(x => x.GUID == vm.GUID).Single();
                virtualPrize.PrizeRuleId = vm.PrizeRuleId;
                virtualPrize.IsAudit = vm.IsAudit;
                virtualPrize.Title = vm.Title;
                virtualPrize.IsBig = vm.IsBig;
                virtualPrize.UpdateDateTime = DateTime.UtcNow;
                dataAccess.Update(virtualPrize);

                return Optional<VirtualPrizeUpdateAuditViewModel>.Ok(vm);
            });
        }

        public Optional<string> Delete(Guid guid)
        {
            return logger.Transaction(() =>
            {
                VirtualPrize virtualPrize = dataAccess.QueryByCondition(x => x.GUID == guid).Single();
                dataAccess.Delete(virtualPrize);

                return Optional<string>.Ok("VirtualPrize has been deleted");
            });
        }

        /// <summary>
        /// 驗證兌換券名稱是否重複
        /// </summary>
        /// <param name="name">兌換券名稱</param>
        /// <returns></returns>
        public VOptional<bool> HasVirtualPrizeName(string name)
        {
            var virtualPrize = dataAccess.QueryByCondition(m => m.Name == name).SingleOrDefault();
            bool result = (virtualPrize == null ? true : false);

            return VOptional<bool>.Ok(result);
        }

        /// <summary>
        /// 變動獎品上下架
        /// </summary>
        /// <param name="GUID"></param>
        public Optional<string> TooglePublish(Guid GUID)
        {
            return logger.Transaction<string>(() =>
            {
                VirtualPrize virtualPrize = dataAccess.QueryByCondition(x => x.GUID == GUID).Single();
                virtualPrize.Publish = !virtualPrize.Publish;
                dataAccess.Update(virtualPrize);

                return Optional<string>.Ok("VirtualPrize has been updated status");
            });
        }
        public void InsertDueDateTime()
        {
            using (TransactionScope trans = new TransactionScope())
            {
                var query = virtualexchangerecorddataAccess.QueryByCondition(x => x.DueDateTime == null);
                foreach (var item in query)
                {
                    if (item.DueDateTime == null)
                    {
                        item.DueDateTime = item.VirtualPrize.DueDateTime;
                        virtualexchangerecorddataAccess.Update(item);
                    }
                }
                trans.Complete();
            }
        }

        public void InsertStausAndType()
        {
            using (TransactionScope trans = new TransactionScope())
            {
                var query = virtualexchangerecorddataAccess.QueryByCondition(x => true);
                foreach (var item in query)
                {
                    if (item.VirtualExchangeRecordDetail == null)
                    {
                        item.VirtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                        {
                            Id = item.Id
                        };

                        if (item.Status == (int)VirtualExchangeStatusTypeCode.UnUsed)
                            item.VirtualExchangeRecordDetail.Status = (int)ExchangeStatusTypeCode.Prepareing;
                        else
                            item.VirtualExchangeRecordDetail.Status = (int)ExchangeStatusTypeCode.Arrival;

                        item.VirtualExchangeRecordDetail.Type = (int)ExchangeTypeName.PickUpYouself;

                        virtualexchangerecorddataAccess.Update(item);
                    }
                }
                trans.Complete();
            }
        }

        public Dictionary<string, long> StatusList()
        {
            Dictionary<string, long> statusDic = new Dictionary<string, long>();
            //var statusList = ExchangeStatusdataAccess.QueryByCondition(x => true).ToList();
            //foreach (var status in statusList)
            //{
            //    statusDic.Add(status.StatusName, status.ExchangeStatusId);
            //}
            statusDic.Add("準備中", 0);
            statusDic.Add("資料未填", 1);
            statusDic.Add("已經出貨", 3);
            statusDic.Add("出貨中", 8);
            return statusDic;
        }

        public Dictionary<string, int> InnerStatusList()
        {
            Dictionary<string, int> statusDic = new Dictionary<string, int>();

            foreach (var item in Enum.GetValues(typeof(InnerExchangeStatusEnum)))
            {
                statusDic.Add(EnumExtenstions.ToDescription((InnerExchangeStatusEnum)Enum.Parse(typeof(InnerExchangeStatusEnum), ((int)item).ToString())), (int)item);
            }

            return statusDic;
        }

        public List<SelectListItem> ChartPrizeSelect()
        {
            List<SelectListItem> vm = new List<SelectListItem>();
            vm = dataAccess.QueryByCondition(x => x.DueDateTime > DateTime.UtcNow).Select(x => new SelectListItem
            {
                Value = x.GUID.ToString(),
                Text = x.Name
            }).ToList();

            return vm;
        }

        public List<SelectListItem> AllChartPrizeSelect()
        {
            List<SelectListItem> vm = new List<SelectListItem>();
            vm = dataAccess.QueryByCondition(x => true).Select(x => new SelectListItem
            {
                Value = x.GUID.ToString(),
                Text = x.Name
            }).ToList();

            return vm;
        }

        public ChartPrizeResultViewModel ChartPrizeResult(Guid guid)
        {
            List<PrizeAmountDetail> vm = new List<PrizeAmountDetail>();
            var record = dataAccess.QueryByCondition(x => x.GUID == guid).FirstOrDefault().VirtualExchangeRecord.Where(x => x.Account != "0000000000");
            DateTime mintime = record.Min(x => x.CreateDateTime);
            DateTime maxtime = record.Max(x => x.CreateDateTime);

            for (DateTime i = mintime; ((i.Year * 12) + i.Month) <= ((maxtime.Year * 12) + maxtime.Month); i = i.AddMonths(1))
            {
                vm.Add(new PrizeAmountDetail
                {
                    Time = i.Year + " 年" + i.Month + " 月",
                    Amount = record.Where(x => x.CreateDateTime.Year == i.Year && x.CreateDateTime.Month == i.Month).Count()
                });
            }
            ChartPrizeResultViewModel result = new ChartPrizeResultViewModel
            {
                List = vm,
                Name = record.FirstOrDefault().VirtualPrize.Name,
                TotalAmount = record.Count()
            };

            return result;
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
