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
    /// Summary description for MemberServantCreateDepositTaskSuccessTest
    /// </summary>
    [TestClass]
    public class MemberServantCreateDepositTaskSuccessTest
    {

        // Use TestInitialize to run code before running each test 
        [TestInitialize()]
        public void MyTestInitialize()
        {
            ProfileServant.Create(TestDepositPrepareData.memberTestPhone);

            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                Client client = TestDepositPrepareData.GetTestClientData();
                entity.Client.Add(client);

                entity.SaveChanges();
            }
        }
        //
        // Use TestCleanup to run code after each test has run
        [TestCleanup()]
        public void MyTestCleanup()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                entity.Member.RemoveRange(entity.Member.Where(m => m.Account == TestDepositPrepareData.memberTestPhone));

                entity.Client.RemoveRange(entity.Client.Where(m => m.ClientGUID == TestDepositPrepareData.storeClientGuid));

                entity.DepositTask.RemoveRange(entity.DepositTask.Where(d => d.MemberAccount == TestDepositPrepareData.memberTestPhone));

                entity.SaveChanges();
            }
        }

        /// <summary>
        /// 測試資料是否有新增
        /// </summary>
        [TestMethod]
        public void Test_Memeber_Exchange_Deposit_With_Money_Request_Get_Optional_Obj_True()
        {
            DepositSubViewModel vm = GetDepositViewModel();

            MemberServant servant = new MemberServant();

            var result = servant.DepositSub(TestDepositPrepareData.memberTestPhone, vm);

            Assert.AreEqual(true, result);
        }

        private static DepositSubViewModel GetDepositViewModel()
        {
            DepositSubViewModel vm = new DepositSubViewModel();
            vm.Deposit = 50;
            vm.Income = 1000;
            vm.StoreGuid = TestDepositPrepareData.storeClientGuid;
            return vm;
        }
    }
}
