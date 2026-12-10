using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.Member.Entities;
using ClawAppBusiness.Integration.Test.PreparedData;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.ClientBusiness
{
    /// <summary>
    /// Summary description for ClientServantSystemPointIsZeroTest
    /// </summary>
    [TestClass]
    public class ClientServantSystemPointIsZeroTest
    {
        // Use TestInitialize to run code before running each test 
        [TestInitialize()]
        public void MyTestInitialize()
        {
            ProfileServant.Create(TestDepositPrepareData.memberTestPhone);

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
            clientPoecket.CurrencyId = 1;  //系統贈點
            clientPoecket.Amount = 0;

            client.ClientPocket.Add(clientPoecket);

            ClientPocket clientPurchasePoecket = TestDepositPrepareData.GetTestClientPurchasePocket();
            clientPurchasePoecket.CurrencyId = 2;  //購買取得
            clientPurchasePoecket.Amount = 20;

            client.ClientPocket.Add(clientPurchasePoecket);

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


        // Use TestCleanup to run code after each test has run
        [TestCleanup()]
        public void MyTestCleanup()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                entity.DepositTask.RemoveRange(entity.DepositTask.Where(d => d.TaskId == TestDepositPrepareData.testTaskId));

                entity.ClientPocket.RemoveRange(entity.ClientPocket.Where(p => p.Client.ClientGUID == TestDepositPrepareData.storeClientGuid));
                entity.Client.RemoveRange(entity.Client.Where(c => c.ClientGUID == TestDepositPrepareData.storeClientGuid));

                entity.Member.RemoveRange(entity.Member.Where(m => m.Account == TestDepositPrepareData.memberTestPhone));
                
                entity.SaveChanges();
            }
        }


        [TestMethod]
        public void Test_Client_System_Point_Is_Zero()
        {
            DepositCheckVIewModel vm = TestDepositPrepareData.GetDepositCheckViewModel();

            ClientServant servant = new ClientServant();

            bool result = servant.CheckSystemPointIsZero(vm, TestDepositPrepareData.GetDepositTask());

            Assert.AreEqual(true, result);
        }



        [TestMethod]
        public void Test_Decrease_Client_Purchase_Deposit()
        {
            DepositCheckVIewModel vm = TestDepositPrepareData.GetDepositCheckViewModel();

            ClientServant servant = new ClientServant();

            var result = servant.DecreaseDeposit(vm);

            Assert.AreEqual(true, result);
        }
    }
}
