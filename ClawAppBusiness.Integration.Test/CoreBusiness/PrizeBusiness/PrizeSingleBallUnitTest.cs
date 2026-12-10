using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.Member.Entities;
using ClawAppBusiness.Integration.Test.PreparedData;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using System.Collections.Generic;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.Model;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.PrizeBusiness
{
    [TestClass]
    public class PrizeSingleBallUnitTest
    {
        [TestInitialize()]
        public void PrizeTestInitialize()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                Ball ball = TestPrizeSingleBallPrepareData.GetTestBall();
                Ball dbBall = entity.Ball.Add(ball);

                PrizeRule prizeRule = TestPrizeSingleBallPrepareData.GetTestBallPrizeRule();
                PrizeRule dbPrizeRule = entity.PrizeRule.Add(prizeRule);

                Prize prize = TestPrizeSingleBallPrepareData.GetTestBallPrize(dbPrizeRule.PrizeRuleId);
                entity.Prize.Add(prize);

                entity.SaveChanges();
            }
        }
        
        [TestCleanup()]
        public void MyTestCleanup()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                entity.Prize.RemoveRange(entity.Prize.Where(m => m.GUID == TestPrizeSingleBallPrepareData.testPrizeGuid));
                entity.PrizeRule.RemoveRange(entity.PrizeRule.Where(m => m.Condition == TestPrizeSingleBallPrepareData.ballNumber.ToString()));
                entity.Ball.RemoveRange(entity.Ball.Where(m => m.GUID == TestPrizeSingleBallPrepareData.testBallGuid));

                entity.SaveChanges();
            }
        }

        [TestMethod]
        public void Test_Prize_Get_Index_BallRuleType()
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                int ballType = (int)PrizeRuleTypeCode.SingleBall;

                List<IndexViewModel> result = servant.Index(ballType).Value;

                int ruleType = result.FirstOrDefault().PrizeRuleType;

                Assert.AreEqual(ballType, ruleType);
            }
        }

        [TestMethod]
        public void Test_Prize_Get_RuleList_RuleType_Is_BallRuleType()

        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                int ballType = (int)PrizeRuleTypeCode.SingleBall;

                List<PrizeResultModel> result = servant.GetRuleList(ballType).Value;

                PrizeResultModel ruleType = result.Find(x => x.ConditionValue == TestPrizeSingleBallPrepareData.ballNumber.ToString());

                Assert.AreNotEqual(null, ruleType);
            }
        }

        [TestMethod]
        public void Test_Prize_GetEditViewModel()
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                EditViewModel result = servant.Edit(TestPrizeSingleBallPrepareData.testPrizeGuid).Value;

                string ballNumber = TestPrizeSingleBallPrepareData.ballNumber.ToString();

                Assert.AreEqual(ballNumber, result.PrizeRuleCondition);
            }
        }
    }
}
