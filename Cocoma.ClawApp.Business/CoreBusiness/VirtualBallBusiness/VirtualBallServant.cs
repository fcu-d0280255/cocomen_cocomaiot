using System;
using System.Collections.Generic;
using Cocoma.ClawApp.Business.DBBusiness;
using System.Linq;
using Cocoma.Member.Entities;
using Binodata.IoT.Library.Utility;
using NLog;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualBallBusiness.ViewModel;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualBallBusiness
{
    public class VirtualBallServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<Ball> dataAccess = null;
        private GenericDataAccess<PrizeRule> PrizeRuleDataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;


        public VirtualBallServant()
        {
            InitDataAccess();
        }
        public VirtualBallServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<Ball>(unitofWork);
            PrizeRuleDataAccess = new GenericDataAccess<PrizeRule>(unitofWork);
        }

        public Optional<List<IndexViewModel>> List()
        {
            return logger.TryCatch(() =>
            {
                IQueryable<Ball> query = dataAccess.QueryByCondition(x => true).OrderByDescending(x => x.UpdateDateTime);

                List<IndexViewModel> vm = new List<IndexViewModel>();

                if (query != null)
                {
                    var BallValueSum = GetBallValueSum();
                    vm = AutoMapperInstance.ConvertList<Ball, IndexViewModel>(query, (dbm, vms) =>
                    {
                        vms.TypeName = dbm.TypeId == 1 ? "數量" : "機率";
                        vms.Value = dbm.VirtualValue;
                        vms.Percentage = (dbm.TypeId == 2 && BallValueSum > 0) ? Math.Round((100 * dbm.VirtualValue) / BallValueSum, 2) : 0;
                    }).OrderBy(x => x.BallNumber).ToList();
                }

                return Optional<List<IndexViewModel>>.Ok(vm);
            });
        }

        public Optional<string> CreateSingleBall(CreateQuanBallViewModel vm, int BallNumber)
        {
            return logger.Transaction(() =>
            {
                PrizeRule prize = new PrizeRule();
                prize.RuleTypeId = 1;
                prize.Condition = BallNumber + "";
                PrizeRuleDataAccess.Add(prize);

                var ball = AutoMapperInstance.ConvertModel<CreateQuanBallViewModel, Ball>(vm);
                dataAccess.Add(ball);

                return Optional<string>.Ok("Success Created a QuanBall");
            });
        }

        public Optional<string> Create(CreateProbBallViewModel vm, int BallNumber)
        {
            return logger.Transaction(() =>
            {
                var ball = AutoMapperInstance.ConvertModel<CreateProbBallViewModel, Ball>(vm);
                dataAccess.Add(ball);

                return Optional<string>.Ok("Success Created a ProbBall");
            });
        }

        public Optional<UpdateProbValueViewModel> UpdateProbValue(UpdateProbValueViewModel vm)
        {
            return logger.Transaction(() =>
            {
                var ball = dataAccess.QueryByCondition(x => x.GUID == vm.guid && x.BallPrizeType.Name == BallPrizeTypeName.probability).Single();
                ball.VirtualValue = vm.value;
                ball.UpdateDateTime = DateTime.UtcNow;
                dataAccess.Update(ball);

                return Optional<UpdateProbValueViewModel>.Ok(vm);
            });
        }

        public Optional<UpdateQuanValueViewModel> UpdateQuanValue(UpdateQuanValueViewModel vm)
        {
            return logger.Transaction(() =>
            {
                var ball = dataAccess.QueryByCondition(x => x.GUID == vm.guid && x.BallPrizeType.Name == BallPrizeTypeName.Quantity).Single();
                ball.VirtualValue = vm.value;
                ball.UpdateDateTime = DateTime.UtcNow;
                dataAccess.Update(ball);

                return Optional<UpdateQuanValueViewModel>.Ok(vm);
            });
        }

        public void SetZero(Guid GUID)
        {
            var ball = dataAccess.QueryByCondition(x => x.GUID == GUID).Single();
            ball.VirtualValue = 0;
            dataAccess.Update(ball);
        }

        public static double GetBallValueSum()
        {
            var ProbabilityType = GeneralConstType.GetBallPrizeTypeId(BallPrizeTypeName.probability);
            var sum = BallRecord.FindAll<Ball>().Where(t => t.TypeId == ProbabilityType).Select(v => v.VirtualValue).Sum();
            return sum;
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
