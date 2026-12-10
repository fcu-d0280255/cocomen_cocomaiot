using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Models;
using Binodata.IoT.Library.Utility;
using System.Collections.Generic;
using Binodata.ClawDevice.Management.Business;

namespace DeviceManagementBusiness.Integration.Test.CoreBusiness.LocationBusiness
{
    [TestClass]
    public class LocationServantGetLocationListTest
    {
        [TestMethod]
        public void Test_Get_Location_List()
        {
            LocationServant servant = new LocationServant();

            Optional<List<IndexViewModel>> result = servant.Index();

            Assert.AreEqual(true, result);
        }
    }
}
