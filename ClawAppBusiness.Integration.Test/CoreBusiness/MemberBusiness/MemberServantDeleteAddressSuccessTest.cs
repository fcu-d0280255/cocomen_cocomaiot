using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.Member.Entities;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using ClawAppBusiness.Integration.Test.PreparedData;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness;
using Binodata.IoT.Library.Utility;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.MemberBusiness
{
    /// <summary>
    /// Summary description for MemberServantDeleteAddressSuccessTest
    /// </summary>
    [TestClass]
    public class MemberServantDeleteAddressSuccessTest
    {
        public MemberServantDeleteAddressSuccessTest()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        #region Additional test attributes
        // Use TestInitialize to run code before running each test 
        [TestInitialize()]
        public void MyTestInitialize()
        {
            ProfileServant.Create(TestDepositPrepareData.memberTestPhone);

            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                AddMemberAddress(entity);

                entity.SaveChanges();
            }
        }

        private void AddMemberAddress(COCOMA_MEMBER_DBEntities entity)
        {
            MemberAddress memberAddress = TestMemberAddressPrepareData.GetMemberCreateAddress();

            entity.MemberAddress.Add(memberAddress);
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
        public void Test_Delete_Member_Address_Return_True()
        {
            MemberDeleteAddressViewModel vm = new MemberDeleteAddressViewModel();

            vm.id = TestMemberAddressPrepareData.GetMemberAddressId();

            MemberServant servant = new MemberServant();

            Optional<string> result = servant.DelAddress(TestDepositPrepareData.memberTestPhone, vm.id);

            Assert.AreEqual(true, result);
        }
    }
}
