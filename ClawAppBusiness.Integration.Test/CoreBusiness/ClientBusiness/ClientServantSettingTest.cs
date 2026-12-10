using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using Binodata.IoT.Library.Utility;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.ClientBusiness
{
    /// <summary>
    /// Summary description for ClientServantSettingTest
    /// </summary>
    [TestClass]
    public class ClientServantSettingTest
    {
        public ClientServantSettingTest()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        private TestContext testContextInstance;

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

        #region Additional test attributes
        //
        // You can use the following additional attributes as you write your tests:
        //
        // Use ClassInitialize to run code before running the first test in the class
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // Use ClassCleanup to run code after all tests in a class have run
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // Use TestInitialize to run code before running each test 
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        //[TestMethod]
        //public void Test_Get_Client_Setting_Given_Root_Client_id()
        //{
        //    using (ClientServant servant = new ClientServant())
        //    {
        //        Optional<ClientSettingViewModel> result = servant.GetClientDetail(1);

        //        Assert.IsNotNull(result.Value);
        //    }
        //}
    }
}
