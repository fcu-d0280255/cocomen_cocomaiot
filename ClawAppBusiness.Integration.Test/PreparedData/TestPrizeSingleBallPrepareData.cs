using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClawAppBusiness.Integration.Test.PreparedData
{
    public class TestPrizeSingleBallPrepareData
    {
        public static Guid testPrizeGuid = Guid.Parse("c297e2c9-0e5f-40b8-8836-6dcc189ec81f");

        public static Guid testBallGuid = Guid.Parse("143485eb-560f-4677-8ee0-331ae8cf9ef1");

        public static int ballNumber = -1;

        public static Ball GetTestBall()
        {
            var QuantityType = GeneralConstType.GetBallPrizeTypeId(BallPrizeTypeName.Quantity);

            Ball ball = new Ball();
            ball.BallNumber = ballNumber;
            ball.GUID = testBallGuid;
            ball.TypeId = QuantityType;
            ball.Value = 0;
            ball.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();
            return ball;
        }

        public static PrizeRule GetTestBallPrizeRule()
        {
            PrizeRule rule = new PrizeRule();
            rule.RuleTypeId = (int)PrizeRuleTypeCode.SingleBall;
            rule.Condition = ballNumber.ToString();
            return rule;
        }

        public static Prize GetTestBallPrize(long ruleId)
        {
            Prize prize = new Prize();
            prize.GUID = testPrizeGuid;
            prize.PrizeRuleId = ruleId;
            prize.Name = "TestPrize";
            prize.Title = "TestTitle";
            prize.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();
            prize.Inventory = 0;
            prize.Publish = false;
            prize.AttributeId = 0;
            return prize;
        }
    }
}
