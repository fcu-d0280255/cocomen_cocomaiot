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
    /// Summary description for MemberServantCancelDepositTaskSuccessTest
    /// </summary>
    [TestClass]
    public class MemberServantCancelDepositTaskSuccessTest
    {
        // Use TestInitialize to run code before running each test 
        [TestInitialize()]
        public void mytestinitialize()
        {
            ProfileServant.Create(TestDepositPrepareData.memberTestPhone);

            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                Client client = TestDepositPrepareData.GetTestClientData();
                entity.Client.Add(client);

                DepositTask depositTask = TestDepositPrepareData.GetDepositTask();
                entity.DepositTask.Add(depositTask);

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


        [TestMethod]
        public void Test_Delete_Memeber_Request_Exchange_Deposit_With_Money()
        {
            DepositDelViewModel vm = GetDepositDelViewModel();

            MemberServant servant = new MemberServant();

            var result = servant.DepositDel(vm);
        }

        private static DepositDelViewModel GetDepositDelViewModel()
        {
            DepositDelViewModel vm = new DepositDelViewModel();
            vm.TaskId = TestDepositPrepareData.testTaskId;

            return vm;
        }
    }
}
