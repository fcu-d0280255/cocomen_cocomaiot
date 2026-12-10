using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.Business.CoreBusiness.BingoManagementBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.BingoManagementBusiness.ViewModels;
using Cocoma.Member.Entities;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.BingoManagementBusiness
{
    /// <summary>
    /// Summary description for BingoSubjectCreateTest
    /// </summary>
    [TestClass]
    public class BingoSubjecteTest
    {
        #region Additional test attributes
      
        // Use TestCleanup to run code after each test has run
        [TestCleanup()]
        public void MyTestCleanup()
        {

        }

        #endregion

        //[TestMethod]
        //public void Test_Create_BingoSubject()
        //{
        //    BingoManagementCreateViewModel vm = CreateViewModel();

        //    BingoManagementServant servant = new BingoManagementServant();

        //    var result = servant.Create(vm);

        //    Assert.AreEqual(true, result);
        //}


        [TestMethod]
        public void Test_Create_BingoSubject()
        {

            BingoManagementServant servant = new BingoManagementServant();

            var result = servant.List();

            Assert.AreEqual(true, result);
        }

        private static BingoManagementCreateViewModel CreateViewModel()
        {
            BingoManagementCreateViewModel vm = new BingoManagementCreateViewModel();

            vm.FirstBallNumber = 111;
            vm.SecondBallNumber = 112;
            vm.ThirdBallNumber = 113;
            vm.FourthBallNumber = 114;
            vm.FifthBallNumber = 115;
            vm.SixthBallNumber = 116;
            vm.SeventhBallNumber = 117;
            vm.EighthBallNumber = 118;
            vm.NinthBallNumber = 119;
            return vm;
        }
    }
}
