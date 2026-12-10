using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.Member.Entities;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using Binodata.IoT.Library.Utility;
using ClawAppBusiness.Integration.Test.PreparedData;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.ClientBusiness
{
    /// <summary>
    /// ClientServantReviewFailBehaviorTest 的摘要描述
    /// </summary>
    [TestClass]
    public class ClientServantReviewFailBehaviorTest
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
            clientPoecket.Amount = 5;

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
        //public void Test_Has_Review_Record_and_Store_Not_Enough_Amount_Expect_Get_Success_is_Zero()
        //{
        //    DepositCheckVIewModel vm = new DepositCheckVIewModel();
        //    vm.Check = true;
        //    vm.TaskId = TestDepositPrepareData.testTaskId;

        //    int expected = 0;
        //    int expectedErrorCode = 403;
        //    string expectedErrorMessage = "特約商次數不足,交易確認失敗";

        //    ClientServant servant = new ClientServant();

        //    Optional<DepositCheckRespVIewModel> result = servant.ReviewDeposit(vm);

        //    int actual = result.Value.Success; // Succcess is zero
        //    int acutalErrorCode = result.ErrorCode;
        //    string actualErrorMessage = result.ErrorMessage;

        //    Assert.AreEqual(expected, actual);
        //    Assert.AreEqual(expectedErrorCode, acutalErrorCode);
        //    Assert.AreEqual(expectedErrorMessage, actualErrorMessage);
        //}
    }
}
