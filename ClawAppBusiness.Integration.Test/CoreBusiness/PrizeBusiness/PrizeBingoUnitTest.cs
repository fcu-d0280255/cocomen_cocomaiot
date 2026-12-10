using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.Member.Entities;
using System.Collections.Generic;
using ClawAppBusiness.Integration.Test.PreparedData;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using Binodata.IoT.Library.Utility;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.PrizeBusiness
{
    [TestClass]
    public class PrizeBingoUnitTest
    {
        private IEnumerable<Ball> testBalls = null;
        private IEnumerable<BallPocket> testPockets = null;

        [TestInitialize()]
        public void PrizeTestInitialize()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                List<Ball> balls = TestBingoPrepareData.GetTestBall();
                testBalls = new List<Ball>();
                testBalls = entity.Ball.AddRange(balls);
                entity.SaveChanges();

                Cocoma.Member.Entities.Member member = TestBingoPrepareData.GetTestMember();
                entity.Member.Add(member);

                BingoSubject bingo = TestBingoPrepareData.GetTestBingoSubject();
                entity.BingoSubject.Add(bingo);

                List<long> ballIdList = testBalls.Select(x => x.Id).ToList();
                List<BallPocket> memberPocket = TestBingoPrepareData.GetTestBallPocket(member.MemberId, ballIdList);
                testPockets = new List<BallPocket>();
                testPockets = entity.BallPocket.AddRange(memberPocket);

                entity.SaveChanges();
            }
        }

        [TestCleanup()]
        public void MyTestCleanup()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                entity.BingoSubject.RemoveRange(entity.BingoSubject.Where(m => m.GUID == TestBingoPrepareData.testBingoSubjectGuid));

                entity.BallPocket.RemoveRange(entity.BallPocket.Where(m => m.Member.MemberGuid == TestBingoPrepareData.testMemberGuid));

                foreach (var item in testBalls)
                {
                    entity.Ball.RemoveRange(entity.Ball.Where(m => m.GUID == item.GUID));
                }

                entity.Member.RemoveRange(entity.Member.Where(m => m.MemberGuid == TestBingoPrepareData.testMemberGuid));
                
                entity.SaveChanges();
            }
        }

        [TestMethod]
        public void Test_Prize_Bingo_PrizeBingoServant_GetBingoResult_ResultSelectedBall_IsEqual_Expected()
        {
            int[] selectedBall = { -1, -4, -7 };
            
            string cellphone = TestBingoPrepareData.memberTestPhone;

            PrizeBingoServant servant = new PrizeBingoServant(cellphone);

            Optional<BingoApiViewModel> result = servant.GetBingoResult(selectedBall);
            
            int[] expectedArray = { 1, 0, 0, 1, 0, 0, 1, 0, 0 };

            string actual = string.Join(",", result.Value.Value.SelectBall);
            string expected = string.Join(",", expectedArray);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Test_Prize_Bingo_PrizeBingoServant_GetBingoResult_Result_IsEqual_OneLineBingo()
        {
            int[] selectedBall = { -1, -4, -7 };

            string cellphone = TestBingoPrepareData.memberTestPhone;

            PrizeBingoServant servant = new PrizeBingoServant(cellphone);

            Optional<BingoApiViewModel> result = servant.GetBingoResult(selectedBall);

            int[] expectedArray = { 1, 0, 0, 1, 0, 0, 1, 0, 0 };

            string actual = result.Value.Value.Prize.Where(x => x.IsExchange == true).FirstOrDefault().Title;
            string expected = "1條線";

            Assert.AreEqual(expected, actual);
        }
    }
}
