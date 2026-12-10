using AutoMapper;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Format.DateFormat;
using Binodata.IoT.Library.Helper;
using Binodata.Libary.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel;
using Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Web.Configuration;
using System.Web.Mvc;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using Cocoma.ClawApp.Business.Common.Web;
using Cocoma.ClawApp.Business.ViewModels.Web;
using Cocoma.ClawApp.Business.CoreBusiness.Service;
using System.Data.Entity;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness
{
    public class ExchangeRecordServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        private string account = null;
        private GenericDataAccess<Prize> prizeDataAccess = null;
        private GenericDataAccess<VirtualPrize> virtualPrizeDataAccess = null;
        private GenericDataAccess<ExchangeRecord> exchangeDataAccess = null;
        private GenericDataAccess<VirtualExchangeRecord> virtualExchangeDataAccess = null;
        private GenericDataAccess<VirtualExchangeRecordDetail> virtualExchangeRecordDetailDataAccess = null;
        private GenericDataAccess<View_PrizeRecord> view_prizerecordDataAccess = null;
        private GenericDataAccess<Shipping> shippingDataAccess = null;
        private GenericDataAccess<Client> clientDataAccess = null;
        private GenericDataAccess<Ball> ballDataAccess = null;
        private GenericDataAccess<Member.Entities.Member> memberDataAccess = null;
        private GenericDataAccess<MemberPocket> memberPocketDataAccess = null;
        private GenericDataAccess<MemberPocketLog> memberPocketLogDataAccess = null;
        private GenericDataAccess<ExchangeStatus> exchangeStatusDataAccess = null;
        private GenericDataAccess<NewsTicker> newsTickerDataAccess = null;
        private GenericDataAccess<MascotGiftPrize> mascotGiftPrizeDataAccess = null;
        private GenericDataAccess<RecycleRecordLog> recycleRecordLogDataAccess = null;
        private GenericDataAccess<MemberMessage> memberMessageDataAccess = null;
        private GenericDataAccess<ReservationSettingDateTime> reservationSettingDateTimeDataAccess = null;
        private GenericDataAccess<ReservationPrizeSetting> reservationPrizeSettingDataAccess = null;

        private IUnitOfWork unitofWork = null;

        private static string timeZone = null;
        private UserInfo user = null;

        private string picPath = WebConfigurationManager.AppSettings["FTPpath"];
        string path = null;

        private COCOMA_MEMBER_DBEntities memberContext;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="cellphone">使用者手機</param>
        public ExchangeRecordServant(string cellphone)
        {
            InitDataAccess();
            account = cellphone;
            path = "http://" + picPath + "/upload/Prize/";
            memberContext = new COCOMA_MEMBER_DBEntities();
        }

        public ExchangeRecordServant(UserInfo userInfo)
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
        public ExchangeRecordServant()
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
            exchangeDataAccess = new GenericDataAccess<ExchangeRecord>(unitofWork);
            virtualExchangeDataAccess = new GenericDataAccess<VirtualExchangeRecord>(unitofWork);
            virtualExchangeRecordDetailDataAccess = new GenericDataAccess<VirtualExchangeRecordDetail>(unitofWork);
            view_prizerecordDataAccess = new GenericDataAccess<View_PrizeRecord>(unitofWork);
            shippingDataAccess = new GenericDataAccess<Shipping>(unitofWork);
            clientDataAccess = new GenericDataAccess<Client>(unitofWork);
            ballDataAccess = new GenericDataAccess<Ball>(unitofWork);
            memberDataAccess = new GenericDataAccess<Member.Entities.Member>(unitofWork);
            memberPocketDataAccess = new GenericDataAccess<MemberPocket>(unitofWork);
            memberPocketLogDataAccess = new GenericDataAccess<MemberPocketLog>(unitofWork);
            exchangeStatusDataAccess = new GenericDataAccess<ExchangeStatus>(unitofWork);
            newsTickerDataAccess = new GenericDataAccess<NewsTicker>(unitofWork);
            mascotGiftPrizeDataAccess = new GenericDataAccess<MascotGiftPrize>(unitofWork);
            recycleRecordLogDataAccess = new GenericDataAccess<RecycleRecordLog>(unitofWork);
            memberMessageDataAccess = new GenericDataAccess<MemberMessage>(unitofWork);
            reservationSettingDateTimeDataAccess = new GenericDataAccess<ReservationSettingDateTime>(unitofWork);
            reservationPrizeSettingDataAccess = new GenericDataAccess<ReservationPrizeSetting>(unitofWork);
        }



        /// <summary>
        /// 取得兌獎記錄列表(For API)
        /// </summary>
        /// <returns></returns>
        public Optional<List<ExchangeRecordListViewModel>> List(string timeZone)
        {
            return logger.TryCatch(() =>
            {
                List<ExchangeRecordListViewModel> vm = new List<ExchangeRecordListViewModel>();

                IQueryable<ExchangeRecord> query = exchangeDataAccess.QueryByCondition(x => x.Account == account).OrderByDescending(x => x.CreateDateTime);

                foreach (var item in query)
                {
                    ExchangeRecordListViewModel data = new ExchangeRecordListViewModel
                    {
                        CreateTime = TimeZoneFactory.GetTimeByZoneInfo(item.CreateDateTime, timeZone).Regular(),
                        PrizeName = item.PrizeName,
                        ContactName = item.ContactName,
                        ContactPhone = item.ContactPhone,
                        ContactAddress = item.ContactAddress,
                        PostalCode = item.PostalCode,
                        ShippingNo = item.ShippingNo,
                        ShippingTime = item.ShippingTime != null ? item.ShippingTime.Value.ToString("yyyyMMddHHmmss") : "",
                        Status = item.ExchangeStatus.StatusName,
                        PrizeTypeName = item.Prize.PrizeRule.PrizeRuleType.TypeName,
                        AwardRecordGuid = item.GUID,
                        AttributeId = item.Prize.AttributeId,
                        Type = item.Type
                    };

                    if (item.Shipping != null)
                    {
                        data.ShippingName = item.Shipping.ShippingName;
                        data.ShippingContactPhone = item.Shipping.ShippingContactPhone;
                        data.ShippingWebSite = item.Shipping.ShippingWebSite;
                    }

                    var mascotGiftPrize = memberContext.MascotGiftPrize.FirstOrDefault(g => g.PrizeGuid == item.Prize.GUID);
                    if (mascotGiftPrize != null)
                    {
                        data.ThumbUrl = $"http://{picPath}/upload/{mascotGiftPrize.MascotPhoto.ControllerName}/{mascotGiftPrize.PhotoId}{mascotGiftPrize.MascotPhoto.ExtensionName}";
                    }
                    else if (item.Prize.Picture.FirstOrDefault() != null)
                    {
                        data.ThumbUrl = path + item.Prize.Picture.FirstOrDefault().FileName;
                    }
                    vm.Add(data);
                }

                return Optional<List<ExchangeRecordListViewModel>>.Ok(vm);
            });
        }

        /// <summary>
        /// 取得兌獎記錄列表(For API)20190412
        /// </summary>
        /// <returns></returns>
        public Optional<PageResult<AwardRecordListViewModel>> ExchangeList(string timeZone, QueryVm param)
        {
            return logger.TryCatch(() =>
            {
                PageResult<AwardRecordListViewModel> pageResult = new PageResult<AwardRecordListViewModel>();
                List<AwardRecordListViewModel> vm = new List<AwardRecordListViewModel>();

                IQueryable<View_PrizeRecord> query = view_prizerecordDataAccess.QueryByCondition(x => x.Account == account).AsNoTracking().OrderByDescending(x => x.CreateDateTime);
                pageResult.CurrentPage = param.CurrentPage;
                pageResult.TotalNumber = query.Count();
                pageResult.PageSize = param.PageSize;
                query = query.Skip((param.CurrentPage - 1) * param.PageSize).Take(param.PageSize);

                var member = memberDataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault();
                if(member.MemberMarkDetail == null)
                {
                    member.MemberMarkDetail = new MemberMarkDetail { PrizeBagRemind = false };
                }
                else
                {
                    member.MemberMarkDetail.PrizeBagRemind = false;
                }
                memberDataAccess.Update(member);

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<View_PrizeRecord, AwardRecordListViewModel>(query, (dbs, vms) =>
                    {
                        if (dbs.Type == (int)ExchangeTypeName.PickUpYouself)
                        {
                            vms.Expired = dbs.DueDateTime >= DateTime.UtcNow ? false : true;
                            if (dbs.Status == (int)ExchangeStatusTypeCode.Prepareing
                            || dbs.Status == (int)ExchangeStatusTypeCode.Cancel
                            || dbs.Status == (int)ExchangeStatusTypeCode.PickUpYouself
                            || dbs.Status == (int)ExchangeStatusTypeCode.DataError
                            || dbs.Status == (int)ExchangeStatusTypeCode.Shippping)
                            {
                                if (dbs.ShippingTime == null)
                                {
                                    vms.Completed = false;
                                }
                                else
                                    vms.Completed = true;
                            }
                            else
                                vms.Completed = true;
                        }

                        else
                        {
                            vms.Expired = false;

                            if (dbs.Type == (int)ExchangeTypeName.Delivery)
                            {
                                if (dbs.Status == (int)ExchangeStatusTypeCode.Prepareing
                                || dbs.Status == (int)ExchangeStatusTypeCode.Cancel
                                || dbs.Status == (int)ExchangeStatusTypeCode.PickUpYouself
                                || dbs.Status == (int)ExchangeStatusTypeCode.Reject
                                || dbs.Status == (int)ExchangeStatusTypeCode.DataError)
                                {
                                    if (dbs.ContactAddress == null
                                    || dbs.ContactName == null
                                    || dbs.ContactPhone == null
                                    || dbs.PostalCode == null)
                                    {
                                        vms.Completed = false;
                                    }
                                    else
                                    {
                                        vms.Completed = true;
                                    }
                                }
                                else
                                    vms.Completed = true;
                            }
                            else
                                vms.Completed = true;
                        }


                        vms.AwardRecordGuid = dbs.GUID;

                        vms.DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbs.DueDateTime, "Taipei").Regular();

                        vms.Used = (dbs.Status != (int)ExchangeStatusTypeCode.Prepareing
                        && dbs.Status != (int)ExchangeStatusTypeCode.PickUpYouself
                        && dbs.Status != (int)ExchangeStatusTypeCode.Cancel
                        && dbs.Status != (int)ExchangeStatusTypeCode.DataError
                        && dbs.Status != (int)ExchangeStatusTypeCode.Shippping)
                        ? true : false;


                        Guid prizeguid;
                        if (dbs.IsVirtual == false)
                        {
                            var exchangerecord = exchangeDataAccess.QueryByCondition(x => x.GUID == dbs.GUID).FirstOrDefault();
                            prizeguid = exchangerecord.Prize.GUID;
                            var mascotGiftPrize = memberContext.MascotGiftPrize.FirstOrDefault(g => g.PrizeGuid == exchangerecord.Prize.GUID);
                            if (mascotGiftPrize != null)
                            {
                                vms.ThumbUrl = $"http://{picPath}/upload/{mascotGiftPrize.MascotPhoto.ControllerName}/{mascotGiftPrize.PhotoId}{mascotGiftPrize.MascotPhoto.ExtensionName}";
                            }
                            else if (exchangerecord.Prize.Picture.FirstOrDefault() != null)
                            {
                                vms.ThumbUrl = path + exchangerecord.Prize.Picture.FirstOrDefault().FileName;
                            }
                        }
                        else
                        {
                            var virtualrecord = virtualExchangeDataAccess.QueryByCondition(x => x.GUID == dbs.GUID).FirstOrDefault();
                            prizeguid = virtualrecord.VirtualPrize.GUID;
                            var mascotGiftPrize = memberContext.MascotGiftPrize.FirstOrDefault(g => g.PrizeGuid == virtualrecord.VirtualPrize.GUID);
                            if (mascotGiftPrize != null)
                            {
                                vms.ThumbUrl =
                                 $"http://{picPath}/upload/{mascotGiftPrize.MascotPhoto.ControllerName}/{mascotGiftPrize.PhotoId}{mascotGiftPrize.MascotPhoto.ExtensionName}";
                            }
                            else
                            {
                                vms.ThumbUrl = path + virtualrecord.VirtualPrize.Picture.FirstOrDefault().FileName;
                            }
                        }

                        if (dbs.Type == (int)ExchangeTypeName.PickUpYouself)
                        {
                            if (dbs.ReservationId != null)
                            {
                                vms.IsReservation = (int)ReservedStatusCode.Reserved;
                            }
                            else
                            {
                                if (reservationPrizeSettingDataAccess.QueryByCondition(x => x.PrizeGuid == prizeguid && x.IsPulish).Any())
                                    vms.IsReservation = (int)ReservedStatusCode.None;
                                else
                                    vms.IsReservation = (int)ReservedStatusCode.NoneService;
                            }
                        }

                    });
                }

                pageResult.Data = vm;

                return Optional<PageResult<AwardRecordListViewModel>>.Ok(pageResult);
            });
        }

        public Optional<AwardDetailViewModel> SelfPickUpUpdate(SelfPickUpUpdateViewModel vm)
        {
            return logger.Transaction(() =>
            {
                if (vm.IsVirtual == 0)
                {
                    var exchangerecord = exchangeDataAccess.QueryByCondition(x => x.GUID == vm.RecordGuid).FirstOrDefault();
                    if (exchangerecord != null)
                    {
                        exchangerecord.Type = (int)ExchangeTypeName.PickUpYouself;
                        exchangerecord.Status = (int)ExchangeStatusTypeCode.Prepareing;
                        exchangerecord.UpdateDateTime = DateTime.UtcNow;
                        if (vm.ReservationId != null)
                        {
                            if (reservationSettingDateTimeDataAccess.QueryByCondition(x => x.Id == vm.ReservationId).Any())
                                exchangerecord.ReservationId = vm.ReservationId;
                        }
                        exchangeDataAccess.Update(exchangerecord);

                        var record = view_prizerecordDataAccess.QueryByCondition(x => x.GUID == exchangerecord.GUID).FirstOrDefault();
                        AwardDetailViewModel vms = GetRecordDetail(record);
                        return Optional<AwardDetailViewModel>.Ok(vms);
                    }
                    return Optional<AwardDetailViewModel>.Error("No Record!");
                }
                else if (vm.IsVirtual == 1)
                {
                    var virtualrecord = virtualExchangeDataAccess.QueryByCondition(x => x.GUID == vm.RecordGuid).FirstOrDefault();
                    if (virtualrecord != null)
                    {
                        if (virtualrecord.VirtualExchangeRecordDetail == null)
                        {
                            virtualrecord.VirtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                            {
                                Id = virtualrecord.Id
                            };
                        }
                        virtualrecord.Status = (int)VirtualExchangeStatusTypeCode.UnUsed;
                        virtualrecord.VirtualExchangeRecordDetail.Status = (int)ExchangeStatusTypeCode.Prepareing;

                        virtualrecord.VirtualExchangeRecordDetail.Type = (int)ExchangeTypeName.PickUpYouself;

                        virtualrecord.UpdateDateTime = DateTime.UtcNow;
                        if (vm.ReservationId != null)
                        {
                            if (reservationSettingDateTimeDataAccess.QueryByCondition(x => x.Id == vm.ReservationId).Any())
                                virtualrecord.VirtualExchangeRecordDetail.ReservationId = vm.ReservationId;
                        }
                        virtualExchangeDataAccess.Update(virtualrecord);

                        var record = view_prizerecordDataAccess.QueryByCondition(x => x.GUID == virtualrecord.GUID).FirstOrDefault();
                        AwardDetailViewModel vms = GetRecordDetail(record);
                        return Optional<AwardDetailViewModel>.Ok(vms);
                    }
                    return Optional<AwardDetailViewModel>.Error("No Record!");
                }
                else
                {
                    return Optional<AwardDetailViewModel>.Error("Error Parameter !");
                }
            });

        }

        public Optional<AwardDetailViewModel> UsedUpdate(UsedUpdateViewModel vm)
        {
            return logger.Transaction(() =>
            {
                if (vm.IsVirtual == 0)
                {
                    var exchangerecord = exchangeDataAccess.QueryByCondition(x => x.GUID == vm.RecordGuid).FirstOrDefault();
                    if (exchangerecord.Account == account)
                    {
                        if (exchangerecord != null)
                        {
                            if (exchangerecord.IsRecycle == false)
                            {
                                if (exchangerecord.Type == (int)ExchangeTypeName.PickUpYouself
                                    && (exchangerecord.Status == (int)ExchangeStatusTypeCode.Prepareing
                                    || exchangerecord.Status == (int)ExchangeStatusTypeCode.PickUpYouself
                                    || exchangerecord.Status == (int)ExchangeStatusTypeCode.Cancel
                                    || exchangerecord.Status == (int)ExchangeStatusTypeCode.DataError
                                    || exchangerecord.Status == (int)ExchangeStatusTypeCode.Reject)
                                    && exchangerecord.DueDateTime > DateTime.UtcNow)
                                {
                                    exchangerecord.Status = (int)ExchangeStatusTypeCode.Arrival;
                                    exchangerecord.UpdateDateTime = DateTime.UtcNow;
                                    exchangeDataAccess.Update(exchangerecord);

                                    var record = view_prizerecordDataAccess.QueryByCondition(x => x.GUID == exchangerecord.GUID).FirstOrDefault();
                                    AwardDetailViewModel vms = GetRecordDetail(record);
                                    return Optional<AwardDetailViewModel>.Ok(vms);
                                }
                                else
                                {
                                    return Optional<AwardDetailViewModel>.Error("Used OR Expired!");
                                }
                            }
                            else
                            {
                                return Optional<AwardDetailViewModel>.Error("此禮物已經系統回購無法使用 !!");
                            }
                        }
                        return Optional<AwardDetailViewModel>.Error("No Record!");
                    }
                    else
                    {
                        return Optional<AwardDetailViewModel>.Error("非" + account + "的兌換紀錄 !");
                    }

                }
                else if (vm.IsVirtual == 1)
                {
                    var virtualrecord = virtualExchangeDataAccess.QueryByCondition(x => x.GUID == vm.RecordGuid).FirstOrDefault();
                    if (virtualrecord.Account == account)
                    {
                        if (virtualrecord != null)
                        {
                            if (virtualrecord.VirtualExchangeRecordDetail == null)
                            {
                                virtualrecord.VirtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                                {
                                    Id = virtualrecord.Id,
                                    Type = (int)ExchangeTypeName.PickUpYouself,
                                    Status = virtualrecord.Status == (int)VirtualExchangeStatusTypeCode.UnUsed ?
                                    (int)ExchangeStatusTypeCode.PickUpYouself : (int)ExchangeStatusTypeCode.Arrival,
                                    IsRecycle = false
                                };
                            }

                            if (virtualrecord.VirtualExchangeRecordDetail.IsRecycle == false)
                            {
                                if (virtualrecord.VirtualExchangeRecordDetail.Type == (int)ExchangeTypeName.PickUpYouself
                                    && virtualrecord.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Arrival
                                    && virtualrecord.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Reject
                                    && virtualrecord.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Overtime
                                    && virtualrecord.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.ApprovedCancel
                                    && virtualrecord.DueDateTime > DateTime.UtcNow)
                                {
                                    virtualrecord.VirtualExchangeRecordDetail.Status = (int)ExchangeStatusTypeCode.Arrival;
                                    virtualrecord.Status = (int)VirtualExchangeStatusTypeCode.Used;
                                    virtualrecord.UpdateDateTime = DateTime.UtcNow;
                                    virtualExchangeDataAccess.Update(virtualrecord);

                                    var record = view_prizerecordDataAccess.QueryByCondition(x => x.GUID == virtualrecord.GUID).FirstOrDefault();
                                    AwardDetailViewModel vms = GetRecordDetail(record);
                                    return Optional<AwardDetailViewModel>.Ok(vms);
                                }
                                else
                                {
                                    return Optional<AwardDetailViewModel>.Error("Used OR Expired!");
                                }
                            }
                            else
                            {
                                return Optional<AwardDetailViewModel>.Error("此禮物已經系統回購無法使用 !!");
                            }


                        }
                        return Optional<AwardDetailViewModel>.Error("No Record!");
                    }
                    else
                    {
                        return Optional<AwardDetailViewModel>.Error("非" + account + "的兌換紀錄 !");
                    }

                }
                else
                {
                    return Optional<AwardDetailViewModel>.Error("Error Parameter !");
                }
            });
        }

        public Optional<UsedUpdateByManagerResponseViewModel> UsedUpdateByManager(UsedUpdateByManagerViewModel vm)
        {
            return logger.Transaction(() =>
            {
                var virtualrecord = virtualExchangeDataAccess.QueryByCondition(x => x.GUID == vm.RecordGuid).FirstOrDefault();
                var record = exchangeDataAccess.QueryByCondition(x => x.GUID == vm.RecordGuid).FirstOrDefault();
                if (virtualrecord != null)
                {
                    if (virtualrecord.Account == account)
                    {
                        if (virtualrecord.VirtualExchangeRecordDetail == null)
                        {
                            virtualrecord.VirtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                            {
                                Id = virtualrecord.Id,
                                Type = (int)ExchangeTypeName.PickUpYouself,
                                Status = virtualrecord.Status == (int)VirtualExchangeStatusTypeCode.UnUsed ?
                                (int)ExchangeStatusTypeCode.PickUpYouself : (int)ExchangeStatusTypeCode.Arrival,
                                IsRecycle = false
                            };
                        }

                        if (virtualrecord.VirtualExchangeRecordDetail.IsRecycle == false)
                        {
                            if (virtualrecord.VirtualExchangeRecordDetail.Type == (int)ExchangeTypeName.PickUpYouself
                                && virtualrecord.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Arrival
                                && virtualrecord.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Reject
                                && virtualrecord.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Overtime
                                && virtualrecord.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.ApprovedCancel
                                && virtualrecord.DueDateTime > DateTime.UtcNow)
                            {
                                var client = clientDataAccess.QueryByCondition(c => c.ClientGUID == virtualrecord.VirtualPrize.ClientGUID).FirstOrDefault();

                                if (client == null)
                                    return Optional<UsedUpdateByManagerResponseViewModel>.Error("查無此特約商 !");

                                var manager = client.Manager.Where(m => m.Account == vm.Code).FirstOrDefault();

                                if (manager == null)
                                    return Optional<UsedUpdateByManagerResponseViewModel>.Error("查無此分店 !");

                                virtualrecord.VirtualExchangeRecordDetail.ManagerId = manager.Id;
                                virtualrecord.VirtualExchangeRecordDetail.Status = (int)ExchangeStatusTypeCode.Arrival;
                                virtualrecord.Status = (int)VirtualExchangeStatusTypeCode.Used;
                                virtualrecord.UpdateDateTime = DateTime.UtcNow;
                                virtualExchangeDataAccess.Update(virtualrecord);

                                var vms = new UsedUpdateByManagerResponseViewModel
                                {
                                    PrizeName = virtualrecord.VirtualPrize.Name,
                                    ClientName = client.Name,
                                    ManagerName = manager.Name,
                                    UpdateDateTime = DateTime.UtcNow
                                };
                                if (manager.PushToken != null)
                                {
                                    var pushtoken = manager.PushToken;
                                    var title = "Cocoman 票卷使用";
                                    var text = virtualrecord.VirtualPrize.Name + "已使用";
                                    PushService servant = new PushService();
                                    servant.SendPushNotification(pushtoken, title, text, vms);
                                }


                                return Optional<UsedUpdateByManagerResponseViewModel>.Ok(vms);
                            }
                            else
                            {
                                return Optional<UsedUpdateByManagerResponseViewModel>.Error("已經使用或是過期了 !");
                            }
                        }
                        else
                        {
                            return Optional<UsedUpdateByManagerResponseViewModel>.Error("此禮物已經系統回購無法使用 !!");
                        }
                    }
                    else
                    {
                        return Optional<UsedUpdateByManagerResponseViewModel>.Error("非" + account + "的兌換紀錄 !");
                    }
                }
                else if (record != null)
                {
                    if (record.Account == account)
                    {
                        if (record.IsRecycle == false)
                        {
                            if (record.Type == (int)ExchangeTypeName.PickUpYouself
                                && record.Status != (int)ExchangeStatusTypeCode.Arrival
                                && record.Status != (int)ExchangeStatusTypeCode.Reject
                                && record.Status != (int)ExchangeStatusTypeCode.Overtime
                                && record.Status != (int)ExchangeStatusTypeCode.ApprovedCancel
                                && record.DueDateTime > DateTime.UtcNow)
                            {
                                var client = clientDataAccess.QueryByCondition(c => c.ClientGUID == record.Prize.ClinetGUID).FirstOrDefault();

                                if (client == null)
                                    return Optional<UsedUpdateByManagerResponseViewModel>.Error("查無此特約商 !");

                                var manager = client.Manager.Where(m => m.Account == vm.Code).FirstOrDefault();

                                if (manager == null)
                                    return Optional<UsedUpdateByManagerResponseViewModel>.Error("查無此分店 !");

                                record.ManagerId = manager.Id;
                                record.Status = (int)ExchangeStatusTypeCode.Arrival;
                                record.UpdateDateTime = DateTime.UtcNow;
                                exchangeDataAccess.Update(record);

                                var vms = new UsedUpdateByManagerResponseViewModel
                                {
                                    PrizeName = record.Prize.Name,
                                    ClientName = client.Name,
                                    ManagerName = manager.Name,
                                    UpdateDateTime = DateTime.UtcNow
                                };
                                if (manager.PushToken != null)
                                {
                                    var pushtoken = manager.PushToken;
                                    var title = "Cocoman 票卷使用";
                                    var text = record.Prize.Name + "已使用";
                                    PushService servant = new PushService();
                                    servant.SendPushNotification(pushtoken, title, text, vms);
                                }


                                return Optional<UsedUpdateByManagerResponseViewModel>.Ok(vms);
                            }
                            else
                            {
                                return Optional<UsedUpdateByManagerResponseViewModel>.Error("已經使用或是過期了 !");
                            }
                        }
                        else
                        {
                            return Optional<UsedUpdateByManagerResponseViewModel>.Error("此禮物已經系統回購無法使用 !!");
                        }
                    }
                    else
                    {
                        return Optional<UsedUpdateByManagerResponseViewModel>.Error("非" + account + "的兌換紀錄 !");
                    }
                }
                return Optional<UsedUpdateByManagerResponseViewModel>.Error("沒有此紀錄 !");

            });
        }

        public Optional<AwardDetailViewModel> ContactDataUpdate(ContactDataUpdateViewModel vm)
        {
            return logger.Transaction(() =>
            {
                if (vm.IsVirtual == 0)
                {
                    var exchangerecord = exchangeDataAccess.QueryByCondition(x => x.GUID == vm.RecordGuid).FirstOrDefault();

                    if (exchangerecord.Status != (int)ExchangeStatusTypeCode.Prepareing
                    && exchangerecord.Status != (int)ExchangeStatusTypeCode.Cancel)
                        return Optional<AwardDetailViewModel>.Error("無法修改資料，需修改資料請聯絡客服。");

                    if (exchangerecord != null)
                    {
                        exchangerecord.Type = (int)ExchangeTypeName.Delivery;
                        //exchangerecord.Status = (int)ExchangeStatusTypeCode.Prepareing;
                        exchangerecord.UpdateDateTime = DateTime.UtcNow;
                        exchangerecord.ContactName = vm.ContactName;
                        exchangerecord.ContactPhone = vm.ContactPhone;
                        exchangerecord.PostalCode = vm.PostalCode;
                        exchangerecord.ContactAddress = vm.ContactAddress;
                        exchangeDataAccess.Update(exchangerecord);

                        AddContractAddress(vm);

                        var record = view_prizerecordDataAccess.QueryByCondition(x => x.GUID == exchangerecord.GUID).FirstOrDefault();
                        AwardDetailViewModel vms = GetRecordDetail(record);
                        return Optional<AwardDetailViewModel>.Ok(vms);
                    }
                    return Optional<AwardDetailViewModel>.Error("查無紀錄，請聯絡客服。");
                }
                else if (vm.IsVirtual == 1)
                {
                    var virtualrecord = virtualExchangeDataAccess.QueryByCondition(x => x.GUID == vm.RecordGuid).FirstOrDefault();
                    if (virtualrecord != null)
                    {
                        if (virtualrecord.VirtualExchangeRecordDetail != null)
                        {
                            if (virtualrecord.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Prepareing
                            && virtualrecord.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Cancel)
                                return Optional<AwardDetailViewModel>.Error("無法修改資料，需修改資料請聯絡客服。");
                        }

                        if (virtualrecord.VirtualExchangeRecordDetail == null)
                        {
                            virtualrecord.VirtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                            {
                                Id = virtualrecord.Id,
                                Status = (int)ExchangeStatusTypeCode.Prepareing
                            };
                        }

                        //virtualrecord.Status = (int)VirtualExchangeStatusTypeCode.UnUsed;
                        virtualrecord.VirtualExchangeRecordDetail.Type = (int)ExchangeTypeName.Delivery;
                        virtualrecord.UpdateDateTime = DateTime.UtcNow;
                        virtualrecord.VirtualExchangeRecordDetail.ContactName = vm.ContactName;
                        virtualrecord.VirtualExchangeRecordDetail.ContactPhone = vm.ContactPhone;
                        virtualrecord.VirtualExchangeRecordDetail.PostalCode = vm.PostalCode;
                        virtualrecord.VirtualExchangeRecordDetail.ContactAddress = vm.ContactAddress;

                        virtualExchangeDataAccess.Update(virtualrecord);

                        AddContractAddress(vm);

                        var record = view_prizerecordDataAccess.QueryByCondition(x => x.GUID == virtualrecord.GUID).FirstOrDefault();

                        AwardDetailViewModel vms = GetRecordDetail(record);

                        return Optional<AwardDetailViewModel>.Ok(vms);
                    }
                    return Optional<AwardDetailViewModel>.Error("查無紀錄，請聯絡客服。");
                }
                else
                {
                    return Optional<AwardDetailViewModel>.Error("錯誤紀錄，請聯絡客服。");
                }
            });
        }

        public Optional<List<RecycleBackListRespondViewModel>> RecycleBackList()
        {
            return logger.Transaction(() =>
            {
                var vm = recycleRecordLogDataAccess.QueryByCondition(x => true)
                .Join(memberDataAccess.QueryByCondition(x => true), l => l.Account, m => m.Account, (l, m) => new { log = l, member = m })
                .Join(view_prizerecordDataAccess.QueryByCondition(x => true), l => l.log.Guid, v => v.GUID, (l, v) => new { log = l.log, member = l.member, record = v })
                .Select(x => new RecycleBackListRespondViewModel
                {
                    Account = x.log.Account,
                    Name = x.member.Name,
                    PrizeName = x.record.Name,
                    PrizeTitle = x.record.Title,
                    RecycleDeposit = (int)x.log.RecycleDeposit,
                    RecycleCoin = (int)x.log.RecycleCoin,
                    RecycleStatus = (int)x.log.RecycleStatus,
                    CreateDateTime = (DateTime)x.log.CreateDateTime
                }).ToList();
                foreach(var item in vm)
                {
                    item.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.CreateDateTime, "Taipei");
                }

                return Optional<List<RecycleBackListRespondViewModel>>.Ok(vm);
            });
        }

        public Optional<AwardDetailViewModel> RecycleBackMoney(RecycleBackMoneyRequestViewModel vm, string account)
        {
            return logger.Transaction(() =>
            {
                var vms = new AwardDetailViewModel();
                if (vm.IsVirtual == 0)
                {
                    var record = exchangeDataAccess.QueryByCondition(r => r.GUID == vm.RecordGuid).FirstOrDefault();
                    if (record == null)
                    {
                        return Optional<AwardDetailViewModel>.Error("查無此資料");
                    }
                    else
                    {
                        if (record.IsRecycle == false)
                        {
                            if (record.ReservationId == null)
                            {
                                if (record.Status != (int)ExchangeStatusTypeCode.Arrival
                            && record.Status != (int)ExchangeStatusTypeCode.Reject
                            && record.Status != (int)ExchangeStatusTypeCode.Overtime
                            && record.Status != (int)ExchangeStatusTypeCode.ApprovedCancel
                            && record.Status != (int)ExchangeStatusTypeCode.Shippping
                            || (record.Type == (int)ExchangeTypeName.PickUpYouself
                            && record.DueDateTime >= DateTime.UtcNow
                            && (record.Status == (int)ExchangeStatusTypeCode.PickUpYouself
                            || record.Status == (int)ExchangeStatusTypeCode.Prepareing)))
                                {
                                    record.IsRecycle = true;
                                    if (record.Prize.RecycleStatus == (int)RecycleCurrencyStatusEnum.Deposit)
                                    {
                                        var pocket = memberPocketDataAccess.QueryByCondition(p => p.Member.Account == account && p.CurrencyId == (int)CurrencyType.PurchasePoint).FirstOrDefault();
                                        ReturnBackMoneyToPocket(pocket, (int)CurrencyType.PurchasePoint, record.Prize.RecycleDeposit == null ? 0 : (int)record.Prize.RecycleDeposit);
                                    }
                                    else if (record.Prize.RecycleStatus == (int)RecycleCurrencyStatusEnum.Coin)
                                    {
                                        var pocket = memberPocketDataAccess.QueryByCondition(p => p.Member.Account == account && p.CurrencyId == (int)CurrencyType.CoinPoint).FirstOrDefault();
                                        ReturnBackMoneyToPocket(pocket, (int)CurrencyType.CoinPoint, record.Prize.RecycleCoin == null ? 0 : (int)record.Prize.RecycleCoin);
                                    }
                                    else if (record.Prize.RecycleStatus == (int)RecycleCurrencyStatusEnum.Both)
                                    {
                                        var depositpocket = memberPocketDataAccess.QueryByCondition(p => p.Member.Account == account && p.CurrencyId == (int)CurrencyType.PurchasePoint).FirstOrDefault();
                                        var coinpocket = memberPocketDataAccess.QueryByCondition(p => p.Member.Account == account && p.CurrencyId == (int)CurrencyType.CoinPoint).FirstOrDefault();
                                        ReturnBackMoneyToPocket(depositpocket, (int)CurrencyType.PurchasePoint, record.Prize.RecycleDeposit == null ? 0 : (int)record.Prize.RecycleDeposit);
                                        ReturnBackMoneyToPocket(coinpocket, (int)CurrencyType.CoinPoint, record.Prize.RecycleCoin == null ? 0 : (int)record.Prize.RecycleCoin);
                                    }
                                    else
                                    {
                                        return Optional<AwardDetailViewModel>.Error("此禮物無法換回貨幣!!");
                                    }
                                    recycleRecordLogDataAccess.Add(new RecycleRecordLog
                                    {
                                        Guid = record.GUID,
                                        Account = account,
                                        RecycleCoin = record.Prize.RecycleCoin,
                                        RecycleDeposit = record.Prize.RecycleDeposit,
                                        RecycleStatus = record.Prize.RecycleStatus,
                                        CreateDateTime = DateTime.UtcNow
                                    });
                                    memberMessageDataAccess.Add(new MemberMessage
                                    {
                                        GUID = Guid.NewGuid(),
                                        Account = account,
                                        Title = "系統購回",
                                        Content = String.Format("您的禮物「{0}」已販售予系統換得晶幣{1}枚、次數{2}次，詳情可至禮物袋查詢，謝謝", record.PrizeName, record.Prize.RecycleCoin, record.Prize.RecycleDeposit),
                                        Creator = "系統產生",
                                        ActivityPrizeGUID = Guid.Empty,
                                        IsHidden = false,
                                        IsRead = false,
                                        CreateDateTime = DateTime.UtcNow,
                                        Single = false,
                                    });
                                }
                                else
                                {
                                    return Optional<AwardDetailViewModel>.Error("此禮物已經寄出或取消等等無法換回貨幣!!");
                                }
                            }
                            else
                            {
                                return Optional<AwardDetailViewModel>.Error("此禮物已經預約無法換回貨幣!!");
                            }

                        }
                        else
                        {
                            return Optional<AwardDetailViewModel>.Error("已經換過了!!");
                        }

                    }
                }
                else if (vm.IsVirtual == 1)
                {
                    var record = virtualExchangeDataAccess.QueryByCondition(r => r.GUID == vm.RecordGuid).FirstOrDefault();
                    if (record == null)
                    {
                        return Optional<AwardDetailViewModel>.Error("查無此資料");
                    }
                    else
                    {
                        if (record.VirtualExchangeRecordDetail == null)
                        {
                            return Optional<AwardDetailViewModel>.Error("此為特殊禮物無法換回 !!");
                        }

                        if (record.VirtualExchangeRecordDetail.IsRecycle == true)
                        {
                            return Optional<AwardDetailViewModel>.Error("已經換過了!!");
                        }
                        else
                        {
                            if (record.VirtualExchangeRecordDetail.ReservationId == null)
                            {
                                if (record.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Arrival
                                && record.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Reject
                                && record.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Overtime
                                && record.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.ApprovedCancel
                                && record.VirtualExchangeRecordDetail.Status != (int)ExchangeStatusTypeCode.Shippping
                                || (record.VirtualExchangeRecordDetail.Type == (int)ExchangeTypeName.PickUpYouself
                                && record.DueDateTime >= DateTime.UtcNow
                                && (record.VirtualExchangeRecordDetail.Status == (int)ExchangeStatusTypeCode.Prepareing
                                || record.VirtualExchangeRecordDetail.Status == (int)ExchangeStatusTypeCode.PickUpYouself)))
                                {

                                    record.VirtualExchangeRecordDetail.IsRecycle = true;
                                    if (record.VirtualPrize.RecycleStatus == (int)RecycleCurrencyStatusEnum.Deposit)
                                    {
                                        var pocket = memberPocketDataAccess.QueryByCondition(p => p.Member.Account == account && p.CurrencyId == (int)CurrencyType.PurchasePoint).FirstOrDefault();
                                        ReturnBackMoneyToPocket(pocket, (int)CurrencyType.PurchasePoint, record.VirtualPrize.RecycleDeposit == null ? 0 : (int)record.VirtualPrize.RecycleDeposit);
                                    }
                                    else if (record.VirtualPrize.RecycleStatus == (int)RecycleCurrencyStatusEnum.Coin)
                                    {
                                        var pocket = memberPocketDataAccess.QueryByCondition(p => p.Member.Account == account && p.CurrencyId == (int)CurrencyType.CoinPoint).FirstOrDefault();
                                        ReturnBackMoneyToPocket(pocket, (int)CurrencyType.CoinPoint, record.VirtualPrize.RecycleCoin == null ? 0 : (int)record.VirtualPrize.RecycleCoin);
                                    }
                                    else if (record.VirtualPrize.RecycleStatus == (int)RecycleCurrencyStatusEnum.Both)
                                    {
                                        var depositpocket = memberPocketDataAccess.QueryByCondition(p => p.Member.Account == account && p.CurrencyId == (int)CurrencyType.PurchasePoint).FirstOrDefault();
                                        var coinpocket = memberPocketDataAccess.QueryByCondition(p => p.Member.Account == account && p.CurrencyId == (int)CurrencyType.CoinPoint).FirstOrDefault();
                                        ReturnBackMoneyToPocket(depositpocket, (int)CurrencyType.PurchasePoint, record.VirtualPrize.RecycleDeposit == null ? 0 : (int)record.VirtualPrize.RecycleDeposit);
                                        ReturnBackMoneyToPocket(coinpocket, (int)CurrencyType.CoinPoint, record.VirtualPrize.RecycleCoin == null ? 0 : (int)record.VirtualPrize.RecycleCoin);
                                    }
                                    else
                                    {
                                        return Optional<AwardDetailViewModel>.Error("此禮物無法換回貨幣!!");
                                    }
                                    recycleRecordLogDataAccess.Add(new RecycleRecordLog
                                    {
                                        Guid = record.GUID,
                                        Account = account,
                                        RecycleDeposit = record.VirtualPrize.RecycleDeposit,
                                        RecycleCoin = record.VirtualPrize.RecycleCoin,
                                        RecycleStatus = record.VirtualPrize.RecycleStatus,
                                        CreateDateTime = DateTime.UtcNow
                                    });
                                    memberMessageDataAccess.Add(new MemberMessage
                                    {
                                        GUID = Guid.NewGuid(),
                                        Account = account,
                                        Title = "系統購回",
                                        Content = String.Format("您的禮物「{0}」已販售予系統換得晶幣{1}枚、次數{2}次，詳情可至禮物袋查詢，謝謝", record.VirtualPrize.Name, record.VirtualPrize.RecycleCoin, record.VirtualPrize.RecycleDeposit),
                                        Creator = "系統產生",
                                        ActivityPrizeGUID = Guid.Empty,
                                        IsHidden = false,
                                        IsRead = false,
                                        CreateDateTime = DateTime.UtcNow,
                                        Single = false,
                                    });
                                }
                                else
                                {
                                    return Optional<AwardDetailViewModel>.Error("此禮物已經寄出或取消等等無法換回貨幣!!");
                                }
                            }
                            else
                            {
                                return Optional<AwardDetailViewModel>.Error("此禮物已經預約無法換回貨幣!!");
                            }
                        }
                    }
                }
                else
                {
                    return Optional<AwardDetailViewModel>.Error("Error Parameter !");
                }
                var result = view_prizerecordDataAccess.QueryByCondition(v => v.GUID == vm.RecordGuid).FirstOrDefault();
                vms = GetRecordDetail(result);
                return Optional<AwardDetailViewModel>.Ok(vms);
            });
        }

        private void ReturnBackMoneyToPocket(MemberPocket pocket, int CurrencyId, int CurrencyAmount)
        {
            int transactiontype;
            if (CurrencyId == (int)CurrencyType.SystemPoint)
                transactiontype = (int)TransactionType.RecycleSystem;

            else if (CurrencyId == (int)CurrencyType.PurchasePoint)
                transactiontype = (int)TransactionType.RecyclePurchase;

            else if (CurrencyId == (int)CurrencyType.CoinPoint)
                transactiontype = (int)TransactionType.RecycleCoin;

            else
                transactiontype = (int)TransactionType.RecycleStorePoint;

            if (transactiontype != (int)TransactionType.RecycleCoin)
            {
                pocket.Member.MemberMarkDetail.DepositRecordRemind = true;
                pocket.Member.MemberMarkDetail.PrizeBagRemind = true;
            }
                

            pocket.Amount += CurrencyAmount;
            memberPocketLogDataAccess.Add(new MemberPocketLog
            {
                PocketId = pocket.PocketId,
                MemberId = pocket.MemberId,
                IncreaseAmount = CurrencyAmount,
                TransactionId = transactiontype,
                Memo = "返回次數",
                CreateDateTime = DateTime.UtcNow
            });
            memberPocketDataAccess.Update(pocket);
        }

        public Optional<AwardDetailViewModel> GetAwardDetail(RecordDetailApiViewModel vm)
        {

            var record = view_prizerecordDataAccess.QueryByCondition(x => x.GUID == vm.RecordGuid).FirstOrDefault();

            if (record != null)
            {
                AwardDetailViewModel vms = new AwardDetailViewModel();
                vms = GetRecordDetail(record);
                return Optional<AwardDetailViewModel>.Ok(vms);
            }
            return Optional<AwardDetailViewModel>.Error("查無此紀錄");

        }

        public AwardDetailViewModel GetRecordDetail(View_PrizeRecord record)
        {
            //var shipping = shippingDataAccess.QueryByCondition(x => x.Id == record.ShippingId).FirstOrDefault();
            var client = clientDataAccess.QueryByCondition(x => x.ClientGUID == record.ClientGUID).FirstOrDefault();
            var cocomenclient = clientDataAccess.QueryByCondition(x => x.ClientId == 1).FirstOrDefault();
            AwardDetailViewModel vms = new AwardDetailViewModel
            {
                Guid = record.GUID,
                Name = record.Name,
                Title = record.Title,
                Descripiton = record.Description,
                IsVirtual = record.IsVirtual.Value ? 1 : 0,
                CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(record.CreateDateTime, "Taipei").Regular(),
                DueDateTime = TimeZoneFactory.GetTimeByZoneInfo(record.DueDateTime, "Taipei").Regular(),
                Expired = record.DueDateTime < DateTime.UtcNow,
                PrizeRuleTypeName = record.PrizeRuleTypeName,
                Type = (int)record.Type,
                TypeName = record.ExchangeTypeName,
                Status = (int)record.Status,
                StatusName = record.StatusName,
                ContactName = record.ContactName,
                ContactPhone = record.ContactPhone,
                ContactAddress = record.ContactAddress,
                PostalCode = record.PostalCode,
                IsRecycle = record.IsRecycle == null ? true : (bool)record.IsRecycle,
                NeedManager = client == null ? false : client.ManagerSeparated
            };

            if (client != null)
            {
                vms.Client = AutoMapperInstance.ConvertModel<Client, ClientDetailViewModel>(client);
            }
            else
            {
                vms.Client = AutoMapperInstance.ConvertModel<Client, ClientDetailViewModel>(cocomenclient);
            }

            if (record.ReservationId != null && record.Type == (int)ExchangeTypeName.PickUpYouself)
            {
                var reservationtime = reservationSettingDateTimeDataAccess.QueryByCondition(x => x.Id == record.ReservationId).FirstOrDefault();
                if (reservationtime != null)
                {
                    vms.IsReservation = (int)ReservedStatusCode.Reserved;
                    vms.ReservationDetail = new ReservationDetail
                    {
                        StoreName = reservationtime.ReservationPlace.Name,
                        Address = reservationtime.ReservationPlace.Address,
                        Latitude = reservationtime.ReservationPlace.Latitude,
                        Longitude = reservationtime.ReservationPlace.Longitude,
                        ReservationTime = (DateTime)reservationtime.ReservatitionTime
                    };
                }
            }


            if (record.IsVirtual == false)
            {
                var exchangerecord = exchangeDataAccess.QueryByCondition(x => x.GUID == record.GUID).FirstOrDefault();
                //var mascotGiftPrize = memberContext.MascotGiftPrize.FirstOrDefault(g => g.PrizeGuid == exchangerecord.Prize.GUID);
                var mascotGiftPrize = mascotGiftPrizeDataAccess.QueryByCondition(g => g.PrizeGuid == exchangerecord.Prize.GUID).FirstOrDefault();
                if (mascotGiftPrize != null)
                {
                    vms.ThumbUrl = $"http://{picPath}/upload/{mascotGiftPrize.MascotPhoto.ControllerName}/{mascotGiftPrize.PhotoId}{mascotGiftPrize.MascotPhoto.ExtensionName}";
                }
                else if (exchangerecord.Prize.Picture.FirstOrDefault() != null)
                {
                    vms.ThumbUrl = path + exchangerecord.Prize.Picture.FirstOrDefault().FileName;
                }
                vms.RecycleDeposit = exchangerecord.Prize.RecycleDeposit == null ? 0 : (int)exchangerecord.Prize.RecycleDeposit;
                vms.RecycleCoin = exchangerecord.Prize.RecycleCoin == null ? 0 : (int)exchangerecord.Prize.RecycleCoin;
                vms.RecycleStatus = exchangerecord.Prize.RecycleStatus;
                if (exchangerecord.Prize.RecycleStatus == (int)RecycleCurrencyStatusEnum.None)
                    vms.CanRecycle = false;

                if (record.ReservationId == null)
                    if (reservationPrizeSettingDataAccess.QueryByCondition(x => x.PrizeGuid == exchangerecord.Prize.GUID && x.IsPulish).Any()
                        && record.Type == (int)ExchangeTypeName.PickUpYouself)
                        vms.IsReservation = (int)ReservedStatusCode.None;

            }
            else
            {
                var virtualrecord = virtualExchangeDataAccess.QueryByCondition(x => x.GUID == record.GUID).FirstOrDefault();
                //var mascotGiftPrize = memberContext.MascotGiftPrize.FirstOrDefault(g => g.PrizeGuid == virtualrecord.VirtualPrize.GUID);
                var mascotGiftPrize = mascotGiftPrizeDataAccess.QueryByCondition(g => g.PrizeGuid == virtualrecord.VirtualPrize.GUID).FirstOrDefault();
                if (mascotGiftPrize != null)
                {
                    vms.ThumbUrl =
                     $"http://{picPath}/upload/{mascotGiftPrize.MascotPhoto.ControllerName}/{mascotGiftPrize.PhotoId}{mascotGiftPrize.MascotPhoto.ExtensionName}";
                }
                else
                {
                    vms.ThumbUrl = path + virtualrecord.VirtualPrize.Picture.FirstOrDefault().FileName;
                }
                vms.RecycleDeposit = virtualrecord.VirtualPrize.RecycleDeposit == null ? 0 : (int)virtualrecord.VirtualPrize.RecycleDeposit;
                vms.RecycleCoin = virtualrecord.VirtualPrize.RecycleCoin == null ? 0 : (int)virtualrecord.VirtualPrize.RecycleCoin;
                vms.RecycleStatus = virtualrecord.VirtualPrize.RecycleStatus;
                vms.ExURL = virtualrecord.VirtualPrize.ExURL;
                if (virtualrecord.VirtualPrize.RecycleStatus == (int)RecycleCurrencyStatusEnum.None)
                    vms.CanRecycle = false;

                if (record.ReservationId == null)
                    if (reservationPrizeSettingDataAccess.QueryByCondition(x => x.PrizeGuid == virtualrecord.VirtualPrize.GUID && x.IsPulish).Any()
                        && record.Type == (int)ExchangeTypeName.PickUpYouself)
                        vms.IsReservation = (int)ReservedStatusCode.None;

            }

            vms.Used = TicketUsed(vms.Status);

            vms.Expired = record.DueDateTime < DateTime.UtcNow && record.Type == (int)ExchangeTypeName.PickUpYouself ? true : false;

            if (record.Status != (int)ExchangeStatusTypeCode.Arrival
                && record.Status != (int)ExchangeStatusTypeCode.Reject
                && record.Status != (int)ExchangeStatusTypeCode.Overtime
                && record.Status != (int)ExchangeStatusTypeCode.ApprovedCancel
                && record.Status != (int)ExchangeStatusTypeCode.Shippping
                ||
                (
                  record.Type == (int)ExchangeTypeName.PickUpYouself
                  && record.DueDateTime >= DateTime.UtcNow
                  && (
                       record.Status == (int)ExchangeStatusTypeCode.PickUpYouself
                       || record.Status == (int)ExchangeStatusTypeCode.Prepareing)
                  )
               )
                if (record.ReservationId == null)
                    vms.CanRecycle = true;

            return vms;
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
        /// 取得兌獎記錄列表(For Web)
        /// </summary>
        /// <returns></returns>
        public Optional<List<ExchangeIndexViewModel>> Index(bool hasExchange)
        {
            return logger.TryCatch(() =>
            {
                List<ExchangeIndexViewModel> vm = new List<ExchangeIndexViewModel>();

                //剔除GM
                var GManager = memberPocketDataAccess.QueryByCondition(x => x.CurrencyId == 2 && x.Amount >= 5000)
                .Join(memberDataAccess.QueryByCondition(x => true), p => p.MemberId, m => m.MemberId,
                (p, m) => new { pocket = p, member = m }).Select(x => x.member.Account);

                vm = exchangeDataAccess.QueryByCondition(GetQueryCondition(hasExchange))
                .Join(memberDataAccess.QueryByCondition(x => true), e => e.Account, m => m.Account,
                (e, m) => new { exchange = e, member = m })
                .Where(x => !GManager.Contains(x.exchange.Account))
                .Select(x => new ExchangeIndexViewModel
                {
                    Id = x.exchange.Id,
                    MemberId = x.member.MemberId,
                    MemberGuid = x.member.MemberGuid,
                    GUID = x.exchange.GUID,
                    Account = x.exchange.Account,
                    ContactName = x.exchange.ContactName,
                    ContactPhone = x.exchange.ContactPhone,
                    PostalCode = x.exchange.PostalCode,
                    ContactAddress = x.exchange.ContactAddress,
                    PrizeTitle = x.exchange.Prize.Title,
                    PrizeName = x.exchange.PrizeName,
                    PrizeType = x.exchange.Prize.PrizeRule.PrizeRuleType.TypeName,
                    Status = x.exchange.Status,
                    StatusName = x.exchange.IsRecycle ? "已回購" : x.exchange.ExchangeStatus.StatusName,
                    CreateDateTime = x.exchange.CreateDateTime,
                    UpdateDateTime = x.exchange.UpdateDateTime,
                    MemberCumNum = x.member.CumNum,
                    Type = x.exchange.ExchangeType.TypeName,
                    MarkStatus = x.member.MemberMarkDetail != null ? x.member.MemberMarkDetail.Status : 0,
                    MarkStatusName = x.member.MemberMarkDetail != null ? x.member.MemberMarkDetail.MemberMarkStatus.StatusName : null,
                    MarkMemo = x.member.MemberMarkDetail != null ? x.member.MemberMarkDetail.Memo : null
                }).OrderByDescending(x => x.Id).ToList();

                foreach (var item in vm)
                {
                    item.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.CreateDateTime, "Taipei");
                    item.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(item.UpdateDateTime, "Taipei");
                }
                return Optional<List<ExchangeIndexViewModel>>.Ok(vm);
            });
        }

        public Optional<String> UpdateStatus(FormCollection collection)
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

                //取出需要被變換的紀錄
                var query = exchangeDataAccess.QueryByCondition(x => list.Contains(x.GUID.ToString()));
                if (query != null)
                {
                    //從FormCollection取出要轉換的Status
                    var status = Int32.Parse(collection.GetValue("Status").AttemptedValue);

                    //更新紀錄裡的Status
                    foreach (var item in query)
                    {
                        item.Status = status;
                        exchangeDataAccess.Update(item);
                    }

                    return Optional<String>.Ok("Success");
                }
                return Optional<String>.Error("fail!");
            });

        }
        /// <summary>
        /// 取得列表條件 
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        private System.Linq.Expressions.Expression<Func<ExchangeRecord, bool>> GetQueryCondition(bool hasExchange)
        {
            var time = DateTime.Now.AddYears(-1);
            if (hasExchange == true)
                return x => (x.Status == (int)ExchangeStatusTypeCode.Arrival
                || x.Status == (int)ExchangeStatusTypeCode.Overtime
                || x.Status == (int)ExchangeStatusTypeCode.ApprovedCancel)
                && x.Type != (int)ExchangeTypeName.PickUpYouself
                && x.Type != (int)ExchangeTypeName.SerialNumber
                && x.CreateDateTime > time
                && x.Prize.AttributeId == 0; // 已經出貨與逾時未領與核定取消

            return x => x.Type != (int)ExchangeTypeName.PickUpYouself
            && x.Type != (int)ExchangeTypeName.SerialNumber
            && x.Status != (int)ExchangeStatusTypeCode.Arrival
            && x.Status != (int)ExchangeStatusTypeCode.Overtime
            && x.Status != (int)ExchangeStatusTypeCode.ApprovedCancel
            && x.IsRecycle == false
            && x.Prize.AttributeId == 0;  //排除已經出貨與逾時未領與核定取消
        }

        /// <summary>
        /// 檢核是否為次數異常的內部人員
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        private bool InnerValidate(string account)
        {
            var memberId = GetMemberId(account);
            var query = memberPocketDataAccess.QueryByCondition(x => x.MemberId == memberId).Where(x => x.CurrencyId == 2 & x.Amount > 5000).FirstOrDefault();

            if (query != null)
                return false;

            return true;
        }

        private long GetMemberId(string account)
        {
            var memberId = memberDataAccess.QueryByCondition(x => x.Account == account).Select(x => x.MemberId).Single();
            return memberId;
        }

        private int GetMemberCumNum(string account)
        {
            var memberCumNum = memberDataAccess.QueryByCondition(x => x.Account == account).Select(x => x.CumNum).Single();
            return memberCumNum;
        }

        public Optional<List<ReservatedListViewModel>> ReservatedList()
        {
            return logger.Transaction(() =>
            {

                var vm = exchangeDataAccess.QueryByCondition(x => x.ReservationId != null)
                .Join(reservationSettingDateTimeDataAccess.QueryByCondition(x => true), x => x.ReservationId, y => y.Id,
                (x, y) => new { exchange = x, reservation = y })
                .Join(memberDataAccess.QueryByCondition(x => true), x => x.exchange.Account, y => y.Account,
                (x, y) => new { x.exchange, x.reservation, member = y }).Select(x => new ReservatedListViewModel
                {
                    Id = x.exchange.Id,
                    Account = x.exchange.Account,
                    Name = x.member.Name,
                    Guid = x.exchange.GUID,
                    PrizeTitle = x.exchange.Prize.Title,
                    PrizeName = x.exchange.PrizeName,
                    PrizeRule = x.exchange.Prize.PrizeRule.PrizeRuleType.TypeName,
                    CreateDateTime = x.exchange.CreateDateTime,
                    UpdateDateTime = x.exchange.UpdateDateTime,
                    DueDAteTime = x.exchange.DueDateTime,
                    ReservationTime = x.reservation.ReservatitionTime
                }).ToList();

                if (vm == null)
                    vm = new List<ReservatedListViewModel>();

                return Optional<List<ReservatedListViewModel>>.Ok(vm);

            });
        }

        /// <summary>
        /// 取得兌獎記錄列表(For Web)
        /// </summary>
        /// <returns></returns>
        public Optional<ExchangeDetailViewModel> Detail(Guid guid)
        {
            return logger.TryCatch(() =>
            {
                ExchangeRecord query = exchangeDataAccess.QueryByCondition(x => x.GUID == guid).SingleOrDefault();
                ExchangeDetailViewModel vm = new ExchangeDetailViewModel();
                vm.Guid = guid;
                vm.Account = query.Account;
                vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(query.CreateDateTime, timeZone);
                if (query.UpdateDateTime != null)
                {
                    vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(query.UpdateDateTime.Value, timeZone);
                }
                vm.PrizeName = ParseString(query.Prize.Name);
                vm.PrizeTitle = ParseString(query.Prize.Title);
                vm.PrizeRuleType = ParseString(query.Prize.PrizeRule.PrizeRuleType.TypeName);
                vm.ContactName = ParseString(query.ContactName);
                vm.ContactPhone = ParseString(query.ContactPhone);
                vm.ContactAddress = ParseString(query.ContactAddress);
                vm.PostalCode = ParseString(query.PostalCode);
                vm.ShippingNo = ParseString(query.ShippingNo);
                vm.Status = query.ExchangeStatus.StatusName;
                vm.ShippingTime = query.ShippingTime;

                if (query.Shipping != null)
                {
                    vm.ShippingName = query.Shipping.ShippingName;
                    vm.ShippingContactPhone = query.Shipping.ShippingContactPhone;
                    vm.ShippingWebSite = query.Shipping.ShippingWebSite;
                }

                vm.Photos = query.Prize.Picture.Select(m => new Photo { Id = m.Id, FileName = m.FileName, Src = "http://" + picPath + "/upload/Prize/" + m.FileName }).ToList();


                return Optional<ExchangeDetailViewModel>.Ok(vm);
            });
        }

        /// <summary>
        /// 新增兌獎記錄列表
        /// </summary>
        /// <returns></returns>
        public Optional<ExchangeRecordBasicViewModel> Create(ExchangeStartViewModel vm)
        {
            return logger.Transaction(() =>
            {
                if (vm.Ball != null && vm.Ball.Length != 0)
                {
                    var isVirtual = GetIsVirtual(vm.PrizeId); //判斷是否為虛擬兌換券
                    Optional<ExchangeRecordBasicViewModel> result = new Optional<ExchangeRecordBasicViewModel>();

                    if (isVirtual)
                    {
                        result = GetVirtualPrizeResult(vm);
                        return result;
                    }

                    result = GetPrizeResult(vm);
                    return result;
                }
                return Optional<ExchangeRecordBasicViewModel>.Error("請檢查背包是否有可兌換的球號");
            });
        }

        private Optional<ExchangeRecordBasicViewModel> GetPrizeResult(ExchangeStartViewModel vm)
        {
            var prize = prizeDataAccess.QueryByCondition(x => x.GUID == vm.PrizeId && x.Inventory > 0).FirstOrDefault();
            var member = memberDataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault();
            if (prize == null)
                return Optional<ExchangeRecordBasicViewModel>.Error("本期數量已兌換完畢");

            Optional<string> PrizeCheckResult = new Optional<string>();

            if (prize.PrizeRule.RuleTypeId == (int)PrizeRuleTypeCode.Bingo)
            {
                PrizeBingoServant servant = new PrizeBingoServant(account);

                PrizeCheckResult = servant.ExchangePrize(vm);
            }
            else if (prize.PrizeRule.RuleTypeId == (int)PrizeRuleTypeCode.SingleBall)
            {
                PrizeSingleBallServant servant = new PrizeSingleBallServant(account);

                PrizeCheckResult = servant.ExchangePrize(vm);
            }

            if (PrizeCheckResult.ErrorCode != 0)
            {
                return Optional<ExchangeRecordBasicViewModel>.Error("Can't Exchange.");
            }


            if (vm.ShippingType == (int)ExchangeTypeName.Delivery)
            {
                int membercoin = member.MemberPocket.Where(x => x.CurrencyId == (int)CurrencyType.CoinPoint).FirstOrDefault().Amount;
                int prizecoin = prize.ExtraCoinCost == null || prize.ExtraCoinCost < 0 ? 0 : (int)prize.ExtraCoinCost;

                if (membercoin < prizecoin)
                {
                    return Optional<ExchangeRecordBasicViewModel>.Error("晶幣數量不夠 !");
                }
                else
                {
                    membercoin -= prizecoin;
                    member.MemberPocket.Where(x => x.CurrencyId == (int)CurrencyType.CoinPoint).FirstOrDefault().Amount = membercoin;
                    if (prizecoin > 0)
                    {
                        memberPocketLogDataAccess.Add(new MemberPocketLog
                        {
                            PocketId = member.MemberPocket.Where(x => x.CurrencyId == (int)CurrencyType.CoinPoint).FirstOrDefault().PocketId,
                            MemberId = member.MemberId,
                            DecreaseAmount = prizecoin,
                            Memo = "獲得" + prize.Name + "(消耗晶幣)",
                            TransactionId = (int)TransactionType.GamePurchase,
                            CreateDateTime = DateTime.UtcNow
                        });
                    }
                    memberDataAccess.Update(member);
                }

            }
            else if (vm.ShippingType == (int)ExchangeTypeName.PickUpYouself)
            {

            }
            else if (vm.ShippingType == (int)ExchangeTypeName.SerialNumber)
            {

            }
            else
            {
                return Optional<ExchangeRecordBasicViewModel>.Error("Error ShippingType !!!");
            }

            string memo = string.Format("BallNumber:{0}", string.Join(",", vm.Ball));

            ExchangeRecord data = new ExchangeRecord
            {
                GUID = Guid.NewGuid(),
                Account = account,
                PrizeId = prize.Id,
                PrizeName = prize.Name,
                Memo = memo,
                Type = vm.ShippingType,
                CreateDateTime = DateTime.UtcNow,
                UpdateDateTime = DateTime.UtcNow,
                DueDateTime = DateTime.UtcNow.AddDays(prize.KeepDays)
            };

            ExchangeRecordBasicViewModel result = new ExchangeRecordBasicViewModel();
            result.AwardRecordGuid = ExchangeAccessRecord.Create(data).GUID;
            result.IsVirtual = 0;

            prize.Inventory -= 1;
            member.MemberMarkDetail.PrizeBagRemind = true;

            prizeDataAccess.Update(prize);

            AddNewsTicker(prize, account);

            var BallList = vm.Ball;

            foreach (var item in BallList)
            {
                var ball = ballDataAccess.QueryByCondition(x => x.BallNumber == item).Single();
                MemberBallPocketServant ballservant = new MemberBallPocketServant(account);
                ballservant.DecreaseBall(ball.Id);
            }

            return Optional<ExchangeRecordBasicViewModel>.Ok(result);
        }

        private void AddNewsTicker(Prize prize, string account)
        {
            if (prize.PrizeRule.RuleTypeId == (int)PrizeRuleTypeCode.SingleBall)
            {
                var nickName = memberDataAccess.QueryByCondition(x => x.Account == account).Single().NickName;
                NewsTicker ticker = new NewsTicker();
                ticker.Title = "大獎公告";
                ticker.Content = "人品爆發！恭喜" + nickName + "獲得" + prize.Name;
                ticker.CreateDateTime = DateTime.UtcNow;
                ticker.DueDateTime = DateTime.UtcNow.AddDays(1);
                ticker.Type = 0; //大獎推播
                newsTickerDataAccess.Add(ticker);
            }
        }

        private Optional<ExchangeRecordBasicViewModel> GetVirtualPrizeResult(ExchangeStartViewModel vm)
        {
            var prize = virtualPrizeDataAccess.QueryByCondition(x => x.GUID == vm.PrizeId && x.Inventory > 0).FirstOrDefault();

            if (prize == null)
                return Optional<ExchangeRecordBasicViewModel>.Error("本期數量已兌換完畢");

            var PrizeCheckResult = GetPrizeCheckResult(prize, vm);

            if (PrizeCheckResult.ErrorCode != 0)
                return Optional<ExchangeRecordBasicViewModel>.Error("Can't Exchange.");

            ExchangeRecordBasicViewModel result = new ExchangeRecordBasicViewModel();
            result.AwardRecordGuid = CreateExchangeRecord(prize.Id, vm.Ball, vm.ShippingType);
            result.IsVirtual = 1;

            UpdateVirtualPrize(prize);
            DecreaseBall(vm.Ball);
            AddNewsTicker(prize, account);

            return Optional<ExchangeRecordBasicViewModel>.Ok(result);
        }


        private void AddNewsTicker(VirtualPrize prize, string account)
        {
            if (prize.PrizeRule.RuleTypeId == (int)PrizeRuleTypeCode.SingleBall)
            {
                var nickName = memberDataAccess.QueryByCondition(x => x.Account == account).Single().NickName;
                NewsTicker ticker = new NewsTicker();
                ticker.Title = "大獎公告";
                ticker.Content = "人品爆發！恭喜" + nickName + "獲得" + prize.Name;
                ticker.CreateDateTime = DateTime.UtcNow;
                ticker.DueDateTime = DateTime.UtcNow.AddDays(1);
                ticker.Type = 0; //大獎推播
                newsTickerDataAccess.Update(ticker);
            }
        }

        private Optional<string> GetPrizeCheckResult(VirtualPrize prize, ExchangeStartViewModel vm)
        {
            Optional<string> PrizeCheckResult = new Optional<string>();

            if (prize.PrizeRule.RuleTypeId == (int)PrizeRuleTypeCode.Bingo)
            {
                PrizeBingoServant servant = new PrizeBingoServant(account);

                PrizeCheckResult = servant.ExchangeVirtualPrize(vm);
            }
            else if (prize.PrizeRule.RuleTypeId == (int)PrizeRuleTypeCode.SingleBall)
            {
                PrizeSingleBallServant servant = new PrizeSingleBallServant(account);

                PrizeCheckResult = servant.ExchangeVirtualPrize(vm);
            }

            return PrizeCheckResult;
        }

        private void UpdateVirtualPrize(VirtualPrize prize)
        {
            prize.Inventory -= 1;
            virtualPrizeDataAccess.Update(prize);
        }

        private Guid CreateExchangeRecord(long prizeId, int[] ball, int shippingway)
        {
            string memo = string.Format("BallNumber:{0}", string.Join(",", ball));
            var virtualprize = virtualPrizeDataAccess.QueryByCondition(x => x.Id == prizeId).FirstOrDefault();
            var member = memberDataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault();
            member.MemberMarkDetail.PrizeBagRemind = true;

            VirtualExchangeRecord data = new VirtualExchangeRecord
            {
                GUID = Guid.NewGuid(),
                Account = account,
                PrizeId = prizeId,
                Memo = memo,
                CreateDateTime = DateTime.UtcNow,
                UpdateDateTime = DateTime.UtcNow,
                DueDateTime = DateTime.UtcNow.AddDays(virtualprize.KeepDays),
                Type = (int)VirtualExchangeRecordTypeCode.Game
            };

            var record = VirtualExchangeAccessRecord.Create(data);

            virtualExchangeRecordDetailDataAccess.Add(new VirtualExchangeRecordDetail
            {
                Id = record.Id,
                Type = shippingway,
                Status = (int)ExchangeStatusTypeCode.Prepareing
            });

            return data.GUID;
        }

        private void DecreaseBall(int[] ballList)
        {
            foreach (var item in ballList)
            {
                var ball = ballDataAccess.QueryByCondition(x => x.BallNumber == item).Single();
                MemberBallPocketServant ballservant = new MemberBallPocketServant(account);
                ballservant.DecreaseBall(ball.Id);
            }
        }

        private int GetRuleTypeId(Guid guid)
        {
            Prize prize = prizeDataAccess.QueryByCondition(x => x.GUID == guid).FirstOrDefault();
            int RuleTypeId;

            if (prize == null)
            {
                VirtualPrize virtualPrize = virtualPrizeDataAccess.QueryByCondition(x => x.GUID == guid).FirstOrDefault();
                RuleTypeId = virtualPrize.PrizeRule.RuleTypeId.Value;
                return RuleTypeId;
            }

            RuleTypeId = prize.PrizeRule.RuleTypeId.Value;
            return RuleTypeId;
        }

        private bool GetIsVirtual(Guid guid)
        {
            Prize prize = prizeDataAccess.QueryByCondition(x => x.GUID == guid).FirstOrDefault();
            if (prize == null)
                return true;
            return false;
        }

        /// <summary>
        /// 更新兌獎記錄列表(For API)
        /// </summary>
        /// <returns></returns>
        public Optional<string> Update(ExchangeApiUpdateViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                ExchangeRecord data = exchangeDataAccess.QueryByCondition(x => x.GUID == vm.AwardRecordGuid).FirstOrDefault();

                var arrival = (int)ExchangeStatusTypeCode.Arrival; //已經出貨
                var overtime = (int)ExchangeStatusTypeCode.Overtime; //逾時未領
                var approvedCancel = (int)ExchangeStatusTypeCode.ApprovedCancel; //核定取消

                if (vm != null && (data.Status != arrival && data.Status != overtime && data.Status != approvedCancel))
                {
                    data.ContactName = vm.ContactName;
                    data.ContactPhone = vm.ContactPhone;
                    data.ContactAddress = vm.ContactAddress;
                    data.PostalCode = vm.PostalCode;
                    data.UpdateDateTime = DateTime.UtcNow;
                    data.Type = vm.Type;
                    exchangeDataAccess.Update(data);

                    AddContractAddress(vm);
                }

                return Optional<string>.Ok("success");
            });
        }
        /// <summary>
        /// 新更新兌獎記錄列表(For API) 2019/04/12
        /// </summary>
        /// <returns></returns>
        public Optional<string> RecordUpdate(ExchangeApiUpdateViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                ExchangeRecord Edata = exchangeDataAccess.QueryByCondition(x => x.GUID == vm.AwardRecordGuid).FirstOrDefault();
                VirtualExchangeRecord Vdata = virtualExchangeDataAccess.QueryByCondition(x => x.GUID == vm.AwardRecordGuid).FirstOrDefault();

                var arrival = (int)ExchangeStatusTypeCode.Arrival; //已經出貨
                var overtime = (int)ExchangeStatusTypeCode.Overtime; //逾時未領
                var approvedCancel = (int)ExchangeStatusTypeCode.ApprovedCancel; //核定取消

                if (Edata != null)
                {
                    if (Edata.Status != arrival && Edata.Status != overtime && Edata.Status != approvedCancel)
                    {
                        Edata.ContactName = vm.ContactName;
                        Edata.ContactPhone = vm.ContactPhone;
                        Edata.ContactAddress = vm.ContactAddress;
                        Edata.PostalCode = vm.PostalCode;
                        Edata.UpdateDateTime = DateTime.UtcNow;
                        Edata.Type = vm.Type;
                        exchangeDataAccess.Update(Edata);

                        AddContractAddress(vm);
                    }
                    else
                    {
                        return Optional<String>.Error("已經核定取消、逾期或出貨!");
                    }
                }
                else if (Vdata != null)
                {
                    VirtualExchangeRecordDetail Ddata = Vdata.VirtualExchangeRecordDetail;
                    if (Ddata != null && (Ddata.Status != arrival && Ddata.Status != overtime && Ddata.Status != approvedCancel))
                    {
                        Ddata.ContactName = vm.ContactName;
                        Ddata.ContactPhone = vm.ContactPhone;
                        Ddata.ContactAddress = vm.ContactAddress;
                        Ddata.PostalCode = vm.PostalCode;
                        Ddata.Type = vm.Type;
                        virtualExchangeRecordDetailDataAccess.Update(Ddata);

                        Vdata.UpdateDateTime = DateTime.UtcNow;
                        virtualExchangeDataAccess.Update(Vdata);

                        AddContractAddress(vm);
                    }
                    else if (Ddata == null)
                    {
                        VirtualExchangeRecordDetail virtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                        {
                            Id = Vdata.Id,
                            ContactName = vm.ContactName,
                            ContactPhone = vm.ContactPhone,
                            ContactAddress = vm.ContactAddress,
                            PostalCode = vm.PostalCode,
                            Type = vm.Type,
                            Status = (int)ExchangeStatusTypeCode.Prepareing
                        };
                        virtualExchangeRecordDetailDataAccess.Add(virtualExchangeRecordDetail);
                    }
                    else
                    {
                        return Optional<String>.Error("已經核定取消、逾期或出貨!");
                    }

                }
                else
                {
                    return Optional<String>.Error("沒有此紀錄!");
                }

                return Optional<String>.Ok("寄送資料填寫完成!");
            });
        }

        /// <summary>
        /// 更新兌獎記錄列表(For Web)
        /// </summary>
        /// <returns></returns>
        public Optional<string> Update(ExchangeUpdateViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                if (vm != null)
                {
                    Shipping shippingData = ShippingRecord.Create(vm);

                    ExchangeRecord data = exchangeDataAccess.QueryByCondition(x => x.GUID == vm.Guid).FirstOrDefault();
                    data.ShippingId = shippingData.Id;
                    data.ShippingNo = vm.ShippingNo;
                    data.ShippingTime = vm.ShippingTime;
                    data.UpdateDateTime = DateTime.UtcNow;
                    exchangeDataAccess.Update(data);
                }

                return Optional<string>.Ok("");
            });
        }

        /// <summary>
        /// 變動兌獎記錄狀態
        /// </summary>
        /// <param name="GUID"></param>
        /// <param name="status">狀態代碼</param>
        public Optional<string> Cancel(ExchangeRecordBasicViewModel vm, int status)
        {
            return logger.TryCatch(() =>
            {
                TransactionScope trans = new TransactionScope();
                ExchangeRecord record = exchangeDataAccess.QueryByCondition(x => x.GUID == vm.AwardRecordGuid).SingleOrDefault();
                record.Status = status;
                record.UpdateDateTime = DateTime.UtcNow;
                exchangeDataAccess.Update(record);

                Prize prize = prizeDataAccess.QueryByCondition(x => x.Id == record.PrizeId).FirstOrDefault();
                prize.Inventory += 1;
                prize.UpdateDateTime = DateTime.UtcNow;
                prizeDataAccess.Update(prize);

                trans.Complete();
                return Optional<string>.Ok("success");
            });
        }

        /// <summary>
        /// 新增收件人資料
        /// </summary>
        /// <param name="account"></param>
        /// <param name="vm"></param>
        private void AddContractAddress(ExchangeApiUpdateViewModel vm)
        {
            if (vm.IsSaveAddress)
            {
                MemberAddress memberAddress = AutoMapperInstance.ConvertModel<ExchangeApiUpdateViewModel, MemberAddress>(vm);

                var memberAddressdataAccess = new GenericDataAccess<MemberAddress>(unitofWork);
                var memberdataAccess = new GenericDataAccess<Member.Entities.Member>(unitofWork);

                Member.Entities.Member member = memberdataAccess.QueryByCondition(x => x.Account == account).Single();

                memberAddress.MemberId = member.MemberId;
                memberAddress.CreateDateTime = DateTime.UtcNow;

                memberAddressdataAccess.Add(memberAddress);
            }
        }
        private void AddContractAddress(ContactDataUpdateViewModel vm)
        {
            if (vm.IsSaveAddress)
            {
                MemberAddress memberAddress = AutoMapperInstance.ConvertModel<ContactDataUpdateViewModel, MemberAddress>(vm);

                var memberAddressdataAccess = new GenericDataAccess<MemberAddress>(unitofWork);
                var memberdataAccess = new GenericDataAccess<Member.Entities.Member>(unitofWork);

                Member.Entities.Member member = memberdataAccess.QueryByCondition(x => x.Account == account).Single();

                memberAddress.MemberId = member.MemberId;
                memberAddress.CreateDateTime = DateTime.UtcNow;

                memberAddressdataAccess.Add(memberAddress);
            }
        }

        /// <summary>
        /// Parse String
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public string ParseString(object obj)
        {
            return obj == null || DBNull.Value == obj ? string.Empty : obj.ToString();
        }


        public Optional<ExchangeShippingDataViewModel> CreateShippingData(Guid guid)
        {
            return logger.TryCatch(() =>
            {
                ExchangeRecord exchangeData = exchangeDataAccess.QueryByCondition(x => x.GUID == guid).Single();

                var vm = AutoMapperInstance.ConvertModel<ExchangeRecord, ExchangeShippingDataViewModel>(exchangeData);

                if (exchangeData.ShippingId != null)
                {
                    vm.ShippingName = exchangeData.Shipping.ShippingName;
                    vm.ShippingContactPhone = exchangeData.Shipping.ShippingContactPhone;
                    vm.ShippingWebSite = exchangeData.Shipping.ShippingWebSite;
                }

                return Optional<ExchangeShippingDataViewModel>.Ok(vm);
            });
        }


        public Optional<string> CreateShippingData(ExchangeShippingDataViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                ExchangeRecord exchangeData = exchangeDataAccess.QueryByCondition(x => x.GUID == vm.GUID).SingleOrDefault();

                SetShippingData(vm, exchangeData);

                return Optional<string>.Ok("success");
            });
        }

        private void SetShippingData(ExchangeShippingDataViewModel vm, ExchangeRecord exchangeData)
        {
            if (exchangeData.ShippingId != null)
            {
                UpdateShippingRecord(vm, exchangeData);
            }

            else
            {
                var shippingId = AddShippingRecord(vm);
                exchangeData.ShippingId = shippingId;
            }

            UpdateExchangeRecord(vm, exchangeData);
        }

        private void UpdateExchangeRecord(ExchangeShippingDataViewModel vm, ExchangeRecord exchangeData)
        {
            exchangeData.Status = vm.Status;
            exchangeData.ShippingNo = vm.ShippingNo;
            exchangeData.ShippingTime = vm.ShippingTime;
            exchangeData.UpdateDateTime = DateTime.UtcNow;

            exchangeDataAccess.Update(exchangeData);
        }

        private long AddShippingRecord(ExchangeShippingDataViewModel vm)
        {
            Shipping shipping = new Shipping();

            shipping.ShippingName = vm.ShippingName;
            shipping.ShippingContactPhone = vm.ShippingContactPhone;
            shipping.ShippingWebSite = vm.ShippingWebSite;
            shipping.UpdateDateTime = DateTime.UtcNow;
            shipping.GUID = Guid.NewGuid();
            shipping.CreateDateTime = DateTime.UtcNow;

            shippingDataAccess.Add(shipping);

            return shipping.Id;
        }

        private void UpdateShippingRecord(ExchangeShippingDataViewModel vm, ExchangeRecord exchangeData)
        {
            exchangeData.Shipping.ShippingName = vm.ShippingName;
            exchangeData.Shipping.ShippingContactPhone = vm.ShippingContactPhone;
            exchangeData.Shipping.ShippingWebSite = vm.ShippingWebSite;
            exchangeData.Shipping.UpdateDateTime = DateTime.UtcNow;

            shippingDataAccess.Update(exchangeData.Shipping);
        }

        public Optional<string> UpdateExchangeStatus(ExchangeUpdateStatusViewModel vm)
        {
            return logger.Transaction(() =>
            {
                var result = exchangeDataAccess.QueryByCondition(ExchangeListFilter(vm.Condition, vm)).ToList();
                for (int i = 0; i < result.Count(); i++)
                {
                    var innerValidate = InnerValidate(result[i].Account);
                    if (innerValidate)
                        result[i].Status = vm.Status;
                }
                exchangeDataAccess.Update(result);
                return Optional<string>.Ok("success");
            });
        }

        /// <summary>
        /// 根據條件排除
        /// </summary>
        /// <returns></returns>
        private Expression<Func<ExchangeRecord, Boolean>> ExchangeListFilter(int condition, ExchangeUpdateStatusViewModel vm)
        {

            if (condition == 1) // 僅修改準備中的"宅配"訂單
                return x => x.Id >= vm.LowerId & x.Id <= vm.UpperId & x.Status == (int)ExchangeStatusTypeCode.Prepareing & x.Type != (int)ExchangeTypeName.PickUpYouself & x.ContactAddress != null & x.ContactPhone != null;
            if (condition == 2) // 僅修改出貨中的"宅配"訂單
                return x => x.Id >= vm.LowerId & x.Id <= vm.UpperId & x.Status == (int)ExchangeStatusTypeCode.Shippping & x.Type != (int)ExchangeTypeName.PickUpYouself & x.ContactAddress != null & x.ContactPhone != null;
            if (condition == 3) // 排除另一個世界的資料(核定取消、已經出貨、逾時未領)
                return x => x.Id >= vm.LowerId & x.Id <= vm.UpperId &
                x.Status != (int)ExchangeStatusTypeCode.Arrival & x.Status != (int)ExchangeStatusTypeCode.Overtime & x.Status != (int)ExchangeStatusTypeCode.ApprovedCancel;
            return x => x.Id >= vm.LowerId & x.Id <= vm.UpperId;  // 無
        }

        /// <summary>
        /// 驗證編號是否存在
        /// </summary>
        /// <param name="id">兌獎編號</param>
        /// <returns></returns>
        public VOptional<bool> HasExchangeId(long id)
        {
            var exchange = exchangeDataAccess.QueryByCondition(m => m.Id == id).SingleOrDefault();
            bool result = (exchange != null ? true : false);
            return VOptional<bool>.Ok(result);
        }

        public Dictionary<string, long> StatusList()
        {
            Dictionary<string, long> statusDic = new Dictionary<string, long>();
            var statusList = exchangeStatusDataAccess.QueryByCondition(x => true).ToList();
            foreach (var status in statusList)
            {
                statusDic.Add(status.StatusName, status.ExchangeStatusId);
            }
            return statusDic;
        }

        public bool TicketUsed(int status)
        {
            if (status == (int)ExchangeStatusTypeCode.Arrival
                || status == (int)ExchangeStatusTypeCode.Reject
                || status == (int)ExchangeStatusTypeCode.Overtime
                || status == (int)ExchangeStatusTypeCode.ApprovedCancel)

                return true;

            return false;
        }

        public void Dispose()
        {
            if (prizeDataAccess != null)
            {
                prizeDataAccess.Dispose();
            }
        }
    }
}