using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Format.DateFormat;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;
using System.IO;
using Cocoma.ClawApp.Business.Common;
using System.Web.Mvc;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness;
using System.Web;
using Binodata.ClawDevice.Management.Business.Security;
using System.Net.Mail;
using System.Net;
using System.Transactions;
using System.IO.Compression;
using Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness
{
    public class VirtualExchangeRecordServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        private string account = null;
        private GenericDataAccess<Prize> prizeDataAccess = null;
        private GenericDataAccess<VirtualPrize> virtualPrizeDataAccess = null;
        private GenericDataAccess<VirtualExchangeRecord> virtuaExchangeDataAccess = null;
        private GenericDataAccess<VirtualExchangeRecordDetail> virtualExchangeDetailDataAccess = null;
        private GenericDataAccess<ScanQRCodeErrorLog> scanQRCodeErrorLogDataAccess = null;
        private GenericDataAccess<View_VirtualExchangeRecord> view_VirtualRecordDataAccess = null;
        private GenericDataAccess<View_PrizeRecord> view_PrizeRecordDataAccess = null;
        private GenericDataAccess<ExchangeRecord> exchangeRecordDataAccess = null;
        private GenericDataAccess<ExchangeStatus> exchangeStatusDataAccess = null;
        private GenericDataAccess<ExchangeType> exchangeTypeDataAccess = null;
        private GenericDataAccess<Member.Entities.Member> memberDataAccess = null;
        private GenericDataAccess<MemberPocket> memberPocketDataAccess = null;
        private GenericDataAccess<VirtualExchangeStatus> virtualExchangeStatusDataAccess = null;
        private GenericDataAccess<VirtualExchangeType> virtualExchangeTypeDataAccess = null;
        private GenericDataAccess<Client> clientDataAccess = null;
        private GenericDataAccess<Manager> managerDataAccess = null;
        private GenericDataAccess<ReservationPrizeSetting> reservationPrizeSettingDataAccess = null;
        private GenericDataAccess<SerialNumberList> serialNumberListDataAccess = null;
        private GenericDataAccess<SerialNumberShortCut> serialNumberShortCutDataAccess = null;
        private GenericDataAccess<PrizeBundleInfo> prizeBundleInfoDataAccess = null;
        private GenericDataAccess<PrizeBundleRelationship> prizeBundleRelationDataAccess = null;
        private GenericDataAccess<MascotGiftPrize> mascotGiftPrizeDataAccess = null;
        private IUnitOfWork unitofWork = null;

        private static string timeZone = null;
        private UserInfo user = null;
        private string filePath = WebConfigurationManager.AppSettings["ExchangeURL"];
        private string picPath = WebConfigurationManager.AppSettings["FTPpath"];
        string path = null;

        private COCOMA_MEMBER_DBEntities memberContext;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="cellphone">使用者手機</param>
        public VirtualExchangeRecordServant(string cellphone)
        {
            InitDataAccess();
            account = cellphone;
            path = "http://" + picPath + "/upload/Prize/";
            memberContext = new COCOMA_MEMBER_DBEntities();
        }

        public VirtualExchangeRecordServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
            path = "http://" + picPath + "/upload/Prize/";
            memberContext = new COCOMA_MEMBER_DBEntities();
        }

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="cellphone">使用者手機</param>
        public VirtualExchangeRecordServant()
        {
            InitDataAccess();
            path = "http://" + picPath + "/upload/Prize/";
            memberContext = new COCOMA_MEMBER_DBEntities();
        }

        /// <summary>
        /// 初始化資料存取
        /// </summary>
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            prizeDataAccess = new GenericDataAccess<Prize>(unitofWork);
            virtualPrizeDataAccess = new GenericDataAccess<VirtualPrize>(unitofWork);
            virtuaExchangeDataAccess = new GenericDataAccess<VirtualExchangeRecord>(unitofWork);
            virtualExchangeDetailDataAccess = new GenericDataAccess<VirtualExchangeRecordDetail>(unitofWork);
            view_VirtualRecordDataAccess = new GenericDataAccess<View_VirtualExchangeRecord>(unitofWork);
            view_PrizeRecordDataAccess = new GenericDataAccess<View_PrizeRecord>(unitofWork);
            exchangeRecordDataAccess = new GenericDataAccess<ExchangeRecord>(unitofWork);
            exchangeStatusDataAccess = new GenericDataAccess<ExchangeStatus>(unitofWork);
            exchangeTypeDataAccess = new GenericDataAccess<ExchangeType>(unitofWork);
            memberDataAccess = new GenericDataAccess<Member.Entities.Member>(unitofWork);
            memberPocketDataAccess = new GenericDataAccess<MemberPocket>(unitofWork);
            virtualExchangeStatusDataAccess = new GenericDataAccess<VirtualExchangeStatus>(unitofWork);
            virtualExchangeTypeDataAccess = new GenericDataAccess<VirtualExchangeType>(unitofWork);
            clientDataAccess = new GenericDataAccess<Client>(unitofWork);
            managerDataAccess = new GenericDataAccess<Manager>(unitofWork);
            scanQRCodeErrorLogDataAccess = new GenericDataAccess<ScanQRCodeErrorLog>(unitofWork);
            reservationPrizeSettingDataAccess = new GenericDataAccess<ReservationPrizeSetting>(unitofWork);
            serialNumberListDataAccess = new GenericDataAccess<SerialNumberList>(unitofWork);
            serialNumberShortCutDataAccess = new GenericDataAccess<SerialNumberShortCut>(unitofWork);
            prizeBundleInfoDataAccess = new GenericDataAccess<PrizeBundleInfo>(unitofWork);
            prizeBundleRelationDataAccess = new GenericDataAccess<PrizeBundleRelationship>(unitofWork);
            mascotGiftPrizeDataAccess = new GenericDataAccess<MascotGiftPrize>(unitofWork);
        }

        /// <summary>
        /// 取得虛擬兌獎記錄列表(for web) 
        /// 還沒過期且還沒被兌換的票卷
        /// </summary>
        /// <returns></returns>
        public Optional<List<VirtualExchangeRecordWebListViewModel>> RecordLista()
        {
            return logger.TryCatch(() =>
            {
                IQueryable<VirtualExchangeRecord> query = virtuaExchangeDataAccess.QueryByCondition(
                    x => x.Account != "0000000000" && x.VirtualPrize.DueDateTime >= DateTime.UtcNow && x.Status == (int)VirtualExchangeStatusTypeCode.UnUsed).OrderByDescending(x => x.CreateDateTime);

                List<VirtualExchangeRecordWebListViewModel> vm = new List<VirtualExchangeRecordWebListViewModel>();


                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<VirtualExchangeRecord, VirtualExchangeRecordWebListViewModel>(query, (dbm, vms) =>
                    {

                        var prize = GetVirtualPrizeList(dbm.PrizeId);
                        vms.PrizeTitle = prize.Title;
                        vms.PrizeName = prize.Name;
                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone);
                        vms.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.UpdateDateTime, timeZone);
                        vms.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(prize.DueDateTime.Value, timeZone);
                        vms.Status = dbm.VirtualExchangeStatus.StatusName;
                        vms.ClientName = GetClientDetail(dbm.VirtualPrize.ClientGUID).Name;
                        vms.Type = dbm.VirtualExchangeType.TypeName;
                        vms.MemberId = GetMemberInfo(dbm.Account).MemberId;
                        vms.Name = GetMemberInfo(dbm.Account).Name;


                    });
                }

                return Optional<List<VirtualExchangeRecordWebListViewModel>>.Ok(vm);
            });
        }

        private System.Linq.Expressions.Expression<Func<ExchangeRecord, bool>> GetQueryCondition(bool Expired)
        {
            if (Expired == true)
                return x => x.Type == (int)ExchangeTypeName.PickUpYouself
                    && (x.DueDateTime < DateTime.UtcNow
                    || x.DueDateTime == null)
                    && x.Status != (int)ExchangeStatusTypeCode.Prepareing
                    && x.Status == (int)ExchangeStatusTypeCode.PickUpYouself;

            return x => x.Type == (int)ExchangeTypeName.PickUpYouself
                    && (x.DueDateTime > DateTime.UtcNow
                    || x.DueDateTime == null)
                    && (x.Status == (int)ExchangeStatusTypeCode.Prepareing
                    || x.Status == (int)ExchangeStatusTypeCode.PickUpYouself);
        }

        private System.Linq.Expressions.Expression<Func<View_VirtualExchangeRecord, bool>> GetVirtaulQueryCondition(bool Expired)
        {
            if (Expired == true)
                return x => x.Account != "0000000000"
                    && x.Type == (int)ExchangeTypeName.PickUpYouself
                    && (x.DueDateTime < DateTime.UtcNow
                    || x.Status == (int)ExchangeStatusTypeCode.Arrival);

            return x => x.Account != "0000000000"
                    && x.Type == (int)ExchangeTypeName.PickUpYouself
                    && x.DueDateTime > DateTime.UtcNow
                    && x.Status != (int)ExchangeStatusTypeCode.Arrival;
        }
        public Optional<List<VirtualExchangeRecordWebListViewModel>> RecordList()
        {
            return logger.TryCatch(() =>
            {
                var GManager = memberPocketDataAccess.QueryByCondition(x => x.CurrencyId == 2 && x.Amount >= 5000)
                .Join(memberDataAccess.QueryByCondition(x => true), p => p.MemberId, m => m.MemberId,
                (p, m) => new { pocket = p, member = m }).Select(x => x.member.Account);

                List<VirtualExchangeRecordWebListViewModel> vm = new List<VirtualExchangeRecordWebListViewModel>();

                vm = exchangeRecordDataAccess.QueryByCondition(
                    x => x.Type == (int)ExchangeTypeName.PickUpYouself
                    && x.Type != (int)ExchangeTypeName.SerialNumber
                    && (x.DueDateTime > DateTime.UtcNow
                    || x.DueDateTime == null)
                    && (x.Status == (int)ExchangeStatusTypeCode.Prepareing
                    || x.Status == (int)ExchangeStatusTypeCode.PickUpYouself
                    || x.Status == (int)ExchangeStatusTypeCode.DataError
                    || x.Status == (int)ExchangeStatusTypeCode.Cancel
                    || x.Status == (int)ExchangeStatusTypeCode.Shippping)
                    && x.IsRecycle == false)
                    .Where(x => !GManager.Contains(x.Account))
                    .Join(memberDataAccess.QueryByCondition(x => true),
                    e => e.Account,
                    m => m.Account,
                    (e, m) => new { exchange = e, member = m })

                    .GroupJoin(clientDataAccess.QueryByCondition(x => true),
                    ee => ee.exchange.Prize.ClinetGUID,
                    c => c.ClientGUID,
                    (ee, c) => new { finalexchange = ee.exchange, finalmember = ee.member, finalclient = c })

                    .SelectMany(x => x.finalclient.DefaultIfEmpty(), (y, z) => new VirtualExchangeRecordWebListViewModel
                    {
                        Id = y.finalexchange.Id,
                        Guid = y.finalexchange.GUID,
                        MemberId = y.finalmember.MemberId,
                        Account = y.finalexchange.Account,
                        Name = y.finalmember.Name,
                        PrizeId = y.finalexchange.PrizeId,
                        PrizeTitle = y.finalexchange.Prize.Title,
                        PrizeName = y.finalexchange.Prize.Name,
                        CreateDateTime = y.finalexchange.CreateDateTime,
                        UpdateDateTime = y.finalexchange.UpdateDateTime,
                        DueDateTime = y.finalexchange.DueDateTime,
                        Status = y.finalexchange.ExchangeStatus.StatusName,
                        ClientName = z.Name,
                        Type = y.finalexchange.Prize.PrizeRule.PrizeRuleType.TypeName
                    }).Union(view_VirtualRecordDataAccess.QueryByCondition(
                        x => x.Account != "0000000000"
                    && x.Type == (int)ExchangeTypeName.PickUpYouself
                    && x.Type != (int)ExchangeTypeName.SerialNumber
                    && x.DueDateTime > DateTime.UtcNow
                    && x.Status != (int)ExchangeStatusTypeCode.Arrival
                    && x.Status != (int)ExchangeStatusTypeCode.Reject
                    && x.Status != (int)ExchangeStatusTypeCode.Overtime
                    && x.Status != (int)ExchangeStatusTypeCode.ApprovedCancel
                    && x.IsRecycle == false)

                    .Where(x => !GManager.Contains(x.Account))

                    .Join(memberDataAccess.QueryByCondition(x => true),
                    e => e.Account,
                    m => m.Account,
                    (e, m) => new { exchange = e, member = m })

                    .Join(virtualPrizeDataAccess.QueryByCondition(x => true),
                    e => e.exchange.PrizeId,
                    v => v.Id,
                    (e, v) => new { exchange1 = e.exchange, member1 = e.member, prize = v })

                    .Join(clientDataAccess.QueryByCondition(x => true),
                    e => e.prize.ClientGUID,
                    c => c.ClientGUID,
                    (e, c) => new { exchange2 = e.exchange1, member2 = e.member1, prize2 = e.prize, client2 = c })

                    .Join(exchangeStatusDataAccess.QueryByCondition(x => true),
                    e => e.exchange2.Status,
                    s => s.ExchangeStatusId,
                    (e, s) =>
                    new { exchange3 = e.exchange2, member3 = e.member2, prize3 = e.prize2, client3 = e.client2, status = s })

                    .Join(virtualExchangeTypeDataAccess.QueryByCondition(x => true),
                    e => e.exchange3.GetSource,
                    v => v.Id,
                    (e, v) =>
                    new { exchange4 = e.exchange3, member4 = e.member3, prize4 = e.prize3, client4 = e.client3, status2 = e.status, virtualtype = v })

                    .Join(exchangeTypeDataAccess.QueryByCondition(x => true),
                    e => e.exchange4.Type,
                    t => t.ExchangeTypeId,
                    (e, t) =>
                    new { finalexchange = e.exchange4, finalmember = e.member4, finalprize = e.prize4, finalclient = e.client4, finalstatus = e.status2, finalvirtualtype = e.virtualtype, finaltype = t })

                    .Select(x => new VirtualExchangeRecordWebListViewModel
                    {
                        Id = (long)x.finalexchange.Id,
                        Guid = x.finalexchange.GUID,
                        MemberId = x.finalmember.MemberId,
                        Account = x.finalexchange.Account,
                        Name = x.finalmember.Name,
                        PrizeId = (long)x.finalexchange.PrizeId,
                        PrizeTitle = x.finalprize.Title,
                        PrizeName = x.finalprize.Name,
                        CreateDateTime = (DateTime)x.finalexchange.CreateDateTime,
                        UpdateDateTime = x.finalexchange.UpdateDateTime,
                        DueDateTime = (DateTime)x.finalexchange.DueDateTime,
                        Status = x.finalstatus.StatusName,
                        ClientName = x.finalclient.Name,
                        Type = x.finalprize.PrizeRuleId != 0 ? x.finalprize.PrizeRule.PrizeRuleType.TypeName : x.finalvirtualtype.TypeName
                    })).ToList();

                foreach (var item in vm)
                {
                    item.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.CreateDateTime, "Taipei");
                    item.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.UpdateDateTime, "Taipei");
                    item.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.DueDateTime, "Taipei");
                }
                return Optional<List<VirtualExchangeRecordWebListViewModel>>.Ok(vm.OrderByDescending(x => x.CreateDateTime).ToList());
            });
        }

        /// <summary>
        /// 取得虛擬兌獎記錄列表(for web) 
        /// 過期的票卷(不管是否已兌換) 和 還沒過期但已兌換
        /// </summary>
        /// <returns></returns>
        public Optional<List<VirtualExchangeRecordWebListViewModel>> ExpiredList()
        {
            return logger.TryCatch(() =>
            {

                List<VirtualExchangeRecordWebListViewModel> vm = new List<VirtualExchangeRecordWebListViewModel>();

                vm = exchangeRecordDataAccess.QueryByCondition(
                    x => x.Type == (int)ExchangeTypeName.PickUpYouself
                    && (x.DueDateTime < DateTime.UtcNow
                    || x.Status == (int)ExchangeStatusTypeCode.Arrival
                    || x.Status == (int)ExchangeStatusTypeCode.Reject
                    || x.Status == (int)ExchangeStatusTypeCode.Overtime
                    || x.Status == (int)ExchangeStatusTypeCode.ApprovedCancel))

                    .Join(memberDataAccess.QueryByCondition(x => true),
                    e => e.Account,
                    m => m.Account,
                    (e, m) => new { exchange = e, member = m })

                    .GroupJoin(clientDataAccess.QueryByCondition(x => true),
                    ee => ee.exchange.Prize.ClinetGUID,
                    c => c.ClientGUID,
                    (ee, c) => new { finalexchange = ee.exchange, finalmember = ee.member, finalclient = c })

                    .SelectMany(x => x.finalclient.DefaultIfEmpty(), (y, z) => new VirtualExchangeRecordWebListViewModel
                    {
                        Id = y.finalexchange.Id,
                        Guid = y.finalexchange.GUID,
                        MemberId = y.finalmember.MemberId,
                        Account = y.finalexchange.Account,
                        Name = y.finalmember.Name,
                        PrizeId = y.finalexchange.PrizeId,
                        PrizeTitle = y.finalexchange.Prize.Title,
                        PrizeName = y.finalexchange.Prize.Name,
                        CreateDateTime = y.finalexchange.CreateDateTime,
                        UpdateDateTime = y.finalexchange.UpdateDateTime,
                        DueDateTime = y.finalexchange.DueDateTime,
                        Status = y.finalexchange.IsRecycle ? "已回購" : y.finalexchange.ExchangeStatus.StatusName,
                        ClientName = z.Name,
                        Type = y.finalexchange.Prize.PrizeRule.PrizeRuleType.TypeName
                    }).Union(view_VirtualRecordDataAccess.QueryByCondition(
                        x => x.Account != "0000000000"
                    && x.Type == (int)ExchangeTypeName.PickUpYouself
                    && (x.DueDateTime < DateTime.UtcNow
                    || x.Status == (int)ExchangeStatusTypeCode.Arrival
                    || x.Status == (int)ExchangeStatusTypeCode.Reject
                    || x.Status == (int)ExchangeStatusTypeCode.Overtime
                    || x.Status == (int)ExchangeStatusTypeCode.ApprovedCancel)
                    && x.IsRecycle == false)

                    .Join(memberDataAccess.QueryByCondition(x => true),
                    e => e.Account,
                    m => m.Account,
                    (e, m) => new { exchange = e, member = m })

                    .Join(virtualPrizeDataAccess.QueryByCondition(x => true),
                    e => e.exchange.PrizeId,
                    v => v.Id,
                    (e, v) => new { exchange1 = e.exchange, member1 = e.member, prize = v })

                    .Join(clientDataAccess.QueryByCondition(x => true),
                    e => e.prize.ClientGUID,
                    c => c.ClientGUID,
                    (e, c) => new { exchange2 = e.exchange1, member2 = e.member1, prize2 = e.prize, client2 = c })

                    .Join(exchangeStatusDataAccess.QueryByCondition(x => true),
                    e => e.exchange2.Status,
                    s => s.ExchangeStatusId,
                    (e, s) =>
                    new { exchange3 = e.exchange2, member3 = e.member2, prize3 = e.prize2, client3 = e.client2, status = s })

                    .Join(virtualExchangeTypeDataAccess.QueryByCondition(x => true),
                    e => e.exchange3.GetSource,
                    v => v.Id,
                    (e, v) =>
                    new { finalexchange = e.exchange3, finalmember = e.member3, finalprize = e.prize3, finalclient = e.client3, finalstatus = e.status, finalvirtualtype = v })
                    .Select(x => new VirtualExchangeRecordWebListViewModel
                    {
                        Id = (long)x.finalexchange.Id,
                        Guid = x.finalexchange.GUID,
                        MemberId = x.finalmember.MemberId,
                        Account = x.finalexchange.Account,
                        Name = x.finalmember.Name,
                        PrizeId = (long)x.finalexchange.PrizeId,
                        PrizeTitle = x.finalprize.Title,
                        PrizeName = x.finalprize.Name,
                        CreateDateTime = x.finalexchange.CreateDateTime,
                        UpdateDateTime = x.finalexchange.UpdateDateTime,
                        DueDateTime = x.finalexchange.DueDateTime,
                        Status = (bool)x.finalexchange.IsRecycle ? "已回購" : x.finalstatus.StatusName,
                        ClientName = x.finalclient.Name,
                        Type = x.finalprize.PrizeRuleId != 0 ? x.finalprize.PrizeRule.PrizeRuleType.TypeName : x.finalvirtualtype.TypeName
                    })).ToList();

                foreach (var item in vm)
                {
                    item.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.CreateDateTime, "Taipei");
                    item.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.UpdateDateTime, "Taipei");
                    item.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.DueDateTime, "Taipei");
                }

                return Optional<List<VirtualExchangeRecordWebListViewModel>>.Ok(vm);
            });
        }


        private Member.Entities.Member GetMemberInfo(string account)
        {
            return memberDataAccess.QueryByCondition(x => x.Account == account).Single();
        }

        public Optional<String> ExchangePickUpYourself(Guid guid)
        {
            return logger.Transaction(() =>
            {
                var entityrecord = exchangeRecordDataAccess.QueryByCondition(e => e.GUID == guid).FirstOrDefault();
                if (entityrecord == null)
                {
                    var virtualrecord = virtuaExchangeDataAccess.QueryByCondition(v => v.GUID == guid).FirstOrDefault();
                    if (virtualrecord == null)
                    {
                        return Optional<String>.Error("沒有紀錄");
                    }
                    else
                    {
                        if (virtualrecord.VirtualExchangeRecordDetail.Type != (int)ExchangeTypeName.PickUpYouself)
                        {
                            return Optional<String>.Error("此紀錄非自取");
                        }
                        else
                        {
                            if (virtualrecord.VirtualExchangeRecordDetail.Status == (int)ExchangeStatusTypeCode.Arrival)
                            {
                                return Optional<String>.Error("此紀錄已經兌換");
                            }
                            else
                            {
                                virtualrecord.VirtualExchangeRecordDetail.Status = (int)ExchangeStatusTypeCode.Arrival;
                                virtuaExchangeDataAccess.Update(virtualrecord);
                            }
                        }
                    }
                }
                else
                {
                    if (entityrecord.Type != (int)ExchangeTypeName.PickUpYouself)
                    {
                        return Optional<String>.Error("此紀錄非自取");
                    }
                    else
                    {
                        if (entityrecord.Status == (int)ExchangeStatusTypeCode.Arrival)
                        {
                            return Optional<String>.Error("此紀錄已經兌換");
                        }
                        else
                        {
                            entityrecord.Status = (int)ExchangeStatusTypeCode.Arrival;
                            exchangeRecordDataAccess.Update(entityrecord);
                        }
                    }

                }
                return Optional<String>.Ok("成功");
            });
        }
        /// <summary>
        /// 取得虛擬兌獎QR列表(for web)
        /// </summary>
        /// <returns></returns>
        public Optional<List<VirtualExchangeQRListViewModel>> QRList()
        {
            return logger.TryCatch(() =>
            {
                var vm = virtuaExchangeDataAccess.QueryByCondition(x =>
                 x.Type == (int)VirtualExchangeRecordTypeCode.QRCord
                 && x.Account == "0000000000"
                 && x.Status == (int)VirtualExchangeStatusTypeCode.UnUsed
                 && x.DueDateTime >= DateTime.UtcNow)
                 .Join(virtualPrizeDataAccess.QueryByCondition(x => true), e => e.PrizeId, p => p.Id, (e, p) => new
                 {
                     prize1 = p,
                     excahnge = e
                 }).Join(clientDataAccess.QueryByCondition(x => true),
                p => p.prize1.ClientGUID, c => c.ClientGUID, (p, c) => new
                {
                    prize = p.prize1,
                    exchange = p.excahnge,
                    client = c
                }).GroupBy(xx => new { xx.exchange.PrizeId, xx.exchange.CreateDateTime },
                 (key, details) => new VirtualExchangeQRListViewModel
                 {
                     Guid = details.FirstOrDefault().exchange.GUID,
                     PrizeId = key.PrizeId,
                     PrizeTitle = details.FirstOrDefault().prize.Title,
                     PrizeName = details.FirstOrDefault().prize.Name,
                     CreateDateTime = key.CreateDateTime,
                     DueDateTime = details.FirstOrDefault().exchange.DueDateTime.Value,
                     ClientName = details.FirstOrDefault().client.Name,
                     Amount = details.Count()
                 })
                 .OrderByDescending(x => x.CreateDateTime).ToList();

                vm.ForEach(x =>
                {
                    x.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo
                     (x.CreateDateTime, timeZone);
                    x.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo
                     (x.DueDateTime, timeZone);
                });

                //var query = virtualquery.Distinct(new ExchangeCompare()).AsQueryable();



                return Optional<List<VirtualExchangeQRListViewModel>>.Ok(vm);
            });
        }

        public class ExchangeCompare : IEqualityComparer<VirtualExchangeRecord>
        {
            public bool Equals(VirtualExchangeRecord x, VirtualExchangeRecord y)
            {
                return x.PrizeId == y.PrizeId;
            }

            public int GetHashCode(VirtualExchangeRecord obj)
            {
                return obj.PrizeId.GetHashCode();
            }
        }


        /// <summary>
        /// 建立虛擬兌獎QR條碼
        /// </summary>
        /// <returns></returns>
        public Optional<string> Create(VirtualExchangeQRCreateViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                IQueryable<VirtualPrize> query = virtualPrizeDataAccess.QueryByCondition(x => x.GUID == vm.VirtualPrizeGUID);
                if (query != null)
                {
                    var prizeId = query.First().Id;
                    AddVirtualExchangeRecord(vm, prizeId);
                }
                return Optional<string>.Ok("Success");
            });
        }

        private void AddVirtualExchangeRecord(VirtualExchangeQRCreateViewModel vm, long id)
        {
            VirtualExchangeRecord record = new VirtualExchangeRecord();

            if (vm.DueDateTime > DateTime.UtcNow)
            {
                record = InitRecord(record, vm.DueDateTime);

                for (int i = 0; i < vm.Batch;)
                {
                    using (COCOMA_MEMBER_DBEntities db = new COCOMA_MEMBER_DBEntities())
                    {
                        for (int j = i; i < (vm.Batch < (j + 100) ? vm.Batch : (j + 100)); i++)
                        {
                            record.GUID = Guid.NewGuid();
                            record.Account = "0000000000";
                            record.PrizeId = id;
                            db.VirtualExchangeRecord.Add(record);
                            db.SaveChanges();
                        }

                    }

                }
            }
        }

        private VirtualExchangeRecord InitRecord(VirtualExchangeRecord record, DateTime dueDateTime)
        {
            record.CreateDateTime = DateTime.UtcNow;
            record.UpdateDateTime = DateTime.UtcNow;
            record.DueDateTime = TimeZoneFactory.GetUtcTimeByZoneInfo(dueDateTime, "Taipei");
            record.Memo = "QR取得";
            record.Status = (int)VirtualExchangeStatusTypeCode.UnUsed;
            record.Type = (int)VirtualExchangeRecordTypeCode.QRCord;
            return record;
        }

        public string GetQRCodeGuidToMail(IQueryable<VirtualExchangeRecord> query)
        {
            using (TransactionScope trans = new TransactionScope())
            {
                /**************產生加密過的TaskGUID*****************/
                SymmetricEncryption servant = new SymmetricEncryption();
                string tempString = null;
                string GetEncode = null;
                SmtpClient clientMail = new SmtpClient("smtp.gmail.com", 587);
                clientMail.EnableSsl = true;
                clientMail.Credentials = new NetworkCredential("gaussian1998@gmail.com", "cxnibfauxqwxaugi");
                /*("simon@cocomen-iot.com", "1q2w#E$R");*/
                /*************************************************/

                foreach (var item in query)
                {
                    /**************產生加密過的TaskGUID*****************/
                    GetEncode = servant.Encrypt(item.GUID.ToString());
                    var encrypt = HttpContext.Current.Server.UrlEncode(GetEncode);
                    tempString += filePath + encrypt + ",";
                    GetEncode = null;
                    /**************************************************/
                }
                //產生加密過的TaskGUID
                //clientMail.Send("cocomentw@gmail.com", "cocomentw@gmail.com"
                //   , "產生" + query.First().VirtualPrize.Name + "QRcode提醒",
                //   tempString);
                trans.Complete();
                return tempString;
            }

        }

        public MemoryStream GetQRCodeGuidByZip(long prizeId, Guid guid)
        {
            using (TransactionScope trans = new TransactionScope())
            {
                int index = 0;
                SymmetricEncryption servant = new SymmetricEncryption();
                string GetEncode = null;
                DateTime createtime = virtuaExchangeDataAccess.QueryByCondition(x => x.GUID == guid).FirstOrDefault().CreateDateTime;
                var query = virtuaExchangeDataAccess.QueryByCondition(x => x.PrizeId == prizeId
                && x.CreateDateTime.Hour == createtime.Hour
                && x.CreateDateTime.Minute == createtime.Minute
                && x.Type == (int)VirtualExchangeRecordTypeCode.QRCord
                && x.Account == "0000000000"
                && x.DueDateTime >= DateTime.UtcNow
                && x.Status == (int)VirtualExchangeStatusTypeCode.UnUsed);
                string prizename = query.FirstOrDefault().VirtualPrize.Name;

                //寄信
                var txtstring = GetQRCodeGuidToMail(query);

                MemoryStream zipToOpen = new MemoryStream();
                ZipArchiveEntry zipArchiveEntry;
                using (var archive = new ZipArchive(zipToOpen, ZipArchiveMode.Create, true))
                {
                    foreach (var item in query)
                    {
                        string filename = String.Format("{0}(QRCode)_{1}.jpg", prizename, index);
                        GetEncode = servant.Encrypt(item.GUID.ToString());
                        var encrypt = HttpContext.Current.Server.UrlEncode(GetEncode);
                        string PageSwitchURL = filePath + encrypt;
                        Optional<MemoryStream> result = QRCodeGenerator.GetQRCodeImage(PageSwitchURL);
                        zipArchiveEntry = archive.CreateEntry(filename, CompressionLevel.Fastest);
                        var data = result.Value.ToArray();
                        using (var zipStream = zipArchiveEntry.Open())
                        {
                            zipStream.Write(data, 0, data.Length);
                        }
                        index++;
                    }

                    string txtfilename = String.Format("{0}(QRCode)_{1}.txt", prizename, index);
                    zipArchiveEntry = archive.CreateEntry(txtfilename, CompressionLevel.Fastest);
                    MemoryStream txtresult = new MemoryStream(Encoding.UTF8.GetBytes(txtstring));
                    var txtdata = txtresult.ToArray();
                    using (var zipStream = zipArchiveEntry.Open())
                    {
                        zipStream.Write(txtdata, 0, txtdata.Length);
                    }

                }

                trans.Complete();
                return zipToOpen;
            }

        }

        /// <summary>
        /// 取得虛擬兌獎記錄列表(For API)
        /// </summary>
        /// <returns></returns>
        public Optional<List<VirtualExchangeRecordListViewModel>> List(string timeZone)
        {
            return logger.TryCatch(() =>
            {
                List<VirtualExchangeRecordListViewModel> vms = new List<VirtualExchangeRecordListViewModel>();
                IQueryable<VirtualExchangeRecord> query = virtuaExchangeDataAccess.QueryByCondition(x => x.Account == account && x.VirtualPrize.DueDateTime >= DateTime.UtcNow).OrderBy(x => x.Status).ThenByDescending(x => x.CreateDateTime);

                if (query != null)
                {
                    vms = AutoMapperInstance.ConvertList<VirtualExchangeRecord, VirtualExchangeRecordListViewModel>(query,
                    (dbm, vm) =>
                    {
                        vm.Title = dbm.VirtualPrize.Title;
                        vm.Name = dbm.VirtualPrize.Name;
                        vm.Description = dbm.VirtualPrize.Description;
                        vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone).Regular();
                        vm.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.VirtualPrize.DueDateTime.Value, timeZone).Regular();
                        vm.Status = dbm.VirtualExchangeStatus.StatusName;
                        vm.PrizeTypeName = dbm.VirtualPrize.PrizeRule.PrizeRuleType.TypeName;
                        vm.AwardRecordGuid = dbm.GUID;

                        var mascotGiftPrize = memberContext.MascotGiftPrize.FirstOrDefault(g => g.PrizeGuid == dbm.VirtualPrize.GUID);
                        if (mascotGiftPrize != null)
                        {
                            vm.ThumbUrl =
                            new List<string> { $"http://{picPath}/upload/{mascotGiftPrize.MascotPhoto.ControllerName}/{mascotGiftPrize.PhotoId}{mascotGiftPrize.MascotPhoto.ExtensionName}" };
                        }
                        else
                        {
                            vm.ThumbUrl = dbm.VirtualPrize.Picture.Select(m => path + m.FileName);
                        }

                        vm.Client = GetClientDetail(dbm.VirtualPrize.ClientGUID);
                    });
                }
                return Optional<List<VirtualExchangeRecordListViewModel>>.Ok(vms);
            });
        }

        private ClientDetailViewModel GetClientDetail(Guid clientGUID)
        {
            ClientDetailViewModel vm = new ClientDetailViewModel();
            var query = clientDataAccess.QueryByCondition(x => x.ClientGUID == clientGUID);
            if (query != null)
            {
                vm = AutoMapperInstance.ConvertModel<Client, ClientDetailViewModel>(query.Single());
            }
            return vm;
        }

        /// <summary>
        /// 兌換虛擬票券(For API)
        /// </summary>
        /// <returns></returns>
        public Optional<string> UseVirtualPrize(VirtualExchangeRecordUsedViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                VirtualExchangeRecord virtualExchange = virtuaExchangeDataAccess.QueryByCondition(x => x.GUID == vm.GUID).FirstOrDefault();

                if (virtualExchange != null && virtualExchange.Status == (int)VirtualExchangeStatusTypeCode.UnUsed)
                {
                    virtualExchange.Status = (int)VirtualExchangeStatusTypeCode.Used;
                    virtualExchange.UpdateDateTime = DateTime.UtcNow;
                    virtuaExchangeDataAccess.Update(virtualExchange);
                    return Optional<string>.Ok("success");
                }
                return Optional<string>.Error("兌換失敗");
            });
        }

        /// <summary>
        /// 特約商APP 取得虛擬兌獎記錄列表(For Client API)
        /// </summary>
        /// <returns></returns>
        public Optional<List<ClientVirtualPrizeExchangeListViewModel>> GetClientVirtualPrizeExchangeList(string account, string timeZone)
        {
            return logger.TryCatch(() =>
            {
                List<ClientVirtualPrizeExchangeListViewModel> vms = new List<ClientVirtualPrizeExchangeListViewModel>();
                List<ClientVirtualPrizeExchangeListViewModel> vm = new List<ClientVirtualPrizeExchangeListViewModel>();


                Client client = GetClientGUIDByAccount(account);

                if (client == null)
                    return Optional<List<ClientVirtualPrizeExchangeListViewModel>>.Error("商店不存在", 401);

                IQueryable<VirtualExchangeRecord> query = virtuaExchangeDataAccess.QueryByCondition(x =>
                    x.VirtualPrize.ClientGUID == client.ClientGUID
                    && x.VirtualExchangeRecordDetail == null ?
                    true : x.VirtualExchangeRecordDetail.Type == (int)ExchangeTypeName.PickUpYouself
                ).OrderByDescending(x => x.CreateDateTime);


                IQueryable<ExchangeRecord> entity_query = exchangeRecordDataAccess.QueryByCondition(x =>
                    x.Prize.ClinetGUID == client.ClientGUID
                    && x.Type == (int)ExchangeTypeName.PickUpYouself
                ).OrderByDescending(x => x.CreateDateTime);

                if (client.ManagerSeparated)
                {
                    var managerid = client.Manager.Where(m => m.Account == account).FirstOrDefault().Id;
                    query = query.Where(q => q.VirtualExchangeRecordDetail.ManagerId == managerid);
                    entity_query = entity_query.Where(e => e.ManagerId == managerid);
                }


                if (query != null)
                {
                    vms = GetVirtualPrizeList(query, timeZone);
                    vm = GetPrizeList(entity_query, timeZone);
                    vms = vms.Concat(vm).OrderByDescending(x => x.CreateDateTime).ToList();

                    return Optional<List<ClientVirtualPrizeExchangeListViewModel>>.Ok(vms);
                }
                return Optional<List<ClientVirtualPrizeExchangeListViewModel>>.Error("未查到兌換資料");
            });
        }

        private List<ClientVirtualPrizeExchangeListViewModel> GetVirtualPrizeList(IQueryable<VirtualExchangeRecord> query, string timeZone)
        {
            List<ClientVirtualPrizeExchangeListViewModel> vms = new List<ClientVirtualPrizeExchangeListViewModel>();

            vms = AutoMapperInstance.ConvertList<VirtualExchangeRecord, ClientVirtualPrizeExchangeListViewModel>(query,
            (dbm, vm) =>
            {
                vm.MemberAccount = GetPhoneLastThreeNum(dbm.Account);
                var prize = virtualPrizeDataAccess.QueryByCondition(x => x.Id == dbm.PrizeId).SingleOrDefault();
                vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone).Regular();
                vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.UpdateDateTime.Value, timeZone).Regular();
                vm.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.DueDateTime.Value, timeZone).Regular();

                using (ExchangeRecordServant servant = new ExchangeRecordServant())
                {
                    vm.Status = dbm.VirtualExchangeRecordDetail == null ?
                        dbm.VirtualExchangeStatus.StatusName :
                            servant.TicketUsed(dbm.VirtualExchangeRecordDetail.Status) ?
                                "已兌換" :
                                    dbm.DueDateTime < DateTime.UtcNow ?
                                        "過期" : "未兌換";
                }

                //if (dbm.VirtualExchangeStatus.Id == (int)VirtualExchangeStatusTypeCode.UnUsed)
                //{
                //    bool checkDueDateTime = CheckDueDateTime(dbm.VirtualPrize.DueDateTime.Value);
                //    vm.Status = (checkDueDateTime == false) ? vm.Status : "過期";
                //}

                vm.PrizeName = dbm.VirtualPrize.Name;
                vm.PrizeTypeName = dbm.VirtualPrize.PrizeRule.PrizeRuleType.TypeName;
                vm.AwardRecordGuid = dbm.GUID;
                vm.AttributeId = dbm.VirtualPrize.AttributeId;

                var mascotGiftPrize = memberContext.MascotGiftPrize.FirstOrDefault(g => g.PrizeGuid == dbm.VirtualPrize.GUID);
                if (mascotGiftPrize != null)
                {
                    vm.ThumbUrl =
                    new List<string> { $"http://{picPath}/upload/{mascotGiftPrize.MascotPhoto.ControllerName}/{mascotGiftPrize.PhotoId}{mascotGiftPrize.MascotPhoto.ExtensionName}" };
                }
                else
                {
                    vm.ThumbUrl = dbm.VirtualPrize.Picture.Select(m => path + m.FileName);
                }
            });
            return vms;
        }

        private List<ClientVirtualPrizeExchangeListViewModel> GetPrizeList(IQueryable<ExchangeRecord> query, string timeZone)
        {
            List<ClientVirtualPrizeExchangeListViewModel> vms = new List<ClientVirtualPrizeExchangeListViewModel>();

            vms = AutoMapperInstance.ConvertList<ExchangeRecord, ClientVirtualPrizeExchangeListViewModel>(query,
            (dbm, vm) =>
            {
                vm.MemberAccount = GetPhoneLastThreeNum(dbm.Account);
                var prize = prizeDataAccess.QueryByCondition(x => x.Id == dbm.PrizeId).SingleOrDefault();
                vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone).Regular();
                vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.UpdateDateTime.Value, timeZone).Regular();
                vm.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.DueDateTime.Value, timeZone).Regular();

                using (ExchangeRecordServant servant = new ExchangeRecordServant())
                {
                    vm.Status = servant.TicketUsed(dbm.Status) ?
                        "已兌換" :
                            dbm.DueDateTime < DateTime.UtcNow ?
                                        "過期" : "未兌換";
                }

                vm.PrizeName = dbm.Prize.Name;
                vm.PrizeTypeName = dbm.Prize.PrizeRule.PrizeRuleType.TypeName;
                vm.AwardRecordGuid = dbm.GUID;
                vm.AttributeId = dbm.Prize.AttributeId;

                //var mascotGiftPrize = memberContext.MascotGiftPrize.FirstOrDefault(g => g.PrizeGuid == dbm.VirtualPrize.GUID);
                //if (mascotGiftPrize != null)
                //{
                //    vm.ThumbUrl =
                //    new List<string> { $"http://{picPath}/upload/{mascotGiftPrize.MascotPhoto.ControllerName}/{mascotGiftPrize.PhotoId}{mascotGiftPrize.MascotPhoto.ExtensionName}" };
                //}
                //else
                //{
                vm.ThumbUrl = dbm.Prize.Picture.Select(m => path + m.FileName);
                //}
            });
            return vms;
        }

        public Optional<VirtualExchangeQRCreateViewModel> InitVirtualPrizeAdd()
        {
            return logger.TryCatch(() =>
            {
                VirtualExchangeQRCreateViewModel vm = new VirtualExchangeQRCreateViewModel();
                vm.VirtualPrizeList = GetVirtualPrizeListData();
                return Optional<VirtualExchangeQRCreateViewModel>.Ok(vm);
            });
        }

        private List<SelectListItem> GetVirtualPrizeListData()
        {
            var prizeList = virtualPrizeDataAccess.QueryByCondition(x => x.Inventory > 0 && x.DueDateTime.Value.CompareTo(DateTime.UtcNow) > 0 && x.IsAudit == true && x.Publish == true).ToList();

            var PrizeSelectList = InitSelectList();

            if (prizeList.Count != 0)
            {
                PrizeSelectList.AddRange(prizeList.Select(l => new SelectListItem()
                {
                    Value = l.GUID.ToString(),
                    Text = l.Name + " ( 到期時間：" + TimeZoneFactory.GetTimeByZoneInfo(l.DueDateTime, "Taipei") + " ) "
                }));
            }

            return PrizeSelectList;
        }

        private List<SelectListItem> InitSelectList()
        {
            List<SelectListItem> initSelectList = new List<SelectListItem>();
            initSelectList.Add(new SelectListItem() { Value = Guid.Empty.ToString(), Text = "無" });

            return initSelectList;
        }

        /// <summary>
        /// 確認兌換券是否失效
        /// </summary>
        /// <param name="datetime"></param>
        /// <returns></returns>
        private bool CheckDueDateTime(DateTime datetime)
        {
            if (datetime.CompareTo(DateTime.UtcNow) > 0)
                return false;   //未失效
            return true;   //已失效
        }


        public Optional<MemoryStream> GetQRCode(string text)
        {
            var encrypt = HttpContext.Current.Server.UrlEncode(text);
            string PageSwitchURL = filePath + encrypt;
            Optional<MemoryStream> result = QRCodeGenerator.GetQRCodeImage(PageSwitchURL);
            return result;
        }

        public Optional<string> UseVirtualPrizeQR(string phone, VirtualExchangeQRApiViewModel vm)
        {
            return logger.Transaction(() =>
            {
                using (MemberServant servant = new MemberServant())
                {
                    var isExist = servant.CheckMemberExistByAccount(phone);
                    if (isExist)
                    {
                        var result = GetVirtualPrize(phone, vm);
                        return result;
                    }
                }
                return Optional<string>.Error("會員不存在", 405);
            });
        }

        private Optional<string> GetVirtualPrize(string phone, VirtualExchangeQRApiViewModel vm)
        {
            using (MemberServant servant = new MemberServant())
            {
                Guid QRcodeGuid = servant.ConvertQRCodeToGuid(vm.EnCode);
                var record = virtuaExchangeDataAccess.QueryByCondition(x => x.GUID == QRcodeGuid).FirstOrDefault();

                if (record != null && record.Account == "0000000000")
                {
                    var virtualPrize = virtualPrizeDataAccess.QueryByCondition(x => x.Id == record.PrizeId).FirstOrDefault();

                    var RecordisOverDue = servant.CheckOverDueDateTime(record.DueDateTime.Value);
                    var PrizeisOverDue = servant.CheckOverDueDateTime(virtualPrize.DueDateTime.Value);

                    if (RecordisOverDue && PrizeisOverDue)
                    {
                        record.Account = phone;
                        record.UpdateDateTime = DateTime.UtcNow;
                        virtuaExchangeDataAccess.Update(record);

                        return Optional<string>.Ok("兌換成功");
                    }
                    return Optional<string>.Error("獎品已過期,兌換失敗");
                }
                return Optional<string>.Error("查無此獎品,兌換失敗");
            }
        }

        public Optional<VirtualExchangeQRDetailViewModel> ScanVirtualPrizeQR(string phone, VirtualExchangeQRApiViewModel vm)
        {
            return logger.Transaction(() =>
            {
                using (MemberServant servant = new MemberServant())
                {
                    var isExist = servant.CheckMemberExistByAccount(phone);
                    if (isExist)
                    {
                        var result = ExchangeQRPrize(phone, vm);
                        return result;
                    }
                }
                return Optional<VirtualExchangeQRDetailViewModel>.Error("會員不存在", 405);
            });
        }

        private Optional<VirtualExchangeQRDetailViewModel> ExchangeQRPrize(string phone, VirtualExchangeQRApiViewModel vm)
        {
            using (MemberServant servant = new MemberServant())
            {
                Guid QRcodeGuid = servant.ConvertQRCodeToGuid(vm.EnCode);
                var record = virtuaExchangeDataAccess.QueryByCondition(x => x.GUID == QRcodeGuid).FirstOrDefault();
                VirtualExchangeQRDetailViewModel vms = new VirtualExchangeQRDetailViewModel();
                if (record != null)
                {
                    if (record.Account == "0000000000")
                    {
                        var virtualPrize = virtualPrizeDataAccess.QueryByCondition(x => x.Id == record.PrizeId).FirstOrDefault();

                        var RecordisOverDue = servant.CheckOverDueDateTime(record.DueDateTime.Value);
                        var PrizeisOverDue = servant.CheckOverDueDateTime(virtualPrize.DueDateTime.Value);

                        if (RecordisOverDue && PrizeisOverDue)
                        {
                            var member = memberDataAccess.QueryByCondition(x => x.Account == phone).FirstOrDefault();
                            if(member.MemberMarkDetail == null)
                            {
                                member.MemberMarkDetail = new MemberMarkDetail { PrizeBagRemind = true };
                            }
                            else
                            {
                                member.MemberMarkDetail.PrizeBagRemind = true;
                            }
                            

                            record.Account = phone;
                            record.CreateDateTime = DateTime.UtcNow;
                            record.DueDateTime = DateTime.UtcNow.AddDays(virtualPrize.KeepDays);
                            virtuaExchangeDataAccess.Update(record);

                            VirtualExchangeRecordDetail virtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                            {
                                Id = record.Id,
                                Status = (int)ExchangeStatusTypeCode.Prepareing,
                                Type = virtualPrize.ShippingType
                            };

                            virtualExchangeDetailDataAccess.Add(virtualExchangeRecordDetail);
                            vms.AwardRecordGuid = QRcodeGuid;
                            vms.isVirtual = 1;
                            vms.ShippingType = record.VirtualExchangeRecordDetail.Type;
                            vms.CanReservate = reservationPrizeSettingDataAccess.QueryByCondition(x => x.PrizeGuid == virtualPrize.GUID && x.IsPulish).Any();

                            return Optional<VirtualExchangeQRDetailViewModel>.Ok(vms);
                        }
                        return Optional<VirtualExchangeQRDetailViewModel>.Error("已過期，商品兌換請洽客服", 5678, new VirtualExchangeQRDetailViewModel { Text = String.Format("過期禮物QRCode => QRCodeGuid : {0} , PrizeName : {1} , RecordDueTime : {2} , PrizeDueTime ", QRcodeGuid, record.VirtualPrize.Name, record.DueDateTime, record.VirtualPrize.DueDateTime) });
                    }
                    if (record.Account == phone)
                        return Optional<VirtualExchangeQRDetailViewModel>.Error("已兌換，請至背包確認", 5678, new VirtualExchangeQRDetailViewModel { Text = String.Format("重複掃描禮物QRCode => QRCodeGuid : {0} , PrizeName : {1} , OwnerAccount : {2} , OwnerScanTime : {3} ", QRcodeGuid, record.VirtualPrize.Name, record.Account, record.CreateDateTime) });
                    else
                        return Optional<VirtualExchangeQRDetailViewModel>.Error("已被領取，無法重複獲得", 5678, new VirtualExchangeQRDetailViewModel { Text = String.Format("重複掃描禮物QRCode => QRCodeGuid : {0} , PrizeName : {1} , OwnerAccount : {2} , OwnerScanTime : {3} ", QRcodeGuid, record.VirtualPrize.Name, phone, record.CreateDateTime) });
                }
                return Optional<VirtualExchangeQRDetailViewModel>.Error("無此獎品,請重新掃描 !!", 5678, new VirtualExchangeQRDetailViewModel { Text = String.Format("掃無用禮物QRCode => Encode : {0} , QRCodeGuid : {1} ", vm.EnCode, QRcodeGuid) });
            }
        }

        public Optional<VirtualPrizeQRBundleSelectResponseViewModel> VirtualPrizeQRBundleSelect(string phone, VirtualPrizeQRBundleSelectRequestViewModel request)
        {
            return logger.Transaction(() =>
            {
                using (MemberServant servant = new MemberServant())
                {
                    VirtualPrizeQRBundleSelectResponseViewModel vm = new VirtualPrizeQRBundleSelectResponseViewModel();
                    Guid QRcodeGuid = servant.ConvertQRCodeToGuid(request.EnCode);

                    var record = virtuaExchangeDataAccess.QueryByCondition(x => x.GUID == QRcodeGuid).FirstOrDefault();
                    if (record != null)
                    {
                        if (record.Account == "0000000000")
                        {
                            var RecordisOverDue = servant.CheckOverDueDateTime(record.DueDateTime.Value);
                            var PrizeisOverDue = servant.CheckOverDueDateTime(record.VirtualPrize.DueDateTime.Value);

                            if (RecordisOverDue && PrizeisOverDue)
                            {
                                Guid prizeguid = record.VirtualPrize.GUID;
                                bool checkbundlemainvalid = prizeBundleRelationDataAccess.QueryByCondition(x => x.PrizeGuid == prizeguid && x.IsMain).Any();
                                if (checkbundlemainvalid)
                                {
                                    bool checkbundleprizevalid = prizeBundleRelationDataAccess.QueryByCondition(x => x.PrizeGuid == prizeguid && x.IsMain).FirstOrDefault()
                                        .PrizeBundleInfo.PrizeBundleRelationship.Where(x => x.PrizeGuid == request.PrizeGuid && x.Publish).Any();
                                    if (checkbundleprizevalid)
                                    {
                                        var prize = virtualPrizeDataAccess.QueryByCondition(x => x.GUID == request.PrizeGuid).FirstOrDefault();
                                        if (prize.DueDateTime > DateTime.UtcNow)
                                        {
                                            record.Account = phone;
                                            record.CreateDateTime = DateTime.UtcNow;
                                            record.DueDateTime = DateTime.UtcNow.AddDays(prize.KeepDays);
                                            record.PrizeId = prize.Id;
                                            virtuaExchangeDataAccess.Update(record);

                                            VirtualExchangeRecordDetail virtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                                            {
                                                Id = record.Id,
                                                Status = (int)ExchangeStatusTypeCode.Prepareing,
                                                Type = prize.ShippingType
                                            };

                                            virtualExchangeDetailDataAccess.Add(virtualExchangeRecordDetail);
                                            vm.AwardRecordGuid = QRcodeGuid;
                                            vm.isVirtual = 1;
                                            vm.ShippingType = record.VirtualExchangeRecordDetail.Type;
                                            vm.CanReservate = reservationPrizeSettingDataAccess.QueryByCondition(x => x.PrizeGuid == prize.GUID && x.IsPulish).Any();

                                            return Optional<VirtualPrizeQRBundleSelectResponseViewModel>.Ok(vm);
                                        }
                                        return Optional<VirtualPrizeQRBundleSelectResponseViewModel>.Error("此獎品組合包內容物已經過期 !!", 5678, new VirtualPrizeQRBundleSelectResponseViewModel { Text = String.Format("被選擇的禮物已經過期QRCode => QRCodeGuid : {0} , PrizeName : {1}", QRcodeGuid, prize.Name) });
                                    }
                                    return Optional<VirtualPrizeQRBundleSelectResponseViewModel>.Error("此獎品組合包內容物無此選擇 !!", 5678, new VirtualPrizeQRBundleSelectResponseViewModel { Text = String.Format("過期禮物QRCode => QRCodeGuid : {0} , PrizeName : {1} , PrizeGuid : {2}", QRcodeGuid, record.VirtualPrize.Name, request.PrizeGuid) });
                                }
                                return Optional<VirtualPrizeQRBundleSelectResponseViewModel>.Error("此獎品不能使用組合包選擇功能 !!", 5678, new VirtualPrizeQRBundleSelectResponseViewModel { Text = String.Format("禮物QRCode不能使用組合包功能 => QRCodeGuid : {0} , QRCodePrizeName : {1} ", QRcodeGuid, record.VirtualPrize.Name) });
                            }
                            return Optional<VirtualPrizeQRBundleSelectResponseViewModel>.Error("獎品已過期,兌換失敗 !!", 5678, new VirtualPrizeQRBundleSelectResponseViewModel { Text = String.Format("過期禮物QRCode => QRCodeGuid : {0} , PrizeName : {1} , RecordDueTime : {2} , PrizeDueTime : {3} ", QRcodeGuid, record.VirtualPrize.Name, record.DueDateTime, record.VirtualPrize.DueDateTime) });
                        }
                        if (record.Account == phone)
                            return Optional<VirtualPrizeQRBundleSelectResponseViewModel>.Error("獎品已兌換過,請確認背包 !!", 5678, new VirtualPrizeQRBundleSelectResponseViewModel { Text = String.Format("相同人重複掃描禮物QRCode => QRCodeGuid : {0} , PrizeName : {1} , OwnerAccount : {2} , OwnerScanTime : {3} ", QRcodeGuid, record.VirtualPrize.Name, record.Account, record.CreateDateTime) });
                        else
                            return Optional<VirtualPrizeQRBundleSelectResponseViewModel>.Error("此獎品已經被領過了!!", 5678, new VirtualPrizeQRBundleSelectResponseViewModel { Text = String.Format("不同人重複掃描禮物QRCode => QRCodeGuid : {0} , PrizeName : {1} , OwnerAccount : {2} , OwnerScanTime : {3} ", QRcodeGuid, record.VirtualPrize.Name, phone, record.CreateDateTime) });
                    }
                    return Optional<VirtualPrizeQRBundleSelectResponseViewModel>.Error("無此獎品,請重新掃描 !!");
                }
            });
        }

        public Optional<TakeSerialNumberDetailResponseViewModel> TakeSerialNumberDetail(string phone, TakeSerialNumberDetailRequestViewModel vm)
        {
            return logger.Transaction(() =>
            {
                if (vm.IsVirtual)
                {
                    SerialNumberList serialnumber = new SerialNumberList();
                    var record = virtuaExchangeDataAccess.QueryByCondition(x => x.GUID == vm.Guid).FirstOrDefault();
                    if (record == null)
                    {
                        return Optional<TakeSerialNumberDetailResponseViewModel>.Error("查無此紀錄!!");
                    }
                    else
                    {
                        if (record.Account != phone)
                        {
                            return Optional<TakeSerialNumberDetailResponseViewModel>.Error("此紀錄所有人錯誤!!");
                        }
                    }
                    bool prizevalid = serialNumberListDataAccess.QueryByCondition(x => x.IsVirtual == true && x.PrizeGuid == record.VirtualPrize.GUID).Any();
                    if (prizevalid)
                    {
                        serialnumber = serialNumberListDataAccess.QueryByCondition(x => x.RecordGuid == record.GUID).FirstOrDefault();
                        if (serialnumber == null)
                        {
                            serialnumber = serialNumberListDataAccess.QueryByCondition(x => x.IsVirtual == true && x.PrizeGuid == record.VirtualPrize.GUID && x.RecordGuid == null).FirstOrDefault();
                            if (serialnumber != null)
                            {
                                serialnumber.RecordGuid = record.GUID;
                                serialnumber.UpdateDateTime = DateTime.UtcNow;
                                serialNumberListDataAccess.Update(serialnumber);
                            }
                            else
                            {
                                return Optional<TakeSerialNumberDetailResponseViewModel>.Error("此產品的序號已經領取完畢，請跟官方聯絡 !!");
                            }
                        }

                        if (record.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Shippping && record.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Arrival)
                            record.VirtualExchangeRecordDetail.Status = (int)ExchangeStatusTypeCode.Shippping;
                        else if (record.VirtualExchangeRecordDetail.Status == (int)ExchangeStatusTypeCode.Shippping)
                            record.VirtualExchangeRecordDetail.Status = (int)ExchangeStatusTypeCode.Arrival;
                        virtuaExchangeDataAccess.Update(record);

                        var shortcut = serialNumberShortCutDataAccess.QueryByCondition(x => x.PrizeGuid == serialnumber.PrizeGuid)
                        .Select(x => new { x.IosShortCut, x.AndroidShortCut }).FirstOrDefault();

                        TakeSerialNumberDetailResponseViewModel result = new TakeSerialNumberDetailResponseViewModel
                        {
                            PrizeName = record.VirtualPrize.Name,
                            PrizeTitle = record.VirtualPrize.Title,
                            SerialNumber = serialnumber.SerialNumber.Trim(),
                            PassWord = serialnumber.PassWord?.Trim(),
                            IosShortCut = shortcut?.IosShortCut?.Trim(),
                            AndoirdShortCut = shortcut?.AndroidShortCut?.Trim(),
                            UpdateDateTime = (DateTime)serialnumber.UpdateDateTime,
                            ThumUrl = record.VirtualPrize.Picture.Select(m => path + m.FileName).ToList()
                        };

                        if(record.VirtualPrize.PrizeRule.PrizeRuleType.TypeName == "養成遊戲")
                        {
                            var mascotGiftPrize = mascotGiftPrizeDataAccess.QueryByCondition(g => g.PrizeGuid == record.VirtualPrize.GUID).FirstOrDefault();
                            result.ThumUrl = new List<string>() { $"http://{picPath}/upload/{mascotGiftPrize.MascotPhoto.ControllerName}/{mascotGiftPrize.PhotoId}{mascotGiftPrize.MascotPhoto.ExtensionName}" };
                            
                        }


                        return Optional<TakeSerialNumberDetailResponseViewModel>.Ok(result);
                    }
                    else
                    {
                        return Optional<TakeSerialNumberDetailResponseViewModel>.Error("沒有此產品無序號功能，請跟官方聯絡 !!");
                    }
                }
                else
                {
                    SerialNumberList serialnumber = new SerialNumberList();
                    var record = exchangeRecordDataAccess.QueryByCondition(x => x.GUID == vm.Guid).FirstOrDefault();
                    if (record == null)
                    {
                        return Optional<TakeSerialNumberDetailResponseViewModel>.Error("查無此紀錄!!");
                    }
                    else
                    {
                        if (record.Account != phone)
                        {
                            return Optional<TakeSerialNumberDetailResponseViewModel>.Error("此紀錄所有人錯誤!!");
                        }
                    }
                    bool prizevalid = serialNumberListDataAccess.QueryByCondition(x => x.IsVirtual == false && x.PrizeGuid == record.Prize.GUID).Any();
                    if (prizevalid)
                    {
                        serialnumber = serialNumberListDataAccess.QueryByCondition(x => x.RecordGuid == record.GUID).FirstOrDefault();
                        if (serialnumber == null)
                        {
                            serialnumber = serialNumberListDataAccess.QueryByCondition(x => x.IsVirtual == false && x.PrizeGuid == record.Prize.GUID && x.RecordGuid == null).FirstOrDefault();
                            if (serialnumber != null)
                            {
                                serialnumber.RecordGuid = record.GUID;
                                serialnumber.UpdateDateTime = DateTime.UtcNow;

                                serialNumberListDataAccess.Update(serialnumber);

                            }
                            else
                            {
                                return Optional<TakeSerialNumberDetailResponseViewModel>.Error("此產品的序號已經領取完畢，請跟官方聯絡 !!");
                            }
                        }

                        if (record.Status != (int)ExchangeStatusTypeCode.Shippping && record.Status != (int)ExchangeStatusTypeCode.Arrival)
                            record.Status = (int)ExchangeStatusTypeCode.Shippping;
                        else if (record.Status == (int)ExchangeStatusTypeCode.Shippping)
                            record.Status = (int)ExchangeStatusTypeCode.Arrival;
                        exchangeRecordDataAccess.Update(record);

                        var shortcut = serialNumberShortCutDataAccess.QueryByCondition(x => x.PrizeGuid == serialnumber.PrizeGuid)
                       .Select(x => new { x.IosShortCut, x.AndroidShortCut }).FirstOrDefault();

                        TakeSerialNumberDetailResponseViewModel result = new TakeSerialNumberDetailResponseViewModel {
                            PrizeName = record.Prize.Name,
                            PrizeTitle = record.Prize.Title,
                            SerialNumber = serialnumber.SerialNumber.Trim(),
                            PassWord = serialnumber.PassWord?.Trim(),
                            IosShortCut = shortcut?.IosShortCut?.Trim(),
                            AndoirdShortCut = shortcut?.AndroidShortCut?.Trim(),
                            ThumUrl = record.Prize.Picture.Select(m => path + m.FileName).ToList(),
                            UpdateDateTime = (DateTime)serialnumber.UpdateDateTime
                        };


                        if (record.Prize.PrizeRule.PrizeRuleType.TypeName == "養成遊戲")
                        {
                            var mascotGiftPrize = mascotGiftPrizeDataAccess.QueryByCondition(g => g.PrizeGuid == record.Prize.GUID).FirstOrDefault();
                            result.ThumUrl = new List<string>() { $"http://{picPath}/upload/{mascotGiftPrize.MascotPhoto.ControllerName}/{mascotGiftPrize.PhotoId}{mascotGiftPrize.MascotPhoto.ExtensionName}" };
                        }

                        return Optional<TakeSerialNumberDetailResponseViewModel>.Ok(result);
                    }
                    else
                    {
                        return Optional<TakeSerialNumberDetailResponseViewModel>.Error("沒有此產品無序號功能，請跟官方聯絡 !!");
                    }
                }
            });
        }

        public Optional<List<SerialNumberIndexViewModel>> SerialNumberIndex()
        {
            return logger.Transaction(() =>
            {
                var query = serialNumberListDataAccess.QueryByCondition(x => true)
                .GroupBy(x => new { x.PrizeGuid, x.IsVirtual }, (key, details) => new SerialNumberIndexViewModel
                {
                    PrizeGuid = key.PrizeGuid,
                    IsVirtual = key.IsVirtual,
                    TotalAmount = details.Count(),
                    UsedAmount = details.Where(x => x.RecordGuid != null).Count(),
                }).ToList();
                foreach (var item in query)
                {
                    if (item.IsVirtual)
                    {
                        var prize = virtualPrizeDataAccess.QueryByCondition(x => x.GUID == item.PrizeGuid).FirstOrDefault();
                        item.PrizeName = prize.Name;
                        item.PrizeTitle = prize.Title;
                        item.PrizeRule = prize.PrizeRule.PrizeRuleType.TypeName;
                        var client = clientDataAccess.QueryByCondition(x => x.ClientGUID == prize.ClientGUID).FirstOrDefault();
                        item.ClientName = client.Name;
                    }
                    else
                    {
                        var prize = prizeDataAccess.QueryByCondition(x => x.GUID == item.PrizeGuid).FirstOrDefault();
                        item.PrizeName = prize.Name;
                        item.PrizeTitle = prize.Title;
                        item.PrizeRule = prize.PrizeRule.PrizeRuleType.TypeName;
                        item.ClientName = null;
                    }
                }
                return Optional<List<SerialNumberIndexViewModel>>.Ok(query);
            });
        }

        public Optional<List<SerialNumberDetailListViewModel>> SerialNumberDetailList(Guid guid, bool isvirtual)
        {
            return logger.Transaction(() =>
            {
                if (isvirtual)
                {
                    var query = serialNumberListDataAccess.QueryByCondition(x => x.PrizeGuid == guid)
                    .GroupJoin(virtuaExchangeDataAccess.QueryByCondition(x => true), x => x.RecordGuid, y => y.GUID,
                        (x, y) => new { number = x, record = y })
                    .SelectMany(x => x.record.DefaultIfEmpty(),
                        (x, y) => new
                        {
                            x.number,
                            y.Account
                        })
                    .GroupJoin(memberDataAccess.QueryByCondition(x => true), x => x.Account, y => y.Account,
                        (x, y) => new { x.number, member = y })
                    .SelectMany(x => x.member.DefaultIfEmpty(),
                        (x, y) => new SerialNumberDetailListViewModel
                        {
                            Account = y.Account,
                            Name = y.Name,
                            SerialNumber = x.number.SerialNumber,
                            PassWord = x.number.PassWord,
                            CreateDateTime = x.number.CreateDateTime,
                            UpdateDateTime = x.number.UpdateDateTime
                        }).ToList();
                    return Optional<List<SerialNumberDetailListViewModel>>.Ok(query);
                }
                else
                {
                    var query = serialNumberListDataAccess.QueryByCondition(x => x.PrizeGuid == guid)
                    .GroupJoin(exchangeRecordDataAccess.QueryByCondition(x => true), x => x.RecordGuid, y => y.GUID,
                        (x, y) => new { number = x, record = y })
                    .SelectMany(x => x.record.DefaultIfEmpty(),
                        (x, y) => new
                        {
                            x.number,
                            y.Account
                        })
                    .GroupJoin(memberDataAccess.QueryByCondition(x => true), x => x.Account, y => y.Account,
                        (x, y) => new { x.number, member = y })
                    .SelectMany(x => x.member.DefaultIfEmpty(),
                        (x, y) => new SerialNumberDetailListViewModel
                        {
                            Account = y.Account,
                            Name = y.Name,
                            SerialNumber = x.number.SerialNumber,
                            PassWord = x.number.PassWord,
                            CreateDateTime = x.number.CreateDateTime,
                            UpdateDateTime = x.number.UpdateDateTime
                        }).ToList();
                    return Optional<List<SerialNumberDetailListViewModel>>.Ok(query);
                }
            });
        }

        public Optional<List<SerialNumberShortCutIndexViewModel>> SerialNumberShortCutIndex()
        {
            return logger.Transaction(() =>
            {
                var prize = virtualPrizeDataAccess.QueryByCondition(x => x.ShippingType == (int)ExchangeTypeName.SerialNumber)
                .Select(x => new { PrizeGuid = x.GUID, PrizeName = x.Name, PrizeTitle = x.Title, PrizeRule = x.PrizeRule.PrizeRuleType.TypeName })
                .Concat(prizeDataAccess.QueryByCondition(x => x.ShippingType == (int)ExchangeTypeName.SerialNumber)
                .Select(x => new { PrizeGuid = x.GUID, PrizeName = x.Name, PrizeTitle = x.Title, PrizeRule = x.PrizeRule.PrizeRuleType.TypeName }));

                var vm = serialNumberShortCutDataAccess.QueryByCondition(x => true)
                .Join(prize, x => x.PrizeGuid, y => y.PrizeGuid, (x, y) => new SerialNumberShortCutIndexViewModel
                {
                    Id = x.Id,
                    PrizeName = y.PrizeName,
                    PrizeTitle = y.PrizeTitle,
                    PrizeRule = y.PrizeRule,
                    IosShortCut = x.IosShortCut,
                    AndroidShortCut = x.AndroidShortCut,
                    CreateDateTime = x.CreateDateTime
                }).ToList();

                return Optional<List<SerialNumberShortCutIndexViewModel>>.Ok(vm);

            });
        }

        public Optional<SerialNumberShortCutDetailViewModel> SerialNumberShortCutDetail(long Id)
        {
            return logger.Transaction(() =>
            {
                var vm = serialNumberShortCutDataAccess.QueryByCondition(x => x.Id == Id)
                .Select(x => new SerialNumberShortCutDetailViewModel { Id = x.Id, IosShortCut = x.IosShortCut, AndroidShortCut = x.AndroidShortCut })
                .FirstOrDefault();
                return Optional<SerialNumberShortCutDetailViewModel>.Ok(vm);
            });
        }

        public Optional<string> SerialNumberShortCutDetail(SerialNumberShortCutDetailViewModel vm)
        {
            return logger.Transaction(() =>
            {
                var item = serialNumberShortCutDataAccess.QueryByCondition(x => x.Id == vm.Id).FirstOrDefault();
                item.IosShortCut = vm.IosShortCut?.Trim();
                item.AndroidShortCut = vm.AndroidShortCut?.Trim();
                serialNumberShortCutDataAccess.Update(item);
                return Optional<string>.Ok("Success!");

            });
        }
        public Optional<SerialNumberCreateViewModel> InitSerialNumberCreate()
        {
            return logger.Transaction(() =>
            {
                SerialNumberCreateViewModel vm = new SerialNumberCreateViewModel();
                var prize = virtualPrizeDataAccess.QueryByCondition(x => x.ShippingType == (int)ExchangeTypeName.SerialNumber && x.DueDateTime > DateTime.UtcNow && x.Publish)
                .Select(x => new { x.GUID, x.Name, x.Title, PrizeRule = x.PrizeRule.PrizeRuleType.TypeName })
                .Concat(prizeDataAccess.QueryByCondition(x => x.ShippingType == (int)ExchangeTypeName.SerialNumber)
                .Select(x => new { x.GUID, x.Name, x.Title, PrizeRule = x.PrizeRule.PrizeRuleType.TypeName }));
                if (prize != null)
                {
                    List<SelectListItem> list = new List<SelectListItem>();
                    foreach (var item in prize)
                    {
                        list.Add(new SelectListItem
                        {
                            Value = item.GUID.ToString(),
                            Text = String.Format("{0}-{1}({2})", item.PrizeRule, item.Name, item.Title)
                        });
                    }
                    vm.Prize = list;
                }
                return Optional<SerialNumberCreateViewModel>.Ok(vm);
            });
        }

        public Optional<string> SerialNumberCreate(SerialNumberCreateViewModel vm)
        {
            return logger.Transaction(() =>
            {
                Guid prizeguid = vm.PrizeGuid;
                bool isvirtual;
                if (virtualPrizeDataAccess.QueryByCondition(x => x.GUID == prizeguid).Any())
                    isvirtual = true;
                else if (prizeDataAccess.QueryByCondition(x => x.GUID == prizeguid).Any())
                    isvirtual = false;
                else
                    return Optional<string>.Error("獎品GUID錯誤!");

                if (vm.SerialNumber == null)
                    return Optional<string>.Error("序號不可為空值");

                var serialnumber = vm.SerialNumber.Split(',');
                var password = vm.PassWord?.Split(',');

                if (password != null)
                {
                    if (password.Count() != 0)
                        if (serialnumber.Count() != password.Count())
                            return Optional<string>.Error("對應數量不正確");
                }
                else if (serialnumber.Count() == 0)
                {
                    return Optional<string>.Error("序號輸入不可以是空值");
                }

                bool check = password == null;

                for (int i = 0; i < serialnumber.Count(); i++)
                {
                    if (!String.IsNullOrEmpty(serialnumber[i]))
                    {
                        serialNumberListDataAccess.Add(new SerialNumberList
                        {
                            PrizeGuid = prizeguid,
                            IsVirtual = isvirtual,
                            CreateDateTime = DateTime.UtcNow,
                            SerialNumber = serialnumber[i].Trim(),
                            PassWord = check ? null : password[i]
                        });
                    }
                }

                return Optional<string>.Ok("Success!!");
            });
        }

        public Optional<SerialNumberShortCutCreateViewModel> SerialNumberShortCutCreate()
        {
            return logger.Transaction(() =>
            {
                SerialNumberShortCutCreateViewModel vm = new SerialNumberShortCutCreateViewModel();

                var prizeguid = serialNumberShortCutDataAccess.QueryByCondition(y => true).Select(y => y.PrizeGuid).ToList();
                var prize = virtualPrizeDataAccess.QueryByCondition(x => x.ShippingType == (int)ExchangeTypeName.SerialNumber)
                .Select(x => new { PrizeGuid = x.GUID, PrizeName = x.Name, PrizeTitle = x.Title, PrizeRule = x.PrizeRule.PrizeRuleType.TypeName })
                .Concat(prizeDataAccess.QueryByCondition(x => x.ShippingType == (int)ExchangeTypeName.SerialNumber)
                .Select(x => new { PrizeGuid = x.GUID, PrizeName = x.Name, PrizeTitle = x.Title, PrizeRule = x.PrizeRule.PrizeRuleType.TypeName }))
                .Where(x => !prizeguid.Contains(x.PrizeGuid)).ToList();

                if (prize != null)
                {
                    List<SelectListItem> list = new List<SelectListItem>();
                    foreach (var item in prize)
                    {
                        list.Add(new SelectListItem
                        {
                            Value = item.PrizeGuid.ToString(),
                            Text = String.Format("{0}-{1}({2})", item.PrizeRule, item.PrizeName, item.PrizeTitle)
                        });
                    }
                    vm.PrizeList = list;
                }
                return Optional<SerialNumberShortCutCreateViewModel>.Ok(vm);
            });
        }

        public Optional<string> SerialNumberShortCutCreate(SerialNumberShortCutCreateViewModel vm)
        {
            return logger.Transaction(() =>
            {
                if (vm.PrizeGuid == null)
                    return Optional<string>.Error("");

                serialNumberShortCutDataAccess.Add(new SerialNumberShortCut
                {
                    PrizeGuid = vm.PrizeGuid,
                    IosShortCut = vm.IosShortCut?.Trim(),
                    AndroidShortCut = vm.AndroidShortCut?.Trim(),
                    CreateDateTime = DateTime.UtcNow
                });
                return Optional<string>.Ok("Success!");
            });
        }

        private VirtualPrize GetVirtualPrizeList(long prizeId)
        {
            var prize = virtualPrizeDataAccess.QueryByCondition(x => x.Id == prizeId).FirstOrDefault();
            return prize;
        }

        private Client GetClientGUIDByAccount(string account)
        {
            long clientId = managerDataAccess.QueryByCondition(x => x.Account == account).Select(x => x.ClientId).Single();
            Client client = clientDataAccess.QueryByCondition(x => x.ClientId == clientId).Single();
            return client;
        }

        public void InsertScanQRCodeErrorLog(string account, string text)
        {
            var log = new ScanQRCodeErrorLog
            {
                Account = account,
                Text = text,
                CreateDateTime = DateTime.UtcNow
            };
            scanQRCodeErrorLogDataAccess.Add(log);
        }

        public string GetPhoneLastThreeNum(string phone)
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

        public void Dispose()
        {
            if (virtuaExchangeDataAccess != null)
            {
                virtuaExchangeDataAccess.Dispose();
            }
        }
    }
}
