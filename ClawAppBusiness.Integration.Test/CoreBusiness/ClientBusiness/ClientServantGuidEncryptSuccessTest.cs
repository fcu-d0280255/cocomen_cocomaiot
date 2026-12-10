using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.Member.Entities;
using ClawAppBusiness.Integration.Test.PreparedData;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using Binodata.IoT.Library.Utility;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.ClientBusiness
{
    /// <summary>
    /// Summary description for ClientServantGuidEncryptSuccessTest
    /// </summary>
    [TestClass]
    public class ClientServantGuidEncryptSuccessTest
    {
        // Use TestInitialize to run code before running each test 
        [TestInitialize()]
        public void MyTestInitialize()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                AddClient(entity);
                entity.SaveChanges();
            }
        }
        private static void AddClient(COCOMA_MEMBER_DBEntities entity)
        {
            Client client = TestDepositPrepareData.GetFullStoreClientData();
            entity.Client.Add(client);
        }
        // Use TestCleanup to run code after each test has run
        [TestCleanup()]
        public void MyTestCleanup()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                entity.Manager.RemoveRange(entity.Manager.Where(c => c.Account == TestDepositPrepareData.testManagerAccount));
                entity.Client.RemoveRange(entity.Client.Where(c => c.ClientGUID == TestDepositPrepareData.storeClientGuid));
                entity.SaveChanges();
            }
        }

        /// <summary>
        /// 測試特約商GUID 加密
        /// </summary>
        [TestMethod]
        public void Test_Store_Get_Client_GUID_Encrpt()
        {
            ClientServant servant = new ClientServant();

            string account = TestDepositPrepareData.testManagerAccount;

            Optional<string> result = servant.GetEncodedStoreGuid(account);

            Assert.AreEqual(true, result);
        }
    }
}
