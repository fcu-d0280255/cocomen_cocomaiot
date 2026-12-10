using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using ClawAppBusiness.Integration.Test.PreparedData;
using Cocoma.Member.Entities;
using System.Linq;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.MemberBusiness
{
    /// <summary>
    /// Summary description for MemberSetTokenTest
    /// </summary>
    [TestClass]
    public class MemberDataTest
    {

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>

        #region Additional test attributes
        [TestInitialize()]
        public void MyTestInitialize()
        {
            ProfileServant.Create(TestDepositPrepareData.memberTestPhone);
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

        #endregion

        [TestMethod]
        public void Test_Member_Set_Token_return_Success()
        {
            MemberServant servant = new MemberServant();

            Optional<string> result = servant.SetToken(TestDepositPrepareData.memberTestPhone, "1234567890");

            Assert.AreEqual(true, result);

        }


        [TestMethod]
        public void Test_Get_Member_Coin_return_Success()
        {
            MemberServant servant = new MemberServant();

            Optional<MemberCoinPocketViewModel> result = servant.GetMemberPocketCoin(TestDepositPrepareData.memberTestPhone);

            Assert.AreEqual(true, result);

        }


        //[TestMethod]
        //public void Test_Member_Coin_Exchange_return_Success()
        //{
        //    MemberServant servant = new MemberServant();

        //    Optional<MemberCoinExchangeViewModel> result = servant.CoinExchange(TestDepositPrepareData.memberTestPhone);

        //    Assert.AreEqual(true, result);

        //}
    }
}
