using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.Member.Entities;
using ClawAppBusiness.Integration.Test.PreparedData;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using Binodata.IoT.Library.Helper;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.ClientBusiness
{
    /// <summary>
    /// Summary description for ClientServantDepositBehaviorTest
    /// </summary>
    [TestClass]
    public class ClientServantDepositBehaviorTest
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
                AddManager(entity);

                entity.SaveChanges();
            }
        }

        private void AddManager(COCOMA_MEMBER_DBEntities entity)
        {
            Manager manager = TestDepositPrepareData.GetTestmanager();
            entity.Manager.Add(manager);
        }

        private static void AddClient(COCOMA_MEMBER_DBEntities entity)
        {
            Client client = TestDepositPrepareData.GetTestClientData();

            ClientPocket clientSystemPoecket = TestDepositPrepareData.GetTestClientPocket();
            clientSystemPoecket.CurrencyId = 1;  //系統贈點
            clientSystemPoecket.Amount = 9000;

            client.ClientPocket.Add(clientSystemPoecket);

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
                entity.Manager.RemoveRange(entity.Manager.Where(c => c.Account == TestDepositPrepareData.testManagerAccount));
                entity.Client.RemoveRange(entity.Client.Where(c => c.ClientGUID == TestDepositPrepareData.storeClientGuid));

                entity.Member.RemoveRange(entity.Member.Where(m => m.Account == TestDepositPrepareData.memberTestPhone));

                entity.SaveChanges();
            }
        }


        /// <summary>
        /// 測試 特約商是否有 交易審核資料
        /// </summary>
        [TestMethod]
        public void Test_Store_Has_Deposit_Review_Record()
        {
            DepositCheckVIewModel vm = new DepositCheckVIewModel();

            vm.Check = true;
            vm.TaskId = TestDepositPrepareData.testTaskId;

            ClientServant servant = new ClientServant();

            bool actual = servant.HasDepositRecord(vm);

            bool expected = true;

            Assert.AreEqual(expected, actual);
        }


        /// <summary>
        /// 測試 特約商有足夠的交換 次數
        /// </summary>
        [TestMethod]
        public void Test_Store_Has_Enough_Amount()
        {
            DepositCheckVIewModel vm = TestDepositPrepareData.GetDepositCheckViewModel();

            ClientServant servant = new ClientServant();

            bool actual = servant.CheckClientAmount(vm);

            bool expected = true;

            Assert.AreEqual(expected, actual);

        }

        ///// <summary>
        ///// 測試 特約商次數是否足夠 足夠則交易成功，不足則交易失敗
        ///// </summary>
        //[TestMethod]
        //public void Test_Store_Has_Enough_Amount_Expect_Return_True()
        //{
        //    DepositCheckVIewModel vm = TestDepositPrepareData.GetDepositCheckViewModel();
        //    DepositCheckRespVIewModel vms = GetDepositCheckRespViewModel();

        //    ClientServant servant = new ClientServant();
 
        //    Optional<DepositCheckRespVIewModel> result = servant.ConfirmDepositIsEnough(vm, vms);

        //    Assert.AreEqual(true, result);
        //}

        ///// <summary>
        ///// 測試 特約商執行審核行為
        ///// </summary>
        //[TestMethod]
        //public void Test_Store_Do_Confirm_Deposite_Expect_Return_True()
        //{
        //    DepositCheckVIewModel vm = TestDepositPrepareData.GetDepositCheckViewModel();

        //    DepositCheckRespVIewModel vms = GetDepositCheckRespViewModel();

        //    ClientServant servant = new ClientServant();

        //    Optional<DepositCheckRespVIewModel> result = servant.DoConfirmDeposit(vm, true,vms);

        //    Assert.AreEqual(true, result);
        //}



        /// <summary>
        /// 測試 特約商執行審核行為
        /// </summary>
        //[TestMethod]
        //public void Test_Store_Update_DepositTask_Expect_Return_True()
        //{
        //    DepositCheckVIewModel vm = TestDepositPrepareData.GetDepositCheckViewModel();

        //    ClientServant servant = new ClientServant();

        //    servant.UpdateDepositTask(vm);

        //    //Assert.AreEqual(true, result);
        //}


        /// <summary>
        /// 測試 DepositTaskLog 是否有新增
        /// </summary>
        [TestMethod]
        public void Test_Store_Insert_DepositTaskLog()
        {
            DepositCheckVIewModel vm = TestDepositPrepareData.GetDepositCheckViewModel();

            ClientServant servant = new ClientServant();

            servant.AddDepositCheckLog(vm);

            //Assert.AreEqual(true, result);s
        }



        /// <summary>
        /// 測試 特約商執行扣次數行為
        /// </summary>
        [TestMethod]
        public void Test_Store_Decrease_Deposite_Expect_Return_True()
        {
            DepositCheckVIewModel vm = TestDepositPrepareData.GetDepositCheckViewModel();

            ClientServant servant = new ClientServant();

            var result = servant.DecreaseDeposit(vm);

            Assert.AreEqual(true, result);
        }



        //[TestMethod]
        //public void Test_Has_Review_Record_and_Store_Has_Enough_Amount()
        //{
        //    DepositCheckVIewModel vm = new DepositCheckVIewModel();
        //    vm.Check = true;
        //    vm.TaskId = TestDepositPrepareData.testTaskId;

        //    ClientServant servant = new ClientServant();

        //    Optional<DepositCheckRespVIewModel> result = servant.ReviewDeposit(vm);

        //    Assert.AreEqual(true, result);
        //}


        private DepositCheckRespVIewModel GetDepositCheckRespViewModel()
        {
            DepositCheckRespVIewModel vms = new DepositCheckRespVIewModel();
            vms.Success = 1;
            vms.UpdateDateTime = DateTimeZoneNow.GetTaipeiDateTime().Regular();

            return vms;
        }


        ///// <summary>
        ///// 取得特約商交易列表
        ///// </summary>
        //[TestMethod]
        //public void Test_Store_Deposit_Record()
        //{
        //    ClientServant servant = new ClientServant();

        //    string account = TestDepositPrepareData.testManagerAccount;

        //    Optional<ClientDepositRecordViewModel> result = servant.GetClientDepoistLog(account);

        //    Assert.AreEqual(true, result);
        //}
    }
}
