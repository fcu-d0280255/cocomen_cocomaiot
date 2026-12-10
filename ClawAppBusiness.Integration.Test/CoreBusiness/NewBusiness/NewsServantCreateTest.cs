using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness.ViewModels;
using ClawAppBusiness.Integration.Test.PreparedData;
using Cocoma.Member.Entities;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.NewBusiness
{
    /// <summary>
    /// Summary description for NewsServantCreateTest
    /// </summary>
    [TestClass]
    public class NewsServantCreateTest
    {
        #region Additional test attributes
        // Use TestCleanup to run code after each test has run
        [TestCleanup()]
        public void MyTestCleanup()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                entity.News.RemoveRange(entity.News.Where(m => m.Title == TestNewsPrepareData.TestTitle));

                entity.SaveChanges();
            }
        }

        #endregion

        //[TestMethod]
        //public void Test_Create_News()
        //{
        //    NewsCreateViewModel vm = GetNewsCreateViewModel();

        //    NewsServant servant = new NewsServant();

        //    var result = servant.Create(vm);

        //    Assert.AreEqual(true, result);
        //}

        //private NewsCreateViewModel GetNewsCreateViewModel()
        //{
        //    NewsCreateViewModel vm = new NewsCreateViewModel();

        //    vm.Title = TestNewsPrepareData.TestTitle;
        //    vm.Content = TestNewsPrepareData.TestContent;
        //    vm.Url = TestNewsPrepareData.TestUrl;
        //    vm.Creator = TestNewsPrepareData.TestCreator;
        //    vm.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();
        //    vm.Updator = TestNewsPrepareData.TestCreator;

        //    return vm;
        //}
    }
}
