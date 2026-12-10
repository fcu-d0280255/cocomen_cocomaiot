using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.Business.CoreBusiness.BingoBunsiness;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.BingoBusiness
{
    [TestClass]
    public class BingoFactoryUnitTest
    {
        [TestMethod]
        public void BingoFactory_Generator_IntArray_Count_AreEqual_9()
        {
            string bingo = BingoFactory.Generator();

            string[] dbball = bingo.Split(',');

            int[] ballArray = Array.ConvertAll(dbball, x => Int32.Parse(x));

            Assert.AreEqual(9, ballArray.Length);
        }
    }
}
