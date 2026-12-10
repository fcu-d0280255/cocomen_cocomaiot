using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.Member.Entities;
using ClawAppBusiness.Integration.Test.PreparedData;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using Binodata.IoT.Library.Utility;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.ClientBusiness
{
    [TestClass]
    public class ClientSetTokenTest
    {
        [TestInitialize()]
        public void MyTestInitialize()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                AddClient(entity);
                entity.SaveChanges();

                AddManager(entity);
                entity.SaveChanges();
            }
        }


        private static void AddClient(COCOMA_MEMBER_DBEntities entity)
        {
            Client client = TestDepositPrepareData.GetTestClientData();

            entity.Client.Add(client);
        }

        private static void AddManager(COCOMA_MEMBER_DBEntities entity)
        {
            Manager manager = TestMangerPrepareData.GetTestManagerData();

            entity.Manager.Add(manager);
        }


        // 在執行每一項測試之後，使用 TestCleanup 執行程式碼
        [TestCleanup()]
        public void MyTestCleanup()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                entity.Manager.RemoveRange(entity.Manager.Where(m => m.GUID == TestMangerPrepareData.TestManagerGUID));
                entity.Client.RemoveRange(entity.Client.Where(c => c.ClientGUID == TestDepositPrepareData.storeClientGuid));

                entity.SaveChanges();
            }
        }
        [TestMethod]
        public void Test_Client_Set_Push_Token_retuen_Success()
        {
            ClientServant servant = new ClientServant();

            Optional<string> result = servant.SetToken(TestMangerPrepareData.testManagerAccount, "1234567890");

            Assert.AreEqual(true, result);

        }
    }
}
