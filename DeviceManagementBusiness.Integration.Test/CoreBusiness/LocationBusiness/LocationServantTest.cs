using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Binodata.IoT.Cocoma.Entities.EF;

namespace DeviceManagementBusiness.Integration.Test.CoreBusiness.LocationBusiness
{
    /// <summary>
    /// LocationServantTest 的摘要說明
    /// </summary>
    [TestClass]
    public class LocationServantTest
    {


        // 在執行每一項測試之前，先使用 TestInitialize 執行程式碼 
        [TestInitialize()]
        public void MyTestInitialize()
        {
            using (BINODATA_IOT_COCOMAEntities entity = new BINODATA_IOT_COCOMAEntities())
            {

                entity.SaveChanges();
            }
        }
        
        // 在執行每一項測試之後，使用 TestCleanup 執行程式碼
        [TestCleanup()]
        public void MyTestCleanup()
        {
        }


        [TestMethod]
        public void TestMethod1()
        {
            //
            // TODO:  在此加入測試邏輯
            //
        }
    }
}
