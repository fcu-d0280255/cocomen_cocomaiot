using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.ClientBusiness
{
    [TestClass]
    public class ClientServantGetMemberAccount
    {
        [TestMethod]
        public void Test_Get_Phone_Last_Three_Number()
        {
            string phone = "0925309203";

            ClientServant servant = new ClientServant();
            var result = servant.GetPhoneLastThreeNum(phone);

            Assert.AreEqual("******9203", result);
        }

        [TestMethod]
        public void Test_Get_Phone_Last_Three_Number_with_dash()
        {
            string phone = "0925-309-203";

            ClientServant servant = new ClientServant();
            var result = servant.GetPhoneLastThreeNum(phone);

            Assert.AreEqual("******9203", result);
        }
    }
}
