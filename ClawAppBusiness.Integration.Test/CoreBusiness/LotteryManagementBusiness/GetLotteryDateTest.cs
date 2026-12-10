using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.LotteryManagementBusiness
{
    [TestClass]
    public class GetLotteryDateTest
    {

        [TestMethod]
        public void Test_Sunday_Calculate_Lottery_Date()
        {
            var now = new DateTime(2017, 7, 30);

            LotteryServant servant = new LotteryServant();
            var actual = servant.CalculateLotteryDate(now);
            var expect = new DateTime(2017, 7, 28, 20, 0, 0);

            Assert.AreEqual(expect, actual);
        }


        [TestMethod]
        public void Test_Monday_Calculate_Lottery_Date()
        {
            var now = new DateTime(2017, 7, 31);

            LotteryServant servant = new LotteryServant();
            var actual = servant.CalculateLotteryDate(now);
            var expect = new DateTime(2017, 7, 28, 20, 0, 0);

            Assert.AreEqual(expect, actual);
        }


        [TestMethod]
        public void Test_Tuesday_Before_Lottery_Time_Calculate_Lottery_Date()
        {
            var now = new DateTime(2017, 8, 1, 13, 0, 0, 0);

            LotteryServant servant = new LotteryServant();
            var actual = servant.CalculateLotteryDate(now);
            var expect = new DateTime(2017, 7, 28, 20, 0, 0);

            Assert.AreEqual(expect, actual);
        }

        [TestMethod]
        public void Test_Tuesday_After_Lottery_Time_Calculate_Lottery_Date()
        {
            var now = new DateTime(2017, 8, 1, 21, 0, 0, 0);

            LotteryServant servant = new LotteryServant();
            var actual = servant.CalculateLotteryDate(now);
            var expect = new DateTime(2017, 8, 1, 20, 0, 0);

            Assert.AreEqual(expect, actual);
        }



        [TestMethod]
        public void Test_Wednesday_Calculate_Lottery_Date()
        {
            var now = new DateTime(2017, 8, 2);

            LotteryServant servant = new LotteryServant();
            var actual = servant.CalculateLotteryDate(now);
            var expect = new DateTime(2017, 8, 1, 20, 0, 0);

            Assert.AreEqual(expect, actual);
        }


        [TestMethod]
        public void Test_Thursday_Calculate_Lottery_Date()
        {
            var now = new DateTime(2017, 8, 3);

            LotteryServant servant = new LotteryServant();
            var actual = servant.CalculateLotteryDate(now);
            var expect = new DateTime(2017, 8, 1, 20, 0, 0);

            Assert.AreEqual(expect, actual);
        }

        [TestMethod]
        public void Test_Friday_Before_Lottery_Time_Calculate_Lottery_Date()
        {
            var now = new DateTime(2017, 8, 4, 13, 0, 0, 0);

            LotteryServant servant = new LotteryServant();
            var actual = servant.CalculateLotteryDate(now);
            var expect = new DateTime(2017, 8, 1, 20, 0, 0);

            Assert.AreEqual(expect, actual);
        }


        [TestMethod]
        public void Test_Friday_After_Lottery_Time_Calculate_Lottery_Date()
        {
            var now = new DateTime(2017, 8, 4, 21, 0, 0, 0);

            LotteryServant servant = new LotteryServant();
            var actual = servant.CalculateLotteryDate(now);
            var expect = new DateTime(2017, 8, 4, 20, 0, 0);

            Assert.AreEqual(expect, actual);
        }

        [TestMethod]
        public void Test_Saturday_Calculate_Lottery_Date()
        {
            var now = new DateTime(2017, 8, 5);

            LotteryServant servant = new LotteryServant();
            var actual = servant.CalculateLotteryDate(now);
            var expect = new DateTime(2017, 8, 4, 20, 0, 0);

            Assert.AreEqual(expect, actual);
        }
    }
}
