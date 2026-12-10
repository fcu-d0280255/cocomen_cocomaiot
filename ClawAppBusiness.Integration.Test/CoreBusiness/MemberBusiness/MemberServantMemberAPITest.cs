using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using Cocoma.ClawApp.Business.CoreBusiness.Service;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using Cocoma.Member.Entities;
using Cocoma.ClawApp.Business.ViewModels;
using Cocoma.ClawApp.Business;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using System;
using Cocoma.ClawApp.Business.DBBusiness;
using Binodata.IoT.Library.Helper;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.MemberBusiness
{
    /// <summary>
    /// MemberServantTest 的摘要描述
    /// </summary>
    [TestClass]
    public class MemberServantMemberAPITest
    {
        Guid clientGuid = Guid.Parse("C5AFD594-55C0-4F25-8F1C-E6D24B1A6FF7");
        long clientId = 0;
        // Use TestInitialize to run code before running each test 
        [TestInitialize()]
        public void MyTestInitialize()
        {
            RegisterViewModel vm = new RegisterViewModel()
            {
                Name = "APITest" + DateTimeZoneNow.GetTaipeiDateTime().ToString("YYMMDD"),
                City = "台北市",
                Town = "中正區",
                LocationAddress = "測試路一段100號",
                Longitude = 100,
                Latitude = 23,
                CategoryId = 1,
            };
            clientGuid = vm.ClientGUID;
            CreateClient(vm);
        }
        //
        // Use TestCleanup to run code after each test has run
        [TestCleanup()]
        public void MyTestCleanup()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                entity.Client.RemoveRange(entity.Client.Where(m => m.ClientGUID == clientGuid));
                
                entity.SaveChanges();
            }
        }

        private Client CreateClient(RegisterViewModel vm)
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                Client client = AutoMapperInstance.ConvertModel<RegisterViewModel, Client>(vm);

                client.Account = ClientStaticServant.GenerateClientAccount();
                client.ClientType = GeneralConstType.GetClientTypeCode(ClientTypeName.SpecialStore);
                client.Layer = vm.Layer + 1;
                client.Creator = vm.Name;
                client.CreateDateTime = DateTime.UtcNow;
                client.UpdateDateTime = DateTime.UtcNow;
                client.ClientStatusId = GeneralConstType.GetClientStatusCode(ClientStatusName.On);

                ClientCategory category = entity.ClientCategory.Where(m => m.Id == vm.CategoryId).First();

                client.ClientCategory.Add(category);
                client.ParentClientId = 1;
                entity.Client.Add(client);
                entity.SaveChanges();
                clientId = entity.Client.Where(x => x.ClientGUID == clientGuid).FirstOrDefault().ClientId;
                
                return client;
            }
        }

        [TestMethod]
        public void Test_API_Memeber_Country()
        {
            var addressDic = AddressServant.Index();

            int actual = addressDic.Count();

            Assert.IsTrue(actual > 0, "address dic can not be 0");

        }


        [TestMethod]
        public void Test_API_Memeber_Category()
        {
            ClientServant servant = new ClientServant();
            var result = servant.GetCategoryList();

            int actual = result.Value.Count();

            Assert.IsTrue(actual > 0, "the result value is zero");
        }

        /// <summary>
        /// 若傳0 則全部撈
        /// </summary>
        [TestMethod]
        public void Test_API_Memeber_CooperationSiteList_Given_Category_id_zero_Get_All_Category()
        {
            ClientServant servant = new ClientServant();
            GetCooperationSiteViewModel vm = new GetCooperationSiteViewModel() { CategoryId = 0, City = "", Town = "" };
            var result = servant.GetCooperationSiteList(vm);

            int actual = result.Value.Count();

            Assert.IsTrue(actual > 0, "the result value is zero");
        }

        [TestMethod]
        public void Test_API_Memeber_CooperationSite()
        {
            ClientServant servant = new ClientServant();

            var result = servant.GetClientByClientId(clientId);

            ClientDetailViewModel actual = result.Value;

            Assert.IsNotNull(actual);
        }
    }
}
