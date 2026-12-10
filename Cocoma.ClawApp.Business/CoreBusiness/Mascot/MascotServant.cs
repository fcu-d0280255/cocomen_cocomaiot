using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using AutoMapper;
using Binodata.IoT.Library.Helper;
using Binodata.IoT.Library.Format.DateFormat;
using Binodata.IoT.Library.Extension;
using Cocoma.Member.Entities;
using Cocoma.ClawApp.Business.Common;
using Cocoma.ClawApp.Business.Common.Web;
using Cocoma.ClawApp.Business.ViewModels.Web;
using Cocoma.ClawApp.Business.CoreBusiness.Mascot.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mascot
{
    /// <summary>
    /// 吉祥物管理
    /// </summary>
    public class MascotServant : IDisposable
    {
        private COCOMA_MEMBER_DBEntities memberContext;

        private Binodata.IoT.Cocoma.Entities.EF.BINODATA_IOT_COCOMAEntities cocomaContext;

        private static Logger logger = LogManager.GetCurrentClassLogger();

        private const string AZURE_PICTURE_BASE_URL = "http://pic.cocomen-iot.com/upload/";

        public MascotServant()
        {
            initial();
        }

        private void initial()
        {
            memberContext = new COCOMA_MEMBER_DBEntities();
            cocomaContext = new Binodata.IoT.Cocoma.Entities.EF.BINODATA_IOT_COCOMAEntities();
        }

        /// <summary>
        /// 開發紀錄用 Log
        /// </summary>
        /// <param name="title">標題</param>
        /// <param name="description">描述</param>
        /// <param name="comment">內容</param>
        /// <returns></returns>
        public TestLogVm TestLog(string title, string description, string comment)
        {
            TestLogVm testLogVm = new TestLogVm
            {
                Title = title,
                Description = description,
                Comment = comment,
                CreateDateTime = DateTime.UtcNow.ToTaipeiTime()
            };
            memberContext.TestLog.Add(new TestLog
            {
                Title = testLogVm.Title,
                Description = testLogVm.Description,
                Comment = testLogVm.Comment,
                CreateDateTime = testLogVm.CreateDateTime
            });
            memberContext.SaveChanges();

            return testLogVm;
        }

        /// <summary>
        /// Beacon列表
        /// </summary>
        /// <returns>Beacon列表</returns>
        public List<BeaconListVm> GetBeaconList()
        {
            //var data = cocomaContext.StoreLocations.ToList();

            return memberContext.Beacon.ToList().Select(b =>
            new BeaconListVm
            {
                BeaconId = b.BeaconId,
                LocationAddress = cocomaContext.StoreLocations.Where(c => c.LocationGUID == b.LocationGuid).Select(c => c.LocationAddress).FirstOrDefault(),
                LocationCityName = cocomaContext.StoreLocations.Where(l => l.LocationGUID == b.LocationGuid).Select(c => c.City).FirstOrDefault(),
                LocationGuid = b.LocationGuid.Value,
                LocationLatitude = cocomaContext.StoreLocations.Where(l => l.LocationGUID == b.LocationGuid).Select(c => c.Latitude).FirstOrDefault(),
                LocationLongitude = cocomaContext.StoreLocations.Where(l => l.LocationGUID == b.LocationGuid).Select(c => c.Longitude).FirstOrDefault(),
                LocationName = cocomaContext.StoreLocations.Where(l => l.LocationGUID == b.LocationGuid).Select(c => c.LocationCode).FirstOrDefault(),
                LocationTownName = cocomaContext.StoreLocations.Where(l => l.LocationGUID == b.LocationGuid).Select(c => c.Town).FirstOrDefault(),
                LocationTypeName = cocomaContext.StoreLocations.Where(l => l.LocationGUID == b.LocationGuid).Select(c => c.StoreLocationType.LocationTypeName).FirstOrDefault(),
                Major = b.Major,
                MascotId = memberContext.Mascot.Where(m => m.LocationGuid == b.LocationGuid).Select(c => c.MascotId).FirstOrDefault(),
                MascotName = memberContext.Mascot.Where(m => m.LocationGuid == b.LocationGuid).Select(c => c.Name).FirstOrDefault(),
                Minor = b.Minor,
                Name = b.Name
            }).ToList();
        }

        /// <summary>
        /// 取得吉祥物明細資料
        /// </summary>        
        public MascotDetailVm GetDetail(Guid mascotId, long memberId)
        {
            var mascot = memberContext.Mascot
                .Include(m => m.MascotInteractLog)
                .Include(m => m.MascotGradeArea)
                .Include(m => m.MascotPhoto)
                .Include(m => m.MascotDay)
                .FirstOrDefault(m => m.MascotId == mascotId && m.IsEnabled && m.IsPublish);

            if (mascot == null) return null;

            var vm = new MascotDetailVm
            {
                MascotId = mascot.MascotId,
                MascotName = mascot.Name,
                LocationId = mascot.LocationGuid,
                LocationCode = cocomaContext.StoreLocations
                .FirstOrDefault(s => s.LocationGUID == mascot.LocationGuid)?.LocationCode,
                Lvl = mascot.MascotGrade?.Grade,
                HpTotal = mascot.MascotGrade.Hp,
                NowHp = mascot.Hp > mascot.MascotGrade.Hp ? mascot.MascotGrade.Hp : mascot.Hp,
                GPTotal = mascot.MascotInteractLog.Sum(u => u.Number),
                ExpTotal = mascot.MascotGrade?.Exp,
                NowExp = mascot.Exp > mascot.MascotGrade.Exp ? mascot.MascotGrade.Exp : mascot.Exp,
                PhotoBackground = mascot.PhotoId.HasValue ? new CodeNameVm()
                {
                    Code = $"{AZURE_PICTURE_BASE_URL}{mascot.MascotPhoto.ControllerName}/{mascot.PhotoId.Value}{mascot.MascotPhoto.ExtensionName}",
                    Name = mascot.MascotPhoto.FileName
                } : null,
                MascotUser = new MascotUserVm
                {
                    GpCount = (mascot.MascotInteractLog.Where(u => u.MemberId == memberId).Sum(l => l.Number)),
                    GameCount = memberContext.MemberPocket.Where(c => c.MemberId == memberId && (c.CurrencyId == 1 || c.CurrencyId == 2 || c.CurrencyId == 4)).Sum(c => c.Amount),
                    CoinCount = memberContext.MemberPocket.Where(c => c.MemberId == memberId && c.CurrencyId == 3).Sum(c => c.Amount)
                },
                PropStoreUser = memberContext.MemberPropStore
                .Include(c => c.PropStore)
                .OrderByDescending(c => c.UpdatedDate)
                .Where(c => c.MemberId == memberId && c.Amount > 0)
                .Select(c => new MemberPropStoreVm()
                {
                    PropId = c.PropId,
                    Name = c.PropStore.Name,
                    Amount = c.Amount
                }).ToList()
            };

            var ballPacket = memberContext.BallPocket.Include(c => c.Ball).Where(c => c.MemberId == memberId && c.Ball.BallNumber >= 100).ToList();
            vm.MascotUser.BallCount = ballPacket.Sum(c => c.Amount);

            // 取得等級對應圖檔
            var gradeArea = mascot.MascotGradeArea.FirstOrDefault(g => g.StartNumber <= mascot.MascotGrade.Grade && g.EndNumber >= mascot.MascotGrade.Grade);
            if (gradeArea != null && gradeArea.RelMascotGradeAreaPhoto != null)
            {

                var areaPhoto = gradeArea.RelMascotGradeAreaPhoto;
                var photoStandbys = gradeArea.RelMascotGradeAreaPhoto.Where(a => a.TypeId == 1)
                    .Select(a => new CodeNameVm
                    {
                        Code = $"{AZURE_PICTURE_BASE_URL}{a.MascotPhoto.ControllerName}/{a.PhotoId}{a.MascotPhoto.ExtensionName}",
                        Name = a.MascotPhoto.FileName
                    }).ToList();
                Random rdm = new Random();
                var photoIndex = rdm.Next(photoStandbys.Count);
                vm.PhotoStandbys = photoStandbys[photoIndex];

                var photoActions = gradeArea.RelMascotGradeAreaPhoto.Where(a => a.TypeId == 2)
                    .Select(a => new CodeNameVm
                    {
                        Code = $"{AZURE_PICTURE_BASE_URL}{a.MascotPhoto.ControllerName}/{a.PhotoId}{a.MascotPhoto.ExtensionName}",
                        Name = a.MascotPhoto.FileName
                    }).ToList();
                photoIndex = rdm.Next(photoActions.Count);
                vm.PhotoActions = photoActions[photoIndex];
            };

            return vm;
        }

        /// <summary>
        /// 觸發吉祥物
        /// </summary>
        /// <param name="major">major</param>
        /// <param name="minor">minor</param>
        /// <returns>觸發後回饋的資料</returns>
        public MascotResult<MascotDetailVm> TriggerDetail(string major, string minor, long memberId)
        {
            var result = new MascotResult<MascotDetailVm>();

            var beacon = memberContext.Beacon.FirstOrDefault(b => b.Major == major && b.Minor == minor && b.IsEnabled && b.IsPublish);
            if (beacon == null)
            {
                result.ResultCode = -1;
                result.Valid = false;
                result.ResultMessage = "無對應的 beacon";
                result.Value = null;
                return result;
            }
            var mascot = memberContext.Mascot
                .Include(m => m.MascotInteractLog)
                .Include(m => m.MascotGradeArea)
                .Include(m => m.MascotPhoto)
                .Include(m => m.MascotDay)
                .Where(m => m.LocationGuid == beacon.LocationGuid && m.IsEnabled && m.IsPublish)
                .FirstOrDefault();

            if (mascot == null)
            {
                result.ResultCode = -1;
                result.Valid = false;
                result.ResultMessage = "這裡沒有吉祥物";
                result.Value = null;
                return result;
            }
            
            //取消觸發機率

            //int rate = 0;
            //if (mascot.MascotDay != null && mascot.MascotDay.IsEnabled && mascot.MascotDay.IsPublish)
            //{
            //    rate = mascot.MascotDay.DayRate;
            //}
            //var isTrigger = isTriggerByRate(rate);
            //if (!isTrigger)
            //{
            //    result.ResultCode = -1;
            //    result.Valid = false;
            //    result.ResultMessage = "未觸發";
            //    result.Value = null;
            //    return result;
            //}

            var locationCode = cocomaContext.StoreLocations
                .FirstOrDefault(s => s.LocationGUID == mascot.LocationGuid)?.LocationCode;

            var vm = new MascotDetailVm
            {
                MascotId = mascot.MascotId,
                MascotName = mascot.Name,
                LocationId = mascot.LocationGuid,
                LocationCode = locationCode,
                Lvl = mascot.MascotGrade?.Grade,
                HpTotal = mascot.MascotGrade.Hp,
                NowHp = mascot.Hp > mascot.MascotGrade.Hp ? mascot.MascotGrade.Hp : mascot.Hp,
                GPTotal = mascot.MascotInteractLog.Sum(u => u.Number),
                ExpTotal = mascot.MascotGrade?.Exp,
                NowExp = mascot.Exp > mascot.MascotGrade.Exp ? mascot.MascotGrade.Exp : mascot.Exp,
                PhotoBackground = mascot.PhotoId.HasValue ? new CodeNameVm()
                {
                    Code = $"{AZURE_PICTURE_BASE_URL}{mascot.MascotPhoto.ControllerName}/{mascot.PhotoId.Value}{mascot.MascotPhoto.ExtensionName}",
                    Name = mascot.MascotPhoto.FileName
                } : null,
                MascotUser = new MascotUserVm
                {
                    GpCount = (mascot.MascotInteractLog.Where(u => u.MemberId == memberId).Sum(l => l.Number)),
                    GameCount = memberContext.MemberPocket.Where(c => c.MemberId == memberId && (c.CurrencyId == 1 || c.CurrencyId == 2 || c.CurrencyId == 4)).Sum(c => c.Amount),
                    CoinCount = memberContext.MemberPocket.Where(c => c.MemberId == memberId && c.CurrencyId == 3).Sum(c => c.Amount)
                },
                PropStoreUser = memberContext.MemberPropStore
                .Include(c => c.PropStore)
                .OrderByDescending(c => c.PropStore.UpdatedDate)
                .Where(c => c.MemberId == memberId && c.Amount > 0)
                .Select(c => new MemberPropStoreVm()
                {
                    PropId = c.PropId,
                    Name = c.PropStore.Name,
                    Amount = c.Amount
                }).ToList()
            };

            // 取得使用者今日已觸發次數
            var today = DateTime.Today;
            var count = memberContext.MascotInteractLog.Count(
                l => l.MascotId == mascot.MascotId && l.LogDate == today);

            // 取得今日觸發上限並設定吉祥物是否已餵飽
            var max = mascot.MascotDay.DayNumber;
            vm.IsLast = (count >= max);

            // 取得擁有的進擊球數量
            var ballPacket = memberContext.BallPocket.Include(x => x.Ball).Where(c => c.MemberId == memberId && c.Ball.BallNumber >= 100).ToList();
            vm.MascotUser.BallCount = ballPacket.Sum(c => c.Amount);

            // 取得等級對應圖檔
            var gradeArea = mascot.MascotGradeArea.FirstOrDefault(g => g.StartNumber <= mascot.MascotGrade.Grade && g.EndNumber >= mascot.MascotGrade.Grade);
            if (gradeArea != null && gradeArea.RelMascotGradeAreaPhoto != null)
            {
                var areaPhoto = gradeArea.RelMascotGradeAreaPhoto;
                var photoStandbys = gradeArea.RelMascotGradeAreaPhoto.Where(a => a.TypeId == 1)
                    .Select(a => new CodeNameVm
                    {
                        Code = $"{AZURE_PICTURE_BASE_URL}{a.MascotPhoto.ControllerName}/{a.PhotoId}{a.MascotPhoto.ExtensionName}",
                        Name = a.MascotPhoto.FileName
                    }).ToList();
                Random rdm = new Random();
                var photoIndex = rdm.Next(photoStandbys.Count);
                vm.PhotoStandbys = photoStandbys[photoIndex];

                var photoActions = gradeArea.RelMascotGradeAreaPhoto.Where(a => a.TypeId == 2)
                    .Select(a => new CodeNameVm
                    {
                        Code = $"{AZURE_PICTURE_BASE_URL}{a.MascotPhoto.ControllerName}/{a.PhotoId}{a.MascotPhoto.ExtensionName}",
                        Name = a.MascotPhoto.FileName
                    }).ToList();
                photoIndex = rdm.Next(0, photoActions.Count);
                vm.PhotoActions = photoActions[photoIndex];
            };

            result.Value = vm;
            result.Valid = true;
            result.ResultCode = 0;
            result.ResultMessage = "已觸發";
            return result;
        }

        /// <summary>
        /// 餵食吉祥物
        /// </summary>
        /// <param name="item">餵食內容</param>
        /// <param name="memberId">目前使用者</param>
        /// <returns>餵食結果</returns>
        public MascotResult<MascotFeedbackVm> Feed(FeedItem item, long memberId)
        {
            var result = new MascotResult<MascotFeedbackVm>();

            var mascot = memberContext.Mascot
                .Include(m => m.MascotDay)
                .Include(m => m.MascotInteractLog)
                .Include(x => x.Interact)
                .FirstOrDefault(m => m.MascotId == item.MascotId && m.IsEnabled);

            if (mascot == null)
            {
                return new MascotResult<MascotFeedbackVm>
                {
                    ResultCode = -1,
                    ResultMessage = "查無目前吉祥物",
                    Valid = false
                };
            }
            
            // 取得使用者今日觸發次數
            var today = DateTime.Today;
            var count = memberContext.MascotInteractLog.Count(
                l => l.MascotId == item.MascotId && l.LogDate == today);
            // 取得今日觸發上限
            var max = mascot.MascotDay.DayNumber;

            
            if (count >= max)
            {
                return new MascotResult<MascotFeedbackVm>
                {
                    ResultCode = -1,
                    ResultMessage = "已達今日餵食次數上限",
                    Valid = false
                };
            }

            string message;
            // 檢查目前使用者是否擁有餵食內容的足夠額度，若足夠則順便予以扣除
            if (!checkThenUpdatePacket(item.ItemType, memberId, item.PropId, out message, item.BallNumber))
            {
                return new MascotResult<MascotFeedbackVm>
                {
                    ResultCode = -1,
                    ResultMessage = message,
                    Valid = false
                };
            }

            // 透過機率設定隨機取得獎品
            InteractReward reward = null;

            // 餵食
            reward = feedbackItemByRewardRate(item, mascot.Interact);

            if (reward == null)
            {
                return new MascotResult<MascotFeedbackVm>
                {
                    ResultCode = -1,
                    ResultMessage = "沒有設定目前餵食種類所能得到的對應獎品機率",
                    Valid = false
                };
            }

            var gift = memberContext.InteractGift.FirstOrDefault(g => g.InteractGiftId == reward.InteractGiftId);
            GetPrizeFeedbackResult prizeBack = new GetPrizeFeedbackResult();
            // 獎品為隨機贈品時，跑隨機贈品機率運算來決定隨機贈品
            if (gift.GiftType == (short)ItemTypes.Prize)
            {
                prizeBack = getPrizeFeedback();
                if (!prizeBack.IsSucess)
                {
                    return new MascotResult<MascotFeedbackVm>
                    {
                        ResultCode = -1,
                        ResultMessage = prizeBack.Message,
                        Valid = false
                    };
                }
            }

            // 將取得的獎品收入背包或贈品紀錄中
            var recordguid = acceptReward(memberId, reward, prizeBack);

            var v = new MascotFeedbackVm
            {
                PrizeName = prizeBack?.PrizeName,
                PrizeDesc = prizeBack?.PrizeDescription,
                PrizePicture = prizeBack?.PrizePictureUrl,
                GiftType = (ItemTypes)gift.GiftType,
                RewardAmount = reward.RewardAmount,
                IsPrizeVirtual = (prizeBack?.IsPrizeVirtual) ?? false,
                PrizeGuid = recordguid,
                ShippingType = prizeBack.PrizeShippingType,
                IsPrizeReservation = prizeBack.IsPrizeReservation
            };

            var member = memberContext.Member.FirstOrDefault(m => m.MemberId == memberId);

            v.IsLast = (count >= (max - 1));

            var location = cocomaContext.StoreLocations.FirstOrDefault(l => l.LocationGUID == mascot.LocationGuid);

            // 要增加的血量值
            int hpValue = 0;

            // 要增加的經驗值
            int expValue = 1;

            // 要增加的遊玩次數
            int hitsValue = 1;

            // 要增加的貢獻值
            int contributionValue = 1;
            string propName = null;
            if ((int)item.ItemType == 2 && item.BallNumber.HasValue)
            {
                propName = (item.BallNumber.Value > 99 ? "橘色" : "彩色") + ((item.BallNumber.Value) % 100);
            }

            var propStoreData = memberContext.PropStore.Find(item.PropId);
            if (propStoreData != null)
            {
                hpValue = propStoreData.HpValue;
                expValue = propStoreData.ExpValue;
                contributionValue = propStoreData.ContributionValue;
                hitsValue = 3;
                propName = propStoreData.Name;
            }

            // 互動紀錄
            var log = new MascotInteractLog
            {
                Action = "餵食",
                LocationCode = location.LocationCode,
                LocationId = location.LocationId,
                GiftType = (short)v.GiftType,
                GiftAmount = reward.RewardAmount,
                MascotId = item.MascotId,
                MascotName = mascot.Name,
                MemberId = memberId,
                MemberAccount = member.Account,
                MemberName = member.Name,
                Number = contributionValue,
                PropsGuid = item.PropId,
                PropsName = propName,
                ItemType = (short)item.ItemType,
                LogDate = DateTime.UtcNow.ToTaipeiTime().Date,
                CreatedDate = DateTime.UtcNow.ToTaipeiTime(),
                UpdatedDate = DateTime.UtcNow.ToTaipeiTime(),
                CreatedBy = member.Name,
                UpdatedBy = member.Name,
                LogId = Guid.NewGuid()
            };

            if (gift.GiftType == (short)ItemTypes.Prize)
            {
                log.PrizeGuid = prizeBack.PrizeGuid;
                log.IsPrizeVirtual = v.IsPrizeVirtual;
                log.PrizeName = v.PrizeName;
            }

            if (gift.GiftType == (short)ItemTypes.Ball && item.BallNumber.HasValue)
            {
                log.PropsGuid = memberContext.Ball.FirstOrDefault(b => b.BallNumber == item.BallNumber)?.GUID;
                log.PropsName = memberContext.Ball.FirstOrDefault(b => b.BallNumber == item.BallNumber)?.BallNumber.ToString();
            }

            memberContext.MascotInteractLog.Add(log);

            mascot.Hp += hpValue;

            // 增加目前吉祥物經驗值與遊玩次數
            mascot.Exp += expValue;

            // 取得目前 Exp 對應的 MascotGrade
            var gradeData = memberContext.MascotGrade.Where(g => g.Exp >= mascot.Exp).OrderBy(g => g.Grade).FirstOrDefault();

            // 依照目前 mascot 的 Exp 設定為正確的 grade
            if (gradeData != null && mascot.GradeId != gradeData.GradeId)
            {
                mascot.GradeId = gradeData.GradeId;
            }

            // TODO: 商城道具需 + 3
            mascot.Hits += hitsValue;

            memberContext.SaveChanges();

            // 重新取得吉祥物最新資訊
            var mascotVm = GetDetail(item.MascotId, memberId);
            if (mascotVm == null)
            {
                return new MascotResult<MascotFeedbackVm>
                {
                    ResultCode = -1,
                    ResultMessage = "這裡沒有吉祥物",
                    Valid = false
                };
            }

            mascotVm.IsLast = v.IsLast;

            result.Value = v;
            result.Value.Mascot = mascotVm;
            result.ResultCode = 0;
            result.ResultMessage = "互動完成";
            result.Valid = true;
            return result;
        }

        /// <summary>
        /// 吉祥物升級所需表
        /// </summary>
        /// <returns></returns>
        public List<MascotGradeVm> GetMascotGrade()
        {
            var data = new List<MascotGradeVm>();
            data.Add(new MascotGradeVm()
            {
                Grade = 1,
                Hp = 100,
                Exp = 0
            });
            data.Add(new MascotGradeVm()
            {
                Grade = 2,
                Hp = 150,
                Exp = 50
            });
            return data;
        }

        /// <summary>
        /// 餵食手札
        /// </summary>
        /// <param name="mascotId">吉祥物編號</param>
        /// <param name="memberId">user id(int)</param>
        /// <param name="query">分頁參數</param>
        /// <returns></returns>
        public PageResult<FeedLogMonthVm> GetFeedLog(Guid mascotId, long memberId, QueryVm query)
        {
            var data = new PageResult<FeedLogMonthVm>();

            var mascot = memberContext.Mascot.Include(x => x.MascotInteractLog).FirstOrDefault(m => m.MascotId == mascotId);
            if (mascot == null)
            {
                return data;
            }

            var location = cocomaContext.StoreLocations.FirstOrDefault(l => l.LocationGUID == mascot.LocationGuid);
            if (location == null)
            {
                return data;
            }

            // 商城道具
            var propStoreData = memberContext.PropStore.Include(x => x.MascotPhoto).ToList();
            var prizeData = memberContext.Prize.ToList();
            var virtualPrizeData = memberContext.VirtualPrize.ToList();

            var logs = mascot.MascotInteractLog;
            var pageData = logs
                .OrderByDescending(x => x.CreatedDate)
                .Where(x => x.MemberId == memberId)
                .Select(l =>
                {
                    var vm = new FeedLogMonthVm
                    {
                        ActionName = l.Action,
                        LocationId = mascotId,
                        LocationName = location.LocationCode,
                        LogDateTime = l.CreatedDate.ToString("yyyyMMddHHmm"),
                        PrizeAmount = l.GiftAmount
                    };
                    switch (l.ItemType)
                    {
                        case (short)ItemTypes.Times:
                            vm.UseItem = "次數";
                            vm.UseItemPhoto = new CodeNameVm()
                            {
                                Code = $"{AZURE_PICTURE_BASE_URL}Mascot/times.png",
                                Name = "次數"
                            };
                            break;
                        case (short)ItemTypes.Ball:
                            vm.UseItem = $"{l.PropsName}號球";
                            vm.UseItemPhoto = new CodeNameVm()
                            {
                                Code = $"{AZURE_PICTURE_BASE_URL}Mascot/ball.png",
                                Name = "探吉球"
                            };
                            break;
                        case (short)ItemTypes.Coin:
                            vm.UseItem = "晶幣";
                            vm.UseItemPhoto = new CodeNameVm()
                            {
                                Code = $"{AZURE_PICTURE_BASE_URL}Mascot/coin.png",
                                Name = "晶幣"
                            };
                            break;
                        case (short)ItemTypes.PropStore:
                            vm.UseItem = l.PropsName;
                            vm.UseItemPhoto = new CodeNameVm()
                            {
                                Code = propStoreData.Where(c => c.PropId == l.PropsGuid).Select(c => AZURE_PICTURE_BASE_URL + c.MascotPhoto.ControllerName + "/" + c.PhotoId.Value + c.MascotPhoto.ExtensionName).FirstOrDefault(),
                                Name = l.PropsName
                            };
                            break;
                        default:
                            break;
                    }
                    switch (l.GiftType)
                    {
                        case (short)ItemTypes.Times:
                            vm.PrizeName = "次數";
                            break;
                        case (short)ItemTypes.Coin:
                            vm.PrizeName = "晶幣";
                            break;
                        case (short)ItemTypes.Prize:
                            vm.PrizeGuid = l.PrizeGuid.Value;
                            var prize = prizeData.FirstOrDefault(p => p.GUID == l.PrizeGuid);
                            var virtualPrize = virtualPrizeData.FirstOrDefault(p => p.GUID == l.PrizeGuid);
                            if (prize != null)
                            {
                                vm.PrizeName = prize.Name;
                            }
                            else if (virtualPrize != null)
                            {
                                vm.PrizeName = virtualPrize.Name;
                            }
                            break;
                        default:
                            vm.PrizeName = "無";
                            break;
                    }
                    return vm;
                });
            return QueryHelper.ToPageResult(pageData.AsQueryable(), query);
        }

        public Member.Entities.Member GetMemberByAccount(string phone)
        {
            return memberContext.Member.FirstOrDefault(m => m.Account == phone);
        }

        #region 共用

        /// <summary>
        /// 依照給定機率隨機觸發
        /// </summary>
        /// <param name="rate">給定機率</param>
        /// <returns>觸發成功與否</returns>
        private bool isTriggerByRate(int rate)
        {
            Random rdm = new Random();
            var result = rdm.Next(101);
            return result <= rate;
        }

        /// <summary>
        /// 依照資料表InteractReward中設定的機率，由餵食的種類隨機決定得到的獎品
        /// </summary>
        /// <param name="feedItem">餵食種類</param>
        /// <returns>隨機取得的獎品</returns>
        private InteractReward feedbackItemByRewardRate(ItemTypes feedItem)
        {
            var item = memberContext.InteractItem.FirstOrDefault(i => i.ItemType == (int)feedItem);
            var rewards = memberContext.InteractReward.Where(r => r.InteractItemId == item.InteractItemId).OrderByDescending(r => r.RewardRate);
            Random rdm = new Random();
            var number = rdm.Next(101);
            var rateSum = 0;
            InteractReward result = null;
            rewards.ToList().ForEach(r =>
            {
                if (result != null)
                {
                    return;
                }
                if (number > rateSum && number <= (rateSum + r.RewardRate))
                {
                    result = r;
                }
                rateSum += r.RewardRate;
            });
            return result;
        }

        /// <summary>
        /// 依照資料表InteractReward中設定的機率，由餵食的種類隨機決定得到的獎品
        /// </summary>
        /// <param name="item">餵食參數</param>
        /// <param name="interact">獎品獲得率模組</param>
        /// <returns></returns>
        private InteractReward feedbackItemByRewardRate(FeedItem item, Interact interact)
        {
            InteractReward result = null;
            if (interact != null)
            {
                var itemId = memberContext.InteractItem.Where(i => i.ItemType == (int)item.ItemType).Select(x => x.InteractItemId).FirstOrDefault();
                if ((int)item.ItemType == 6)
                {
                    if (item.PropId.HasValue)
                    {
                        itemId = item.PropId.Value;
                    }
                }
                var rewards = interact.InteractReward.Where(x => x.InteractItemId == itemId).OrderByDescending(x => x.RewardRate);
                Random rdm = new Random(GetRandomSeed());
                var number = rdm.Next(1, 100);
                var rateSum = 0;
                rewards.ToList().ForEach(r =>
                {
                    if (result != null)
                    {
                        return;
                    }
                    if (number > rateSum && number <= (rateSum + r.RewardRate))
                    {
                        result = r;
                    }
                    rateSum += r.RewardRate;
                });
            }
            return result;
        }

        private static int GetRandomSeed()
        {
            byte[] bytes = new byte[4];
            System.Security.Cryptography.RNGCryptoServiceProvider rng = new System.Security.Cryptography.RNGCryptoServiceProvider();
            rng.GetBytes(bytes);
            return BitConverter.ToInt32(bytes, 0);
        }

        /// <summary>
        /// 取得餵食吉祥物後的隨機贈品
        /// </summary>
        private GetPrizeFeedbackResult getPrizeFeedback()
        {
            var result = new GetPrizeFeedbackResult();

            if (memberContext.MascotGiftPrize.Where(s => s.IsEnabled && s.IsPublish).Count() == 0)
            {
                result.IsSucess = false;
                result.Message = "沒有設定隨機贈品的機率";
                return result;
            }
            var settings = memberContext.MascotGiftPrize.OrderBy(s => s.GiftRate).Where(s => s.IsEnabled && s.IsPublish).ToList();
            Random rdm = new Random(GetRandomSeed());
            var number = rdm.Next(101);
            var rateSum = 0;
            Prize backupPrize = null;
            VirtualPrize backupVirtualPrize = null;
            var lastRate = settings[settings.Count - 1].GiftRate;
            for (var index = 0; index < settings.Count; index++)
            {
                var prizeGuid = settings[index].PrizeGuid;
                var prize = memberContext.Prize.FirstOrDefault(p => p.GUID == prizeGuid);
                var virtualPrize = memberContext.VirtualPrize.FirstOrDefault(p => p.GUID == prizeGuid);

                if (prize == null && virtualPrize == null)
                {
                    result.IsSucess = false;
                    result.Message = "設定的隨機贈品沒有對應的實體贈品或虛擬贈品";
                    return result;
                }

                if (index < settings.Count - 1)
                {
                    if (prize != null)
                    {
                        if (prize.Inventory <= 0)
                        {
                            // 不是最後一個設定但庫存不足，則將機率加到最後一個設定的機率
                            // 由於前面排序的關係，最後一個設定原本就是機率最高的設定
                            lastRate += settings[index].GiftRate;
                            continue;
                        }
                        else
                        {
                            // 若有庫存且不是最後一個設定，先存成備用贈品
                            backupPrize = prize;
                        }
                    }
                    else if (virtualPrize != null)
                    {
                        if (virtualPrize.Inventory <= 0)
                        {
                            settings[settings.Count - 1].GiftRate += settings[index].GiftRate;
                            continue;
                        }
                        else
                        {
                            backupVirtualPrize = virtualPrize;
                        }
                    }
                }

                if ((number > rateSum && number <= (index == settings.Count - 1 ? (rateSum + lastRate) : (rateSum + settings[index].GiftRate))) &&
                    ((prize != null && prize.Inventory > 0) || (virtualPrize != null && virtualPrize.Inventory > 0)))
                {
                    // 抽到隨機贈品
                    result.IsSucess = true;
                    result.PrizeGuid = prizeGuid;
                    if (prize != null)
                    {
                        prize.Inventory -= 1;
                        result.PrizeName = prize.Name;
                        result.PrizeDescription = prize.Description;
                        result.IsPrizeVirtual = false;
                        result.PrizeId = prize.Id;
                        result.PrizeShippingType = prize.ShippingType;
                        if(prize.ShippingType == 1)
                        {
                            result.IsPrizeReservation = memberContext.ReservationPrizeSetting.Any(x => x.PrizeGuid == prize.GUID && x.IsPulish);
                        }
                        var pic = memberContext.Picture.FirstOrDefault(p => p.PrizeId == prize.Id);
                        if (pic != null)
                        {
                            result.PrizePictureUrl = $"{AZURE_PICTURE_BASE_URL}Prize/{pic.FileName}";
                        }
                        return result;
                    }
                    else if (virtualPrize != null)
                    {
                        virtualPrize.Inventory -= 1;
                        result.PrizeName = virtualPrize.Name;
                        result.PrizeDescription = virtualPrize.Description;
                        result.IsPrizeVirtual = true;
                        result.PrizeId = virtualPrize.Id;
                        result.PrizeShippingType = virtualPrize.ShippingType;
                        if (virtualPrize.ShippingType == 1)
                        {
                            result.IsPrizeReservation = memberContext.ReservationPrizeSetting.Any(x => x.PrizeGuid == virtualPrize.GUID && x.IsPulish);
                        }
                        var pic = memberContext.Picture.FirstOrDefault(p => p.PrizeId == virtualPrize.Id);
                        if (pic != null)
                        {
                            result.PrizePictureUrl = $"{AZURE_PICTURE_BASE_URL}Prize/{pic.FileName}";
                        }
                        return result;
                    }
                }
                else
                {
                    // 沒抽到隨機贈品
                    if (index == settings.Count - 1)
                    {
                        // 又已經是最後一個設定
                        // 檢查是否有備用贈品(實體或虛擬)，有則直接取用。
                        if (backupPrize != null || backupVirtualPrize != null)
                        {
                            result.IsSucess = true;
                            
                            if (backupPrize != null)
                            {
                                backupPrize.Inventory -= 1;
                                result.PrizeName = backupPrize.Name;
                                result.PrizeDescription = backupPrize.Description;
                                result.IsPrizeVirtual = false;
                                result.PrizeId = backupPrize.Id;
                                result.PrizeShippingType = backupPrize.ShippingType;
                                result.PrizeGuid = backupPrize.GUID;
                                if (backupPrize.ShippingType == 1)
                                {
                                    result.IsPrizeReservation = memberContext.ReservationPrizeSetting.Any(x => x.PrizeGuid == backupPrize.GUID && x.IsPulish);
                                }
                                var pic = memberContext.Picture.FirstOrDefault(p => p.PrizeId == backupPrize.Id);
                                if (pic != null)
                                {
                                    result.PrizePictureUrl = $"{AZURE_PICTURE_BASE_URL}Prize/{pic.FileName}";
                                }
                                return result;
                            }
                            else if (backupVirtualPrize != null)
                            {
                                backupVirtualPrize.Inventory -= 1;
                                result.PrizeName = backupVirtualPrize.Name;
                                result.PrizeDescription = backupVirtualPrize.Description;
                                result.IsPrizeVirtual = true;
                                result.PrizeId = backupVirtualPrize.Id;
                                result.PrizeShippingType = backupVirtualPrize.ShippingType;
                                result.PrizeGuid = backupVirtualPrize.GUID;
                                if (backupVirtualPrize.ShippingType == 1)
                                {
                                    result.IsPrizeReservation = memberContext.ReservationPrizeSetting.Any(x => x.PrizeGuid == backupVirtualPrize.GUID && x.IsPulish);
                                }
                                var pic = memberContext.Picture.FirstOrDefault(p => p.PrizeId == backupVirtualPrize.Id);
                                if (pic != null)
                                {
                                    result.PrizePictureUrl = $"{AZURE_PICTURE_BASE_URL}Prize/{pic.FileName}";
                                }
                                return result;
                            }
                        }
                        else
                        {
                            // 沒抽到隨機贈品也沒可用的備用贈品
                            result.IsSucess = false;
                            result.Message = "沒有可分配的隨機贈品";
                            return result;
                        }
                    }
                }
                rateSum += settings[index].GiftRate;
            }
            return result;
        }

        /// <summary>
        /// 檢查目前使用者是否擁有餵食內容的足夠額度，若足夠則順便予以扣除
        /// </summary>
        /// <param name="itemType">餵食種類</param>
        /// <param name="memberId">目前使用者</param>
        /// <param name="message">執行訊息</param>
        /// <param name="ballNumber">餵食進擊球食的球號</param>
        /// <returns>是否執行成功</returns>
        private bool checkThenUpdatePacket(ItemTypes itemType, long memberId, Guid? propId
            , out string message, int? ballNumber = null)
        {
            switch (itemType)
            {
                // 檢查擁有進擊球
                case ItemTypes.Ball:
                    if (!ballNumber.HasValue)
                    {
                        message = "餵食進擊球未提供球號";
                        return false;
                    }
                    var balls = memberContext.BallPocket.FirstOrDefault(
                        b => b.MemberId == memberId && b.Ball.BallNumber == ballNumber.Value && b.Amount > 0);
                    if (balls == null)
                    {
                        message = "目前使用者尚未擁有此進擊球號";
                        return false;
                    }
                    if (balls.Amount <= 0)
                    {
                        message = "目前使用者擁有此進擊球號的數量不足";
                        return false;
                    }
                    else
                    {
                        // 扣除球數
                        balls.Amount -= 1;
                    }
                    break;
                // 檢查擁有晶幣
                case ItemTypes.Coin:
                    var coinPacket = memberContext.MemberPocket.FirstOrDefault(
                        p => p.MemberId == memberId && p.CurrencyId == 3);
                    if (coinPacket == null)
                    {
                        message = "目前使用者沒有晶幣額度的紀錄";
                        return false;
                    }
                    if (coinPacket.Amount <= 0)
                    {
                        message = "目前使用者的晶幣額度不足";
                        return false;
                    }
                    else
                    {
                        // 扣除擁有晶幣
                        coinPacket.Amount -= 1;
                    }
                    break;
                case ItemTypes.Times:
                    int[] intArray = new int[] { 1, 2, 4 };
                    var timesPacketArray = memberContext.MemberPocket.Where(x => intArray.Contains(x.CurrencyId) && x.MemberId == memberId).ToList();
                    if (timesPacketArray.FirstOrDefault() == null)
                    {
                        message = "目前使用者沒有次數額度的紀錄";
                        return false;
                    }

                    if (timesPacketArray.Where(x => x.Amount > 0).FirstOrDefault() != null)
                    {
                        var pointData = timesPacketArray.OrderBy(x => x.CurrencyId).Where(x => x.Amount > 0).FirstOrDefault();
                        if (pointData != null)
                        {
                            pointData.Amount -= 1;
                            pointData.Member.MemberMarkDetail.DepositRecordRemind = true;
                        }
                    }
                    else
                    {
                        message = "目前使用者的次數額度不足";
                        return false;
                    }
                    break;
                case ItemTypes.PropStore:
                    // 餵食商城道具
                    var memberPropStore = memberContext.MemberPropStore.Where(x => x.PropId == propId && x.MemberId == memberId && x.Amount > 0).FirstOrDefault();
                    if (memberPropStore != null)
                    {
                        memberPropStore.Amount -= 1;
                    }
                    else
                    {
                        message = "找不到商城道具";
                        return false;
                    }
                    break;
                default:
                    break;
            }
            message = string.Empty;
            return true;
        }

        /// <summary>
        /// 將取得的獎品收入背包或贈品紀錄中
        /// </summary>
        private Guid acceptReward(long memberId, InteractReward reward, GetPrizeFeedbackResult prizeBack = null)
        {
            Guid newguid = Guid.NewGuid();
            switch ((ItemTypes)reward.InteractGift.GiftType)
            {
                case ItemTypes.Coin:
                    var existedCoinPacket = memberContext.MemberPocket.FirstOrDefault(p =>
                    p.MemberId == memberId && p.CurrencyId == 3);
                    if (existedCoinPacket != null)
                    {
                        existedCoinPacket.Amount += reward.RewardAmount;
                        existedCoinPacket.UpdateDateTime = DateTime.UtcNow.ToTaipeiTime();
                    }
                    else
                    {
                        memberContext.MemberPocket.Add(new MemberPocket
                        {
                            Amount = reward.RewardAmount,
                            MemberId = memberId,
                            CurrencyId = 3,
                            CreateDateTime = DateTime.UtcNow.ToTaipeiTime(),
                            UpdateDateTime = DateTime.UtcNow.ToTaipeiTime()
                        });
                    }
                    break;
                case ItemTypes.Times:
                    var existedTimesPacket = memberContext.MemberPocket.FirstOrDefault(p =>
                    p.MemberId == memberId && p.CurrencyId == 2);
                    if (existedTimesPacket != null)
                    {
                        existedTimesPacket.Amount += reward.RewardAmount;
                        existedTimesPacket.UpdateDateTime = DateTime.UtcNow.ToTaipeiTime();
                    }
                    else
                    {
                        memberContext.MemberPocket.Add(new MemberPocket
                        {
                            Amount = reward.RewardAmount,
                            MemberId = memberId,
                            CurrencyId = 2,
                            CreateDateTime = DateTime.UtcNow.ToTaipeiTime(),
                            UpdateDateTime = DateTime.UtcNow.ToTaipeiTime()
                        });
                    }
                    existedTimesPacket.Member.MemberMarkDetail.DepositRecordRemind = true;
                    break;
                case ItemTypes.Prize:
                    if (prizeBack == null)
                        return newguid;
                    var account = memberContext.Member.FirstOrDefault(m => m.MemberId == memberId).Account;
                    memberContext.Member.FirstOrDefault(m => m.MemberId == memberId).MemberMarkDetail.PrizeBagRemind = true;
                    if (prizeBack.IsPrizeVirtual)
                    {
                        var record = memberContext.VirtualExchangeRecord.Add(new VirtualExchangeRecord
                        {
                            Account = account,
                            CreateDateTime = DateTime.UtcNow.ToTaipeiTime(),
                            Memo = "養成遊戲贈品",
                            PrizeId = prizeBack.PrizeId,
                            UpdateDateTime = DateTime.UtcNow.ToTaipeiTime(),
                            Status = 0,
                            Type = 0,
                            GUID = newguid
                        });

                        record.VirtualExchangeRecordDetail = new VirtualExchangeRecordDetail
                        {
                            Status = (int)ExchangeStatusTypeCode.Prepareing,
                            Type = prizeBack.PrizeShippingType,
                        };
                    }
                    else
                    {
                        memberContext.ExchangeRecord.Add(new ExchangeRecord
                        {
                            Account = account,
                            CreateDateTime = DateTime.UtcNow.ToTaipeiTime(),
                            Memo = "養成遊戲贈品",
                            PrizeId = prizeBack.PrizeId,
                            PrizeName = prizeBack.PrizeName,
                            Status = (int)ExchangeStatusTypeCode.Prepareing,
                            GUID = newguid,
                            Type = prizeBack.PrizeShippingType,
                        });
                    }
                    break;
                case ItemTypes.None:
                    break;
                default:
                    break;
            }
            return newguid;
        }

        private char[] ControllerRandomExtract(Random rand, IQueryable<InteractItem> data)
        {
            List<char> result = new List<char>();
            if (rand != null)
            {
                Dictionary<char, int> dict = new Dictionary<char, int>(data.Count());
                foreach (var item in data)
                {

                }

                //for(int i = data.Count() - 1; i >= 0; i--)
                //{
                //    dict.Add(data[i],rand.Next(100) * data[i].)
                //}
            }
            return result.ToArray();
        }

        #endregion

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

                memberContext.Dispose();
                memberContext = null;
                // TODO: 釋放非受控資源 (非受控物件) 並覆寫下方的完成項。
                // TODO: 將大型欄位設為 null。

                disposedValue = true;
            }
        }

        // TODO: 僅當上方的 Dispose(bool disposing) 具有會釋放非受控資源的程式碼時，才覆寫完成項。
        ~MascotServant()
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
