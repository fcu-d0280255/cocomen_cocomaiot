using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using ClawAppBusiness.Integration.Test.PreparedData;
using Cocoma.Member.Entities;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel;
using Binodata.IoT.Library.Helper;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.ExchangeRecordBusiness
{
    /// <summary>
    /// Summary description for CreateShippingDataTest
    /// </summary>
    [TestClass]
    public class CreateShippingDataTest
    {
        #region Additional test attributes

        // Use TestInitialize to run code before running each test 
        [TestInitialize()]
        public void MyTestInitialize()
        {
            ProfileServant.Create(TestExchangeRecordPrepareData.TestMemberAccount);

            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                PrizeRule prizeRule = TestExchangeRecordPrepareData.GetTestPrizeRule();
                entity.PrizeRule.Add(prizeRule);
                entity.SaveChanges();

                Prize prize = TestExchangeRecordPrepareData.GetTestPrize();
                entity.Prize.Add(prize);
                entity.SaveChanges();

                ExchangeRecord exchangeRecord = TestExchangeRecordPrepareData.GetTestExchangeRecord();
                entity.ExchangeRecord.Add(exchangeRecord);
                entity.SaveChanges();
            }
        }

        // Use TestCleanup to run code after each test has run
        [TestCleanup()]
        public void MyTestCleanup()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                entity.Shipping.RemoveRange(entity.Shipping.Where(m => m.ShippingName == "TEST_Shipping_Name"));
                entity.ExchangeRecord.RemoveRange(entity.ExchangeRecord.Where(m => m.GUID == TestExchangeRecordPrepareData.TestExangeRecordGuid));
                entity.Prize.RemoveRange(entity.Prize.Where(m => m.GUID == TestExchangeRecordPrepareData.TestPrizeGuid));
                entity.PrizeRule.RemoveRange(entity.PrizeRule.Where(m => m.Condition == TestExchangeRecordPrepareData.TestCondition));
                entity.Member.RemoveRange(entity.Member.Where(m => m.Account == TestExchangeRecordPrepareData.TestMemberAccount));

                entity.SaveChanges();
            }
        }

        #endregion

        [TestMethod]
        public void Test_Create_Shipping_Data_Return_Success()
        {
            ExchangeRecordServant servant = new ExchangeRecordServant();

            ExchangeShippingDataViewModel vm = GetExchangeRecordViewModel();

            var result = servant.CreateShippingData(vm);

            Assert.AreEqual(true, result);
        }

        private static ExchangeShippingDataViewModel GetExchangeRecordViewModel()
        {
            ExchangeShippingDataViewModel vm = new ExchangeShippingDataViewModel();
            vm.ShippingName = "TEST_Shipping_Name";
            vm.ShippingContactPhone = "0977777777";
            vm.ShippingWebSite = "www.google.com";
            vm.ShippingNo = "95270000000";
            vm.ShippingTime = DateTimeZoneNow.GetTaipeiDateTime();
            vm.GUID = TestExchangeRecordPrepareData.TestExangeRecordGuid;
            return vm;
        }
    }
}
