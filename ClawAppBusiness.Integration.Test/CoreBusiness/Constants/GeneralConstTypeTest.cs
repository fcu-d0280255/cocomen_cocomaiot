using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Binodata.IoT.Library.Utility;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.Constants
{
    [TestClass]
    public class GeneralConstTypeTest
    {
        [TestMethod]
        public void Test_Exception_Result_Message()
        {
            var resultCode = "405";

            var result = GeneralConstType.GetExceptionResultMessage(resultCode);

            System.Diagnostics.Debug.WriteLine(result);

        }
    }
}
