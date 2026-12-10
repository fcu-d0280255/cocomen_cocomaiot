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
    public class TestBingoPrepareData
    {
        public static string memberTestPhone = "0999999999";

        public static Guid testMemberGuid = Guid.Parse("143485eb-560f-4677-8ee0-331ae8cf9ef1");

        public static Guid testBingoSubjectGuid = Guid.Parse("b2b83520-5f52-424a-b1d2-e5f35ddfdf39");

        public static List<int> testBalls = new List<int> { -1,-4,-7};

        public static List<Guid> testBallGuids = new List<Guid> { Guid.Parse("e6b6560d-b792-4947-b399-f72ab0a69f27"),
                                                                    Guid.Parse("e50c4ffa-e4fd-4ee5-b826-7f4490f2f00a"),
                                                                    Guid.Parse("3e72e26c-205f-49a5-be92-ea4ed72aafab")};
        
        public static Member GetTestMember()
        {
            Cocoma.Member.Entities.Member member = new Cocoma.Member.Entities.Member();
            member.Account = memberTestPhone;
            member.MemberGuid = testMemberGuid;
            member.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();
            
            return member;
        }

        public static BingoSubject GetTestBingoSubject()
        {
            BingoSubject bingo = new BingoSubject();
            bingo.Value = "-1,2,3,-4,5,6,-7,8,9";
            bingo.GUID = testBingoSubjectGuid;
            bingo.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();
            bingo.Active = true;

            return bingo;
        }

        public static List<Ball> GetTestBall()
        {
            List<Ball> balls = new List<Ball>();
            var QuantityType = GeneralConstType.GetBallPrizeTypeId(BallPrizeTypeName.Quantity);

            for (int i = 0; i < 3; i++)
            {
                balls.Add(new Ball {
                    BallNumber = testBalls[i],
                    GUID = testBallGuids[i],
                    TypeId = QuantityType,
                    Value = 0,
                    CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime()
                });
            }
            return balls;
        }

        public static List<BallPocket> GetTestBallPocket(long memberId, List<long> balls)
        {
            List<BallPocket> pockets = new List<BallPocket>();
            foreach (var item in balls)
            {
                pockets.Add(new BallPocket {
                    MemberId = memberId,
                    Ball_Id = item,
                    Amount = 1,
                    CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime()
                });
            }

            return pockets;
        }
    }
}
