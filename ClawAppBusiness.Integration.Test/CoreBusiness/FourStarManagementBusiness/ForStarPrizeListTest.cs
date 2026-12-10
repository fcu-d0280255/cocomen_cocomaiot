using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.Business.CoreBusiness.FourStarManagementBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using ClawAppBusiness.Integration.Test.PreparedData;
using Cocoma.Member.Entities;
using System.Linq;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.FourStarManagementBusiness
{
    [TestClass]
    public class ForStarPrizeListTest
    {

        [TestInitialize()]
        public void MyTestInitialize()
        {
            ProfileServant.Create(TestDepositPrepareData.memberTestPhone);

            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                AddBallPocket(entity);
                entity.SaveChanges();
            }
        }
        private static void AddBallPocket(COCOMA_MEMBER_DBEntities entity)
        {
            BallPocket ballpocket_111 = TestBallPocketPrepareData.GetTestBallPocket_111();
            entity.BallPocket.Add(ballpocket_111);

            BallPocket ballpocket_112 = TestBallPocketPrepareData.GetTestBallPocket_112();
            entity.BallPocket.Add(ballpocket_112);
        }

        // Use TestCleanup to run code after each test has run
        [TestCleanup()]
        public void MyTestCleanup()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                entity.Member.RemoveRange(entity.Member.Where(m => m.Account == TestDepositPrepareData.memberTestPhone));

                entity.SaveChanges();
            }
        }

        [TestMethod]
        public void Test_Four_Star_Prize_List()
        {
            FourStarManagementServant servant = new FourStarManagementServant();
            int[] SelectedBall = new int[4] { 112, 113, 114, 115};

            var result = servant.GetFourStarResult(TestDepositPrepareData.memberTestPhone, SelectedBall);
            Assert.AreEqual(true, result);
        }
    }
}
