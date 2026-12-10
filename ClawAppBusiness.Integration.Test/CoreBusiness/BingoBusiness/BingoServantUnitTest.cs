using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.Business.CoreBusiness.BingoBunsiness;
using Binodata.IoT.Library.Utility;
using Cocoma.Member.Entities;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.BingoBunsiness.Model;
using ClawAppBusiness.Integration.Test.PreparedData;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.BingoBusiness
{
    [TestClass]
    public class BingoServantUnitTest
    {
        public static Guid testCreateBingoGuid = Guid.Parse("b2b83520-5f52-424a-b1d2-e5f35ddfdf39");

        [TestInitialize()]
        public void BingoTestInitialize()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                BingoSubject bingo = TestBingoPrepareData.GetTestBingoSubject();
                entity.BingoSubject.Add(bingo);
                entity.SaveChanges();
            }
        }


        [TestCleanup()]
        public void MyTestCleanup()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                entity.BingoSubject.RemoveRange(entity.BingoSubject.Where(m => m.GUID == TestBingoPrepareData.testBingoSubjectGuid));
                entity.BingoSubject.RemoveRange(entity.BingoSubject.Where(m => m.GUID == testCreateBingoGuid));
                entity.SaveChanges();
            }
        }

        //[TestMethod]
        //public void BingoServant_TrailBingo_Line_Result()
        //{
        //    BingoServant servant = new BingoServant();

        //    int[] userBall = { -1, -4, 5, -7, 9 };

        //    Optional<BingoModel> result = servant.TrailBingo(userBall);

        //    Assert.AreEqual(2, result.Value.BingoResult);
        //}

        [TestMethod]
        public void BingoServant_Create()
        {
            BingoServant servant = new BingoServant();

            Optional<string> result = servant.Create(testCreateBingoGuid);

            Assert.AreEqual(0, result.ErrorCode);
        }

        
    }
}
