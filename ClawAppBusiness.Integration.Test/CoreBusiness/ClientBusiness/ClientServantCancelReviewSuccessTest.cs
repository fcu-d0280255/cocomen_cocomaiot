using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using Cocoma.Member.Entities;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using Binodata.IoT.Library.Utility;
using ClawAppBusiness.Integration.Test.PreparedData;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.ClientBusiness
{
    /// <summary>
    /// ClientServantCancelReviewSuccessTest 的摘要描述
    /// </summary>
    [TestClass]
    public class ClientServantCancelReviewSuccessTest
    {

        // 在執行每一項測試之前，先使用 TestInitialize 執行程式碼 
        [TestInitialize()]
        public void MyTestInitialize()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                AddClient(entity);
                AdddepositTask(entity);

                entity.SaveChanges();
            }
        }


        private static void AddClient(COCOMA_MEMBER_DBEntities entity)
        {
            Client client = TestDepositPrepareData.GetTestClientData();

            ClientPocket clientPoecket = TestDepositPrepareData.GetTestClientPocket();
            clientPoecket.CurrencyId = 1;
            clientPoecket.Amount = 1000;

            client.ClientPocket.Add(clientPoecket);

            entity.Client.Add(client);

        }

        private static void AdddepositTask(COCOMA_MEMBER_DBEntities entity)
        {
            DepositTask depositTask = TestDepositPrepareData.GetDepositTask();
            depositTask.Income = 100;
            depositTask.Deposit = 10;
            depositTask.TaskId = TestDepositPrepareData.testTaskId;

            entity.DepositTask.Add(depositTask);
        }

        //
        // 在執行每一項測試之後，使用 TestCleanup 執行程式碼
        [TestCleanup()]
        public void MyTestCleanup()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                entity.DepositTask.RemoveRange(entity.DepositTask.Where(d => d.TaskId == TestDepositPrepareData.testTaskId));

                entity.ClientPocket.RemoveRange(entity.ClientPocket.Where(p => p.Client.ClientGUID == TestDepositPrepareData.storeClientGuid));
                entity.Client.RemoveRange(entity.Client.Where(c => c.ClientGUID == TestDepositPrepareData.storeClientGuid));

                entity.SaveChanges();
            }
        }


        //[TestMethod]
        //public void Test_Has_Review_Record_and_Store_Cancel_Record_Expect_Get_Success_is_One()
        //{
        //    DepositCheckVIewModel vm = GetStoreCancelDeposit();

        //    int expected = 1;

        //    ClientServant servant = new ClientServant();

        //    Optional<DepositCheckRespVIewModel> result = servant.ReviewDeposit(vm);

        //    int actual = result.Value.Success; // Succcess is one 

        //    Assert.AreEqual(expected, actual);

        //}

        private static DepositCheckVIewModel GetStoreCancelDeposit()
        {
            DepositCheckVIewModel vm = new DepositCheckVIewModel();
            vm.Check = false;
            vm.TaskId = TestDepositPrepareData.testTaskId;
            return vm;
        }
    }
}
