using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Binodata.Web.Common.Services;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.Security;

namespace WebCommonServices.Integration.Test.Services
{
    /// <summary>
    /// SymmetricEncryption 的摘要描述
    /// </summary>
    [TestClass]
    public class SymmetricEncryptionTest
    {
        private static Guid storeClientGuid = Guid.Parse("13524112-0BE9-4062-B82B-E1935FAB6BCB");

        private static string StoreGuidToString = storeClientGuid.ToString();

        private static string EncryptString = "XG9CFkIJwCl+e1fTDO/zZTHHa99P7UZCLSwVsdJa/3lIa6c52+m2yg==";
       
        #region 其他測試屬性
        //
        // 您可以使用下列其他屬性撰寫測試: 
        //
        // 執行該類別中第一項測試前，使用 ClassInitialize 執行程式碼
        [ClassInitialize()]
        public static void MyClassInitialize(TestContext testContext)
        {

        }

        //// 在類別中的所有測試執行後，使用 ClassCleanup 執行程式碼
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // 在執行每一項測試之前，先使用 TestInitialize 執行程式碼 
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // 在執行每一項測試之後，使用 TestCleanup 執行程式碼
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion



        /// <summary>
        /// 完整測試加密與解密
        /// </summary>
        [TestMethod]
        public void Test_Decrpty_Result_Are_Equal_The_Given_Encrypt_Text()
        {

            SymmetricEncryption servant = new SymmetricEncryption();

            string expected = StoreGuidToString;

            string EncryptText = servant.Encrypt(expected);

            string decryptResult = servant.Decrypt(EncryptText);

            Assert.AreEqual(expected, decryptResult);

        }

    }
}
