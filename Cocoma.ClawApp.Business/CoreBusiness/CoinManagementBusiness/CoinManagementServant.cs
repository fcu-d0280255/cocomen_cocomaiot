using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.CoinManagementBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.CoinManagementBusiness
{
    public class CoinManagementServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<CoinWeightValue> dataAccess = null;
        private GenericDataAccess<Prize> PrizedataAccess = null;
        private GenericDataAccess<VirtualPrize> VirtualPrizedataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        private static string timeZone = null;

        public CoinManagementServant()
        {
            InitDataAccess();
        }
        public CoinManagementServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<CoinWeightValue>(unitofWork);
            PrizedataAccess = new GenericDataAccess<Prize>(unitofWork);
            VirtualPrizedataAccess = new GenericDataAccess<VirtualPrize>(unitofWork);
        }

        public Optional<List<CoinListViewModel>> List()
        {
            return logger.TryCatch(() =>
            {
                IQueryable<CoinWeightValue> query = dataAccess.QueryByCondition(x => true).OrderBy(x => x.PrizeId);

                List<CoinListViewModel> vm = new List<CoinListViewModel>();

                double coinValueSum = query.Select(x => x.Value).Sum();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<CoinWeightValue, CoinListViewModel>(query, (dbm, vms) =>
                    {
                        vms.Id = dbm.Id;
                        vms.PrizeInfo = GetPrizeInfo(dbm.AttributeId,dbm.PrizeId);
                        vms.Value = dbm.Value;
                        vms.IsBig = GetIsBig(dbm.AttributeId, dbm.PrizeId);
                        vms.Percentage = Math.Round((100 * vms.Value) / coinValueSum, 2);
                        vms.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.UpdateDateTime.Value, timeZone);
                    });
                }

                return Optional<List<CoinListViewModel>>.Ok(vm);
            });
        }

        public string GetPrizeInfo(int attributeId, int prizeId)
        {
            string result=null;

            if (attributeId==(int)PrizeAttributeName.Entity)
            {
               var prize =  PrizedataAccess.QueryByCondition(x => x.Id == prizeId).SingleOrDefault();
                if (prize != null)
                {
                    result = prize.PrizeAttribute.AttributeName + " ： " + prize.Title + " - " + prize.Name;
                }
            }

            if (attributeId == (int)PrizeAttributeName.Virtual)
            {
                var prize = VirtualPrizedataAccess.QueryByCondition(x => x.Id == prizeId).SingleOrDefault();
                if (prize!=null)
                {
                    result = prize.PrizeAttribute.AttributeName + " ： " + prize.Title + " - " + prize.Name + " ( " +  prize.CreateDateTime.ToString("yyyy/MM/dd") + " - " + prize.DueDateTime.Value.ToString("yyyy/MM/dd") + " ) ";
                }
            }

            return result;
        }

        public bool GetIsBig(int attributeId, int prizeId)
        {
            bool result = false;

            if (attributeId == (int)PrizeAttributeName.Entity)
            {
                var prize = PrizedataAccess.QueryByCondition(x => x.Id == prizeId).SingleOrDefault();
                if (prize != null)
                {
                    result = prize.IsBig;
                }
            }
            if (attributeId == (int)PrizeAttributeName.Virtual)
            {
                var prize = VirtualPrizedataAccess.QueryByCondition(x => x.Id == prizeId).SingleOrDefault();
                if (prize != null)
                {
                    result = prize.IsBig;
                }
            }

            return result;
        }

        public Optional<string> UpdateProbValue(UpdateCoinProbValueViewModel vm)
        {
            return logger.Transaction(() =>
            {
                CoinWeightValue coin = dataAccess.QueryByCondition(x => x.Id == vm.id).Single();
                coin.Value = vm.value;
                coin.UpdateDateTime = DateTime.UtcNow;
                dataAccess.Update(coin);

                return Optional<string>.Ok("success");
            });
        }

        public Optional<UpdateViewModel> InitCoinPrize(int id)
        {
            return logger.TryCatch(() =>
            {
                UpdateViewModel vm = new UpdateViewModel();
                vm.Id = id;
                return InitCoinPrize(vm);
            });
        }

        public Optional<UpdateViewModel> InitCoinPrize(UpdateViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                vm.CoinPrizeList = GetCoinPrizeListData();
                return Optional<UpdateViewModel>.Ok(vm);
            });
        }

        private List<SelectListItem> GetCoinPrizeListData()
        {
            var prizeRule = (int)PrizeRuleTypeCode.Coin;

            var prizeList = PrizedataAccess.QueryByCondition(x => x.PrizeRule.PrizeRuleType.PrizeRuleTypeId == prizeRule && x.Publish == true).ToList();
            var virtualPrizeList = VirtualPrizedataAccess.QueryByCondition(x => x.PrizeRule.PrizeRuleType.PrizeRuleTypeId == prizeRule && x.Publish == true).ToList();

            List<SelectListItem> initSelectList = new List<SelectListItem>();

            initSelectList.AddRange(prizeList.Select(l => new SelectListItem()
            {
                Value = l.PrizeAttribute.AttributeId + ","+ l.Id.ToString(),
                Text = " ( " + l.PrizeAttribute.AttributeName + " ) " + l.Title + " - " + l.Name
            }));

            initSelectList.AddRange(virtualPrizeList.Select(l => new SelectListItem()
            {
                Value = l.PrizeAttribute.AttributeId + "," + l.Id.ToString(),
                Text = " ( " + l.PrizeAttribute.AttributeName + " ) " + l.Title + " - " + l.Name
            }));

            return initSelectList;
        }


        public Optional<UpdateViewModel> Update(UpdateViewModel vm)
        {
            return logger.Transaction(() =>
            {
                String[] substrings = (vm.PrizeInfo).Split(',');
                CoinWeightValue CoinWeightValue = dataAccess.QueryByCondition(x => x.Id == vm.Id).Single();
                CoinWeightValue.PrizeId = int.Parse(substrings[1]);
                CoinWeightValue.Value = vm.Value;
                CoinWeightValue.AttributeId = int.Parse(substrings[0]);
                CoinWeightValue.UpdateDateTime = DateTime.UtcNow;
                dataAccess.Update(CoinWeightValue);

                return Optional<UpdateViewModel>.Ok(vm);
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

    public class RandomHelper
    {
        /// <summary>
        /// 算法：
        /// 1.每個廣告項權重+1命名為w，防止為0情況。
        /// 2.計算出總權重n。
        /// 3.每個廣告項權重w加上從0到(n-1)的一個隨機數（即總權重以內的隨機數），得到新的權重排序值s。
        /// 4.根據得到新的權重排序值s進行排序，取前面s最大幾個。
        /// </summary>
        /// <param name="list">原始列表</param>
        /// <param name="count">隨機抽取條數</param>
        /// <returns></returns>
        public static List<T> GetRandomList<T>(List<T> list, int count) where T : RandomObject
        {
            if (list == null || list.Count <= count || count <= 0)
            {
                return list;
            }
            //計算權重總和
            int totalWeights = 0;
            for (int i = 0; i < list.Count; i++)
            {
                totalWeights += list[i].Weight + 1;  //權重+1，防止為0情況。
            }
            //隨機賦值權重
            Random ran = new Random(GetRandomSeed());  //GetRandomSeed()隨機種子，防止快速頻繁調用導致隨機一樣的問題
            List<KeyValuePair<int, int>> wlist = new List<KeyValuePair<int, int>>();    //第一個int為list下標索引、第一個int為權重排序值
            for (int i = 0; i < list.Count; i++)
            {
                int w = (list[i].Weight + 1) + ran.Next(0, totalWeights);   // （權重+1） + 從0到（總權重-1）的隨機數
                wlist.Add(new KeyValuePair<int, int>(i, w));
            }
            //排序
            wlist.Sort(
              delegate (KeyValuePair<int, int> kvp1, KeyValuePair<int, int> kvp2)
              {
                  return kvp2.Value - kvp1.Value;
              });
            //根據實際情況取排在最前面的幾個
            List<T> newList = new List<T>();
            for (int i = 0; i < count; i++)
            {
                T entiy = list[wlist[i].Key];
                newList.Add(entiy);
            }
            //隨機法則
            return newList;
        }

        public static T GetRandomObject<T>(List<T> list) where T : RandomObject
        {
            if (list == null )
            {
                return null;
            }

            T result = null;

            //計算權重總和
            int totalWeights = 0;
            for (int i = 0; i < list.Count; i++)
            {
                totalWeights += list[i].Weight;
            }

            Random rdm = new Random(GetRandomSeed());
            var number = rdm.Next(1, totalWeights);
            var rateSum = 0;
            list.ForEach(r =>
            {
                if (result != null)
                {
                    return;
                }
                if (number > rateSum && number <= (rateSum + r.Weight))
                {
                    result = r;
                }
                rateSum += r.Weight;
            });

            return result;
        }

        /// <summary>
        /// 隨機種子值
        /// </summary>
        /// <returns></returns>
        private static int GetRandomSeed()
        {
            byte[] bytes = new byte[4];
            System.Security.Cryptography.RNGCryptoServiceProvider rng = new System.Security.Cryptography.RNGCryptoServiceProvider();
            rng.GetBytes(bytes);
            return BitConverter.ToInt32(bytes, 0);
        }

    }

    /// <summary>
    /// 權重對象
    /// </summary>
    public class RandomObject
    {
        /// <summary>
        /// 權重
        /// </summary>
        public int Weight { set; get; }
    }
}
