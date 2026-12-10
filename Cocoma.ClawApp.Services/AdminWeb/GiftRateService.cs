using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cocoma.Member.Entities;
using Cocoma.ClawApp.Business.CoreBusiness.Mascot;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using Cocoma.ClawApp.Business.Common;

namespace Cocoma.ClawApp.Services.AdminWeb
{
    /// <summary>
    /// 獎品獲得率
    /// </summary>
    public class GiftRateService : BaseService<InteractReward>, IGiftRateService
    {
        /// <summary>
        /// service
        /// </summary>
        /// <param name="dbModel">dbmodel</param>
        public GiftRateService(COCOMA_MEMBER_DBEntities dbModel)
            : base(dbModel)
        {

        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="search">search 參數</param>
        /// <returns></returns>
        public PageResult<GiftRateListVm> GetList(SearchVm search)
        {
            var data = DbModel.Interact
                .AsNoTracking()
                .OrderBy(x => x.CreatedDate)
                .Where(x => x.IsEnabled)
                .Select(x => new GiftRateListVm()
                {
                    InteractId = x.InteractId,
                    Name = x.Name,
                    IsPublish = x.IsPublish,
                    CreatedDate = x.CreatedDate
                });

            if (!string.IsNullOrEmpty(search.KeyWord))
            {
                data = data.Where(x => x.Name.Contains(search.KeyWord));
            }

            // sorting
            data = QueryHelper.Sorting(data, search.Sorting, search.SortingDesc);

            // page result
            return QueryHelper.ToPageResult(data, search);
        }

        /// <summary>
        /// Detail-Create用
        /// </summary>
        /// <returns></returns>
        public GiftRateDetailVm GetDetail()
        {
            var data = new GiftRateDetailVm();
            data.IsPublish = true;
            data.CreatedDate = DateTime.UtcNow.ToTaipeiTime();
            data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();

            var propStoreIds = DbModel.PropStore.Where(x => !x.IsEnabled).Select(x => x.PropId).ToList();

            var detailList = DbModel.InteractItem
               .AsNoTracking()
               .OrderBy(x => x.ItemType)
               .Where(x => x.IsEnabled && !propStoreIds.Contains(x.InteractItemId))
               .ToList()
               .Select(x => new GiftRateDetailListVm()
               {                   
                   InteractItemId = x.InteractItemId,
                   ItemName = x.ItemTypeName
               });

            data.DetailList = detailList.ToList();

            return data;
        }

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id">interact編號</param>
        /// <returns></returns>
        public GiftRateDetailVm GetDetail(Guid id)
        {
            var data = new GiftRateDetailVm();

            var interactData = DbModel.Interact.AsNoTracking().Where(x => x.InteractId == id).Select(x => new
            {
                interactId = x.InteractId,
                interactName = x.Name,
                isPublish = x.IsPublish,
                createdBy = x.CreatedBy,
                createdDate = x.CreatedDate,
                updatedBy = x.UpdatedBy,
                updatedDate = x.UpdatedDate,
                interactReward = x.InteractReward
            }).FirstOrDefault();

            if (interactData != null)
            {
                data.InteractId = interactData.interactId;
                data.Name = interactData.interactName;
                data.IsPublish = interactData.isPublish;
                data.CreatedBy = interactData.createdBy;
                data.CreatedDate = interactData.createdDate;
                data.UpdatedBy = interactData.updatedBy;
                data.UpdatedDate = interactData.updatedDate;
            }            

            var propStoreIds = DbModel.PropStore.Where(x => !x.IsEnabled).Select(x => x.PropId).ToList();

            var detailList = DbModel.InteractItem
                .AsNoTracking()
                .OrderBy(x => x.ItemType)
                .Where(x => x.IsEnabled && !propStoreIds.Contains(x.InteractItemId))
                .ToList()
                .Select(x => new GiftRateDetailListVm()
                {                    
                    InteractItemId = x.InteractItemId,
                    ItemName = x.ItemTypeName,
                    InteractDefineRandomPrizeId = x.InteractReward.Where(ir => ir.InteractGift.GiftType == 4 && interactData.interactReward.Where(c => c.InteractDefineId == ir.InteractDefineId).Any()).Select(ir => ir.InteractDefineId).FirstOrDefault(),
                    GetRandomPrizeRate = x.InteractReward.Where(ir => ir.InteractGift.GiftType == 4 && interactData.interactReward.Where(c => c.InteractDefineId == ir.InteractDefineId).Any()).Select(ir => ir.RewardRate).FirstOrDefault(),
                    InteractDefineCoinId = x.InteractReward.Where(ir => ir.InteractGift.GiftType == 3 && interactData.interactReward.Where(c => c.InteractDefineId == ir.InteractDefineId).Any()).Select(ir => ir.InteractDefineId).FirstOrDefault(),
                    GetCoinRate = x.InteractReward.Where(ir => ir.InteractGift.GiftType == 3 && interactData.interactReward.Where(c => c.InteractDefineId == ir.InteractDefineId).Any()).Select(ir => ir.RewardRate).FirstOrDefault(),
                    GetCoinAmount = x.InteractReward.Where(ir => ir.InteractGift.GiftType == 3 && interactData.interactReward.Where(c => c.InteractDefineId == ir.InteractDefineId).Any()).Select(ir => ir.RewardAmount).FirstOrDefault(),
                    InteractDefineTimesId = x.InteractReward.Where(ir => ir.InteractGift.GiftType == 1 && interactData.interactReward.Where(c => c.InteractDefineId == ir.InteractDefineId).Any()).Select(ir => ir.InteractDefineId).FirstOrDefault(),
                    GetTimesRate = x.InteractReward.Where(ir => ir.InteractGift.GiftType == 1 && interactData.interactReward.Where(c => c.InteractDefineId == ir.InteractDefineId).Any()).Select(ir => ir.RewardRate).FirstOrDefault(),
                    GetTimesAmount = x.InteractReward.Where(ir => ir.InteractGift.GiftType == 1 && interactData.interactReward.Where(c => c.InteractDefineId == ir.InteractDefineId).Any()).Select(ir => ir.RewardAmount).FirstOrDefault(),
                    InteractDefineNoneId = x.InteractReward.Where(ir => ir.InteractGift.GiftType == 5 && interactData.interactReward.Where(c => c.InteractDefineId == ir.InteractDefineId).Any()).Select(ir => ir.InteractDefineId).FirstOrDefault(),
                    GetNoneRate = x.InteractReward.Where(ir => ir.InteractGift.GiftType == 5 && interactData.interactReward.Where(c => c.InteractDefineId == ir.InteractDefineId).Any()).Select(ir => ir.RewardRate).FirstOrDefault()
                });

            data.DetailList = detailList.ToList();

            return data;
        }

        /// <summary>
        /// edit save
        /// </summary>
        /// <param name="vms">參數</param>
        /// <param name="userId">user</param>
        /// <returns></returns>
        public Result<string> GetCreateSave(GiftRateDetailVm vms, string userId)
        {
            Result<string> result = new Result<string>(false);

            var data = new Interact();
            data.InteractId = Guid.NewGuid();
            data.Name = vms.Name;
            data.IsEnabled = true;
            data.IsPublish = vms.IsPublish;
            data.CreatedBy = userId;
            data.CreatedDate = DateTime.UtcNow.ToTaipeiTime();
            data.UpdatedBy = userId;
            data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();

            // update InteractReward
            updateInteractReward(data, vms);

            try
            {
                DbModel.Interact.Add(data);
                DbModel.SaveChanges();

                result.Success = true;
                result.Id = data.InteractId.ToString();
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// edit save
        /// </summary>
        /// <param name="vms">參數</param>
        /// <param name="userId">user</param>
        /// <returns></returns>
        public Result<string> GetEditSave(GiftRateDetailVm vms, string userId)
        {
            Result<string> result = new Result<string>(false);

            var data = DbModel.Interact.Include("InteractReward").Where(x => x.InteractId == vms.InteractId).FirstOrDefault();
            data.Name = vms.Name;
            data.IsPublish = vms.IsPublish;
            data.UpdatedBy = userId;
            data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();

            // update InteractReward
            updateInteractReward(data, vms);

            try
            {
                DbModel.SaveChanges();

                result.Success = true;
                result.Id = data.InteractId.ToString();
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
            }
            return result;
        }

        #region 共用

        private static void setResultByReward(InteractReward r, GiftRateDetailListVm result)
        {
            switch ((ItemTypes)r.InteractGift.GiftType)
            {
                case ItemTypes.Coin:
                    result.GetCoinRate = r.RewardRate;
                    result.GetCoinAmount = r.RewardAmount;
                    break;
                case ItemTypes.None:
                    result.GetNoneRate = r.RewardRate;
                    break;
                case ItemTypes.Prize:
                    result.GetRandomPrizeRate = r.RewardRate;
                    break;
                case ItemTypes.Times:
                    result.GetTimesRate = r.RewardRate;
                    result.GetTimesAmount = r.RewardAmount;
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// 檢查吉祥物的雞腿商品有無在獎品項目裡
        /// </summary>
        private void updateInteractItem()
        {
            int[] intArray = new int[] { 1, 2, 3 };
            var itemAllData = DbModel.InteractItem.Where(x => !intArray.Contains(x.ItemType)).ToList();
            var propStoreData = DbModel.PropStore.ToList();

            foreach (var item in itemAllData)
            {
                var productData = propStoreData.Where(x => x.PropId == item.InteractItemId).FirstOrDefault();
                if (productData != null)
                {
                    item.ItemTypeName = productData.Name;
                    item.IsEnabled = productData.IsEnabled && productData.IsPublish;
                }
            }

            // 新增
            var itemData = new List<InteractItem>();
            foreach (var item in propStoreData.Where(x => x.IsEnabled && !itemAllData.Where(c => c.InteractItemId == x.PropId).Any()))
            {
                itemData.Add(new InteractItem()
                {
                    InteractItemId = item.PropId,
                    ItemType = 6,
                    ItemTypeName = item.Name,
                    IsEnabled = true
                });
            }
            DbModel.InteractItem.AddRange(itemData);
            DbModel.SaveChanges();
        }

        /// <summary>
        /// updateInteractReward
        /// </summary>
        /// <param name="data">interact</param>
        /// <param name="vms">view model</param>
        private void updateInteractReward(Interact data, GiftRateDetailVm vms)
        {
            var defineIds = new List<InteractReward>();

            var rewardData = DbModel.InteractReward.ToList();
            var gArray = new Guid?[] { new Guid("00000000-0000-0000-0000-000000000000"), null };

            foreach (var item in vms.DetailList.Where(x =>
                !gArray.Contains(x.InteractDefineCoinId)
             || !gArray.Contains(x.InteractDefineNoneId)
             || !gArray.Contains(x.InteractDefineRandomPrizeId)
             || !gArray.Contains(x.InteractDefineTimesId)))
            {
                // 獎品為次數
                var times = rewardData.Where(x => x.InteractDefineId == item.InteractDefineTimesId).FirstOrDefault();
                if (times != null)
                {
                    times.RewardRate = item.GetTimesRate;
                    times.RewardAmount = item.GetTimesAmount;

                    defineIds.Add(times);
                }

                // 獎品為晶幣
                var coin = rewardData.Where(x => x.InteractDefineId == item.InteractDefineCoinId).FirstOrDefault();
                if (coin != null)
                {
                    coin.RewardRate = item.GetCoinRate;
                    coin.RewardAmount = item.GetCoinAmount;

                    defineIds.Add(coin);
                }

                // 獎品為隨機贈品
                var randomPrize = rewardData.Where(x => x.InteractDefineId == item.InteractDefineRandomPrizeId).FirstOrDefault();
                if (randomPrize != null)
                {
                    randomPrize.RewardRate = item.GetRandomPrizeRate;

                    defineIds.Add(randomPrize);
                }

                // 獎品為無
                var none = rewardData.Where(x => x.InteractDefineId == item.InteractDefineNoneId).FirstOrDefault();
                if (none != null)
                {
                    none.RewardRate = item.GetNoneRate;

                    defineIds.Add(none);
                }
            }

            var giftData = DbModel.InteractGift.OrderBy(x => x.GiftType).ToList();
            foreach (var item in vms.DetailList.Where(x =>
                gArray.Contains(x.InteractDefineCoinId)
             || gArray.Contains(x.InteractDefineNoneId)
             || gArray.Contains(x.InteractDefineRandomPrizeId)
             || gArray.Contains(x.InteractDefineTimesId)))
            {
                foreach (var gift in giftData)
                {
                    var newData = new InteractReward();
                    newData.InteractDefineId = Guid.NewGuid();
                    newData.InteractItemId = item.InteractItemId;
                    newData.InteractGiftId = gift.InteractGiftId;
                    switch (gift.GiftType)
                    {
                        case 1:
                            // 次數
                            newData.RewardRate = item.GetTimesRate;
                            newData.RewardAmount = item.GetTimesAmount;
                            break;
                        case 3:
                            // 晶幣
                            newData.RewardRate = item.GetCoinRate;
                            newData.RewardAmount = item.GetCoinAmount;
                            break;
                        case 4:
                            // 隨機贈品
                            newData.RewardRate = item.GetRandomPrizeRate;
                            break;
                        case 5:
                            // 無
                            newData.RewardRate = item.GetNoneRate;
                            break;
                    }
                    defineIds.Add(newData);
                }
            }

            data.InteractReward = defineIds;
        }

        #endregion
    }
}
