using System;
using System.Collections.Generic;
using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness.ViewModel;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.Model;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using System.Transactions;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using System.Linq;
using Cocoma.Member.Entities;
using System.Web.Configuration;
using Binodata.Redis.Utility;
using System.Web.Script.Serialization;
using Binodata.IoT.Library.Utility;
using NLog;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.DataResult;
using Newtonsoft.Json;
using Binodata.IoT.Library.NetWork.Http.Common;
using Binodata.IoT.Library.NetWork.Http;
using Cocoma.ClawApp.Business.CoreBusiness.CommBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.CommServerBusiness.ViewModels;

namespace Cocoma.ClawApp.Business.CoreBusiness.BallBusiness
{
    public class BallServant
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        public static List<IndexViewModel> Index()
        {
            var BallValueSum = GetBallValueSum();

            return BallRecord.FindAll(m => new IndexViewModel
            {
                GUID = m.GUID,
                BallNumber = m.BallNumber,
                TypeName = m.TypeId == 1 ? "數量" : "機率",
                Value = m.Value,
                Percentage = (m.TypeId == 2 && BallValueSum > 0) ? Math.Round((100 * m.Value) / BallValueSum, 2) : 0

            }).OrderBy(x => x.BallNumber).ToList();
        }


        public static double GetBallValueSum()
        {
            var ProbabilityType = GeneralConstType.GetBallPrizeTypeId(BallPrizeTypeName.probability);
            var sum = BallRecord.FindAll<Ball>().Where(t => t.TypeId == ProbabilityType).Select(v => v.Value).Sum();
            return sum;
        }

        public static List<int> ListNumber()
        {
            return BallRecord.FindAll(m => m.BallNumber);
        }


        public static List<ApiIndexViewModel> IndexByNumber()
        {
            var QuantityType = GeneralConstType.GetBallPrizeTypeId(BallPrizeTypeName.Quantity);

            return BallRecord.Find<ApiIndexViewModel>(m => m.TypeId == QuantityType);
        }

        public static List<ApiIndexViewModel> ProbabilityTypeIndex()
        {
            var ProbabilityType = GeneralConstType.GetBallPrizeTypeId(BallPrizeTypeName.probability);

            return BallRecord.Find<ApiIndexViewModel>(m => m.TypeId == ProbabilityType);
        }


        public static bool Any(int BallNumber)
        {
            return BallRecord.Any(m => m.BallNumber == BallNumber);
        }

        public Optional<UpdateProbValueViewModel> UpdateProbValue(UpdateProbValueViewModel vm)
        {
            return logger.Transaction(() =>
            {
                var BallData = BallRecord.First<Ball>(m => m.GUID == vm.guid);
                BallRecord.UpdateFirstEntity(m => m.GUID == vm.guid, entity => entity.Value = vm.value);

                CreateRedisData();

                return Optional<UpdateProbValueViewModel>.Ok(vm);
            });
        }

        public static void CreateSingleBall<T>(T vm, int BallNumber)
        {
            using (TransactionScope trans = new TransactionScope())
            {
                CreateSingleBallData(vm, BallNumber);

                trans.Complete();
            }
        }

        private static void CreateSingleBallData<T>(T vm, int BallNumber)
        {
            PrizeRule prize = new PrizeRule();
            prize.RuleTypeId = 1;
            prize.Condition = BallNumber + "";
            BallRecord.Create(vm);
            PrizeRuleRecord.Create(prize);
            CreateRedisData();
        }


        public static void Create<T>(T vm, int BallNumber)
        {
            using (TransactionScope trans = new TransactionScope())
            {
                CreateBallData(vm);

                trans.Complete();
            }
        }

        private static void CreateBallData<T>(T vm)
        {
            BallRecord.Create(vm);

            CreateRedisData();
        }

        private static void CreateRedisData()
        {
            var AwsRedis = WebConfigurationManager.AppSettings["AwsRedis"];
            RedisConnection redis = new RedisConnection(AwsRedis);

            List<BallRedisViewModel> objects = new List<BallRedisViewModel>();

            var ProbabilityType = GeneralConstType.GetBallPrizeTypeId(BallPrizeTypeName.probability);

            var query = BallRecord.FindAll<Ball>().Where(x => x.TypeId == ProbabilityType);

            foreach (var item in query)
            {
                objects.Add(new BallRedisViewModel { Number = item.BallNumber, Probability = item.Value });
            }

            var jsonSerialiser = new JavaScriptSerializer();
            var json = jsonSerialiser.Serialize(objects);

            redis.Update("ProbTable", json.ToString());
        }

        public static EditViewModel Edit(Guid GUID)
        {
            return BallRecord.First<EditViewModel>(m => m.GUID == GUID);
        }

        public static void Update(UpdateViewModel vm)
        {
            BallRecord.UpdateFirst(m => m.GUID == vm.GUID, vm);
        }

        public static void Update(UpdateNumberViewModel vm)
        {
            var QuantityType = GeneralConstType.GetBallPrizeTypeId(BallPrizeTypeName.Quantity);

            BallRecord.UpdateFirst(m => m.BallNumber == vm.BallNumber && m.TypeId == QuantityType, vm);
        }

        public static void SetZero(Guid GUID)
        {
            var BallData = BallRecord.First<Ball>(m => m.GUID == GUID);
            BallRecord.UpdateFirstEntity(m => m.GUID == GUID, entity => entity.Value = 0);

            CreateRedisData();
            ConnectCommserverSetZeroAPI(new ZeroViewModel() { BallNumber=BallData.BallNumber});
        }

        private static void ConnectCommserverSetZeroAPI(ZeroViewModel vm)
        {
           CommServerServant servant = new CommServerServant();
            var result = servant.SetZero(vm);
        }
    }

    public class BallRedisViewModel
    {
        public int Number { get; set; }
        public int Probability { get; set; }
    }
}
