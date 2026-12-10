using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using ClawAppBusiness.Integration.Test.PreparedData;
using Cocoma.Member.Entities;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness;
using Binodata.IoT.Library.Utility;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.MemberBusiness
{
    /// <summary>
    /// Summary description for MemberServantAddAddressSuccessTest
    /// </summary>
    [TestClass]
    public class MemberServantAddAddressSuccessTest
    {
        #region Additional test attributes

        // Use TestInitialize to run code before running each test 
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
        public void Test_Add_Member_Address_Return_True()
        {
            MemberCreateAddressViewModel vm = GetMemberCreateAddressViewModel();

            MemberServant servant = new MemberServant();

            Optional<string> result = servant.AddAddress(TestDepositPrepareData.memberTestPhone,vm);

            Assert.AreEqual(true, result);

        }

        private MemberCreateAddressViewModel GetMemberCreateAddressViewModel()
        {
            MemberCreateAddressViewModel vm = new MemberCreateAddressViewModel();
            
            vm.ContactName = TestMemberAddressPrepareData.TestContactName;
            vm.ContactPhone = TestMemberAddressPrepareData.TestContactPhone;
            vm.ContactAddress = TestMemberAddressPrepareData.TestContactAddress;
            vm.PostalCode = TestMemberAddressPrepareData.TestPostalCode;

            return vm;
        }
    }
}
