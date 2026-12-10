using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.Member.Entities;
using ClawAppBusiness.Integration.Test.PreparedData;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness.ViewModels;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.LotteryManagementBusiness
{
    /// <summary>
    /// Summary description for LotteryTest
    /// </summary>
    [TestClass]
    public class LotteryTest
    {
        // Use TestInitialize to run code before running each test 
        [TestInitialize()]
        public void MyTestInitialize()
        {
            ProfileServant.Create(TestDepositPrepareData.memberTestPhone);

            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                AddLottery(entity);
                AddLotteryPocket(entity);
                entity.SaveChanges();
            }
        }
        private static void AddLottery(COCOMA_MEMBER_DBEntities entity)
        {
            LotteryManagement lottery = TestLotteryPrepareData.GetTestLottery();
            entity.LotteryManagement.Add(lottery);

        }

        private static void AddLotteryPocket(COCOMA_MEMBER_DBEntities entity)
        {
            LotteryPocket lotteryPocket = TestLotteryPrepareData.GetTestLotteryPocket();
            entity.LotteryPocket.Add(lotteryPocket);

        }
        // Use TestCleanup to run code after each test has run
        [TestCleanup()]
        public void MyTestCleanup()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                entity.Member.RemoveRange(entity.Member.Where(m => m.Account == TestDepositPrepareData.memberTestPhone));

                entity.LotteryManagement.RemoveRange(entity.LotteryManagement.Where(m => m.GUID == TestLotteryPrepareData.lotteryGUID));

                entity.SaveChanges();
            }
        }

        [TestMethod]
        public void Test_Lottery_List_return_true()
        {
            LotteryServant servant = new LotteryServant();
            var result = servant.List();

            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void Test_Lottery_Api_List_return_true()
        {
            LotteryServant servant = new LotteryServant();
            var result = servant.GetLotteryPrizeList(TestDepositPrepareData.memberTestPhone);

            Assert.AreEqual(true, result);
        }

        //[TestMethod]
        //public void Test_Lottery_Create_ExchangeRecord_return_true()
        //{
        //    LotteryExchangeRecordViewModel vm = new LotteryExchangeRecordViewModel();
        //    vm.LotteryId = TestLotteryPrepareData.GetLotteryPocketId();
        //    vm.PrizeId = Guid.Parse("B010C324-ADC5-4A23-96DB-B2A00455B1B5");

        //    LotteryServant servant = new LotteryServant();
        //    var result = servant.CreateExchangeRecord(vm,TestDepositPrepareData.memberTestPhone);

        //    Assert.AreEqual(true, result);
        //}
    }
}
