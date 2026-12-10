using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.Business.CoreBusiness.CoinBusiness;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.PrizeBusiness
{
    [TestClass]
    public class CoinPrizeListUnitTest
    {
        [TestMethod]
        public void Test_Coin_Prize_List_Test()
        {
            CoinServant servant = new CoinServant();
            var result = servant.GetPrizeResult();
            Assert.AreEqual(true, result);
        }
    }
}
