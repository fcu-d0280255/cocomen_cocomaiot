using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness;
using Binodata.IoT.Library.Utility;
using ClawAppBusiness.Integration.Test.PreparedData;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using Cocoma.Member.Entities;
using System.Linq;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.MemberBusiness
{
    /// <summary>
    /// Summary description for MemberServantSubmitQRCodeSuccessTest
    /// </summary>
    [TestClass]
    public class MemberServantSubmitQRCodeSuccessTest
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

                entity.DepositTask.RemoveRange(entity.DepositTask.Where(m => m.TaskGUID == TestDepositPrepareData.testDepositTaskGuid));

                entity.SaveChanges();
            }
        }

        //[TestMethod]
        //public void Test_Memeber_Get_Store_QRCode()
        //{
        //    StoreQRCodeViewModel vm = GetStoreQRCodeViewModel();

        //    MemberServant servant = new MemberServant();

        //    Optional<StoreQRCodeRespViewModel> result = servant.GetStoreByQRCodeResult(vm);

        //    Assert.AreEqual(true, result);
        //}


        //private StoreQRCodeViewModel GetStoreQRCodeViewModel()
        //{
        //    StoreQRCodeViewModel vm = new StoreQRCodeViewModel();

        //    vm.StoreQRCode = TestDepositPrepareData.GetClientEncryptedGuidToken();

        //    return vm;

        //}

    }
}

