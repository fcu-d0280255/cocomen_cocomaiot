using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Format.DateFormat;
using Binodata.IoT.Library.Helper;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.ReservationTimeBusiness.ViewModels;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.DefaultReservationTimeBusiness
{
    public class ReservationTimeServant : IDisposable
    {
        private UserInfo user = null;
        private string account = null;
        private COCOMA_MEMBER_DBEntities DbModel;
        private static Logger logger = LogManager.GetCurrentClassLogger();

        private void initial()
        {
            DbModel = new COCOMA_MEMBER_DBEntities();
        }

        public ReservationTimeServant()
        {
            initial();
        }

        public ReservationTimeServant(UserInfo userInfo)
        {
            user = userInfo;
            initial();
        }

        public ReservationTimeServant(string cellphone)
        {
            account = cellphone;
            initial();
        }

        public Optional<List<ReservationSettingDateTimeListViewModel>> Index()
        {
            return logger.Transaction(() =>
            {
                var nowtime = TimeZoneFactory.GetTimeZoneNow("Taipei");

                var vm = DbModel.ReservationSettingDateTime.Where(x => x.ReservatitionTime > nowtime).Select(x => new ReservationSettingDateTimeListViewModel
                {
                    Id = x.Id,
                    ReservatitionTime = (DateTime)x.ReservatitionTime,
                    PlaceName = x.ReservationPlace.Name,
                    IsPublish = x.IsPublish
                }).ToList();

                return Optional<List<ReservationSettingDateTimeListViewModel>>.Ok(vm);
            });
        }

        public Optional<List<ReservationPlaceListViewModel>> PlaceList()
        {
            return logger.Transaction(() =>
            {
                var vm = DbModel.ReservationPlace.Select(x => new ReservationPlaceListViewModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    Address = x.Address,
                    Latitude = (double)x.Latitude,
                    Longitude = (double)x.Longitude,
                    IsPublish = x.IsPublish
                }).ToList();
                return Optional<List<ReservationPlaceListViewModel>>.Ok(vm);
            });
        }

        public Optional<List<PrizePlaceListViewModel>> PrizePlaceList()
        {
            return logger.Transaction(() =>
            {
                List<PrizePlaceListViewModel> vm = new List<PrizePlaceListViewModel>();
                var query = DbModel.ReservationPrizeSetting.Where(x => true);
                if (query != null)
                {
                    var prize = DbModel.Prize.Where(x => true).Select(x => new
                    {
                        x.Id,
                        PrizeGuid = x.GUID,
                        PrizeName = x.Name,
                        PrizeTitle = x.Title,
                        PrizeRule = x.PrizeRule.PrizeRuleType.TypeName
                    }).Concat(DbModel.VirtualPrize.Where(x => true).Select(x => new
                    {
                        x.Id,
                        PrizeGuid = x.GUID,
                        PrizeName = x.Name,
                        PrizeTitle = x.Title,
                        PrizeRule = x.PrizeRule.PrizeRuleType.TypeName
                    }));

                    vm = query.Join(prize, x => x.PrizeGuid, y => y.PrizeGuid, (x, y) => new PrizePlaceListViewModel
                    {
                        Id = x.Id,
                        PrizeGuid = y.PrizeGuid,
                        PrizeTitle = y.PrizeTitle,
                        PrizeName = y.PrizeName,
                        PrizeRule = y.PrizeRule,
                        PlaceName = x.ReservationPlace.Name,
                        IsPulish = x.IsPulish
                    }).ToList();
                }

                return Optional<List<PrizePlaceListViewModel>>.Ok(vm);
            });
        }

        public Optional<List<ReservationRecordListViewModel>> RecordList()
        {
            return logger.Transaction(() =>
            {
                List<ReservationRecordListViewModel> vm = new List<ReservationRecordListViewModel>();
                DateTime limitdate = TimeZoneFactory.GetTimeZoneNow("Taipei").AddDays(-5);
                var query = DbModel.View_PrizeRecord.Where(x => x.ReservationId != null)
                .Join(DbModel.Member.Where(x => true), x => x.Account, y => y.Account, (x, y) => new { record = x, member = y })
                .Join(DbModel.ReservationSettingDateTime.Where(x => x.ReservatitionTime > limitdate), x => x.record.ReservationId, y => y.Id, (x, y) => new { x.record, x.member, time = y })
                .Select(x => new ReservationRecordListViewModel
                {
                    Guid = x.record.GUID,
                    Account = x.record.Account,
                    Name = x.member.Name,
                    PrizeName = x.record.Name,
                    PrizeTitle = x.record.Title,
                    PrizeRule = x.record.PrizeRuleTypeName,
                    PrizeStatus = x.record.Status == (int)ExchangeStatusTypeCode.Arrival,
                    PlaceName = x.time.ReservationPlace.Name,
                    ReservationTime = (DateTime)x.time.ReservatitionTime
                });
                if (query != null)
                    vm = query.ToList();
                return Optional<List<ReservationRecordListViewModel>>.Ok(vm);
            });
        }

        public Optional<String> Create(ReservationSettingDateTimeCreateViewModel request)
        {
            return logger.Transaction(() =>
            {
                DbModel.ReservationSettingDateTime.Add(new ReservationSettingDateTime
                {
                    ReservatitionTime = request.ReservationTime,
                    ReservationPlaceId = request.PlaceId,
                    IsPublish = true
                });
                DbModel.SaveChanges();
                return Optional<String>.Ok("");
            });
        }

        public List<SelectListItem> PlaceSelectList()
        {
            var vm = DbModel.ReservationPlace.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name + "(" + x.Address + ")"
            }).ToList();
            return vm;
        }

        public Optional<String> PlaceCreate(ReservationPlaceCreateViewModel request)
        {
            return logger.Transaction(() =>
            {
                DbModel.ReservationPlace.Add(new ReservationPlace
                {
                    Name = request.Name,
                    Address = request.Address,
                    Longitude = request.Longitude,
                    Latitude = request.Latitude
                });
                DbModel.SaveChanges();
                return Optional<String>.Ok("");
            });
        }

        public Optional<PrizePlaceCreateViewModel> PrizeSelectList()
        {
            return logger.Transaction(() =>
            {

                List<SelectListItem> vm = new List<SelectListItem>();

                var prize = DbModel.Prize.Select(x => new
                {
                    Guid = x.GUID,
                    x.Name,
                    x.Title
                });

                var vprize = DbModel.VirtualPrize.Where(x => x.DueDateTime > DateTime.UtcNow).Select(x => new
                {
                    Guid = x.GUID,
                    x.Name,
                    x.Title
                });

                foreach (var item in prize)
                {
                    vm.Add(new SelectListItem
                    {
                        Value = item.Guid.ToString(),
                        Text = String.Format("實體:{0}({1})", item.Name, item.Title)
                    });
                }

                foreach (var item in vprize)
                {
                    vm.Add(new SelectListItem
                    {
                        Value = item.Guid.ToString(),
                        Text = String.Format("虛擬:{0}({1})", item.Name, item.Title)
                    });
                }

                PrizePlaceCreateViewModel result = new PrizePlaceCreateViewModel();
                result.Prize = vm;
                result.Place = this.PlaceSelectList();


                return Optional<PrizePlaceCreateViewModel>.Ok(result);
            });
        }

        public Optional<string> CreatePrizePlace(PrizePlaceCreateRequestViewModel vm)
        {
            return logger.Transaction(() =>
            {
                Guid guid = Guid.Parse(vm.PrizeGuid);
                long id = Int64.Parse(vm.PlaceId);
                if (DbModel.ReservationPrizeSetting.Where(x => x.PrizeGuid == guid && x.PlaceId == id).Any())
                    return Optional<string>.Error("已經創建過了!");

                DbModel.ReservationPrizeSetting.Add(new ReservationPrizeSetting
                {
                    PrizeGuid = Guid.Parse(vm.PrizeGuid),
                    PlaceId = Int64.Parse(vm.PlaceId),
                    CreateDateTime = DateTime.UtcNow,
                    IsPulish = true
                });
                DbModel.SaveChanges();

                return Optional<string>.Ok("");
            });
        }

        public Optional<string> RecordUpdate(Guid guid)
        {
            return logger.Transaction(() =>
            {
                var data = DbModel.View_PrizeRecord.Where(x => x.GUID == guid && x.Type == (int)ExchangeTypeName.PickUpYouself).FirstOrDefault();
                if (data != null)
                {
                    if (data.IsVirtual == false)
                    {
                        var record = DbModel.ExchangeRecord.Where(x => x.GUID == guid).FirstOrDefault();
                        record.Status = (int)ExchangeStatusTypeCode.Arrival;
                    }
                    else
                    {
                        var record = DbModel.VirtualExchangeRecord.Where(x => x.GUID == guid).FirstOrDefault();
                        record.VirtualExchangeRecordDetail.Status = (int)ExchangeStatusTypeCode.Arrival;
                    }

                    DbModel.SaveChanges();
                }
                else
                {
                    return Optional<string>.Error("查無此紀錄或是錯誤紀錄 !!");
                }

                return Optional<string>.Ok("Success !!");
            });
        }

        public Optional<String> TooglePublish(long id)
        {
            return logger.Transaction(() =>
            {
                var data = DbModel.ReservationSettingDateTime.Where(x => x.Id == id).FirstOrDefault();
                data.IsPublish = !data.IsPublish;
                DbModel.SaveChanges();
                return Optional<String>.Ok("");
            });
        }

        public Optional<String> PlaceTooglePublish(long id)
        {
            return logger.Transaction(() =>
            {
                var data = DbModel.ReservationPlace.Where(x => x.Id == id).FirstOrDefault();
                data.IsPublish = !data.IsPublish;
                DbModel.SaveChanges();
                return Optional<String>.Ok("");
            });
        }

        public Optional<string> PrizeTooglePulish(long id)
        {
            return logger.Transaction(() =>
            {
                var data = DbModel.ReservationPrizeSetting.Where(x => x.Id == id).FirstOrDefault();
                data.IsPulish = !data.IsPulish;
                DbModel.SaveChanges();
                return Optional<string>.Ok("");
            });
        }

        public Optional<List<ReservationTimeListViewModel>> ReservationTimeList(string account, Guid guid)
        {
            return logger.Transaction(() =>
            {
                Guid prizeguid;

                //尋找出原本商品的guid
                if (DbModel.ExchangeRecord.Where(x => x.GUID == (Guid)guid).Any())
                {
                    prizeguid = DbModel.ExchangeRecord.Where(x => x.GUID == (Guid)guid).FirstOrDefault().Prize.GUID;
                }
                else if (DbModel.VirtualExchangeRecord.Where(x => x.GUID == (Guid)guid).Any())
                {
                    prizeguid = DbModel.VirtualExchangeRecord.Where(x => x.GUID == (Guid)guid).FirstOrDefault().VirtualPrize.GUID;
                }
                else
                {
                    return Optional<List<ReservationTimeListViewModel>>.Ok(null);
                }

                //找出商品的取貨地點
                var places = DbModel.ReservationPrizeSetting.Where(x => x.PrizeGuid == prizeguid && x.IsPulish).Select(x => x.PlaceId);
                if (places == null)
                {
                    return Optional<List<ReservationTimeListViewModel>>.Ok(null);
                }

                List<ReservationTimeListViewModel> vm = new List<ReservationTimeListViewModel>();
                DateTime limittime = TimeZoneFactory.GetTimeZoneNow("Taipei").AddDays(5);
                var data = DbModel.ReservationSettingDateTime.Where(x => x.ReservatitionTime >= limittime && x.IsPublish && places.Contains(x.ReservationPlaceId));
                if (data != null)
                {
                    var placeid = data.GroupBy(x => x.ReservationPlaceId).Select(x => new { id = x.Key });
                    foreach (var item in placeid)
                    {
                        var query = data.Where(x => x.ReservationPlaceId == item.id);
                        var timelist = query
                        .Select(x => new TimeList
                        {
                            Id = x.Id,
                            SettingTime = (DateTime)x.ReservatitionTime
                        });

                        vm.Add(new ReservationTimeListViewModel
                        {
                            PlaceName = query.FirstOrDefault().ReservationPlace.Name,
                            Address = query.FirstOrDefault().ReservationPlace.Address,
                            Latitude = (double)query.FirstOrDefault().ReservationPlace.Latitude,
                            Longitude = (double)query.FirstOrDefault().ReservationPlace.Longitude,
                            TimeList = timelist.ToList()
                        });
                    }
                }
                return Optional<List<ReservationTimeListViewModel>>.Ok(vm);
            });
        }

        public Optional<string> ReservatedService(string account, Guid guid, long timeid)
        {
            return logger.Transaction(() =>
            {
                var reservationtime = DbModel.ReservationSettingDateTime.Where(x => x.Id == timeid && x.IsPublish).FirstOrDefault();
                if (reservationtime == null)
                    return Optional<string>.Error("無此預約時間!!");

                if (DbModel.ExchangeRecord.Where(x => x.GUID == guid && x.Type == (int)ExchangeTypeName.PickUpYouself).Any())
                {
                    var record = DbModel.ExchangeRecord.Where(x => x.GUID == guid).FirstOrDefault();

                    if (!DbModel.ReservationPrizeSetting.Where(x => x.PrizeGuid == record.Prize.GUID && x.IsPulish)
                    .Where(x => x.PlaceId == reservationtime.ReservationPlaceId).Any())
                        return Optional<string>.Error("此獎品無法自取預約!!");

                    record.ReservationId = timeid;
                }
                else if (DbModel.VirtualExchangeRecord.Where(x => x.GUID == guid).Any())
                {
                    var record = DbModel.VirtualExchangeRecord.Where(x => x.GUID == guid).FirstOrDefault();

                    if (!DbModel.ReservationPrizeSetting.Where(x => x.PrizeGuid == record.VirtualPrize.GUID && x.IsPulish)
                    .Where(x => x.PlaceId == reservationtime.ReservationPlaceId).Any())
                        return Optional<string>.Error("此獎品無法自取預約!!");

                    if (record.VirtualExchangeRecordDetail == null)
                    {
                        record.VirtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                        {
                            Status = record.Status == 1 ? (int)ExchangeStatusTypeCode.Arrival : (int)ExchangeStatusTypeCode.Prepareing,
                            Type = (int)ExchangeTypeName.PickUpYouself,
                        };
                    }
                    record.VirtualExchangeRecordDetail.ReservationId = timeid;
                }
                else
                {
                    return Optional<string>.Error("沒有此紀錄或不是自取狀態 !!");
                }

                DbModel.SaveChanges();
                return Optional<string>.Ok(string.Format("{0}{1}", reservationtime.ReservatitionTime.Regular(), reservationtime.ReservationPlace.Name));
            });
        }

        public Optional<string> Delete(long id)
        {
            return logger.Transaction(() =>
            {
                var item = DbModel.ReservationSettingDateTime.Where(x => x.Id == id).FirstOrDefault();
                DbModel.ReservationSettingDateTime.Remove(item);
                DbModel.SaveChanges();
                return Optional<string>.Ok("");
            });
        }



        #region IDisposable Support

        private bool disposedValue = false; // 偵測多餘的呼叫

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: 處置受控狀態 (受控物件)。
                }

                DbModel.Dispose();
                DbModel = null;
                // TODO: 釋放非受控資源 (非受控物件) 並覆寫下方的完成項。
                // TODO: 將大型欄位設為 null。

                disposedValue = true;
            }
        }

        // TODO: 僅當上方的 Dispose(bool disposing) 具有會釋放非受控資源的程式碼時，才覆寫完成項。
        ~ReservationTimeServant()
        {
            // 請勿變更這個程式碼。請將清除程式碼放入上方的 Dispose(bool disposing) 中。
            Dispose(false);
        }

        // 加入這個程式碼的目的在正確實作可處置的模式。
        public void Dispose()
        {
            // 請勿變更這個程式碼。請將清除程式碼放入上方的 Dispose(bool disposing) 中。
            Dispose(true);
            // TODO: 如果上方的完成項已被覆寫，即取消下行的註解狀態。
            GC.SuppressFinalize(this);
        }
        #endregion   
    }
}
