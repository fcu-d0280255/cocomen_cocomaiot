using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.Helper;
using Binodata.Web.Common.Services;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using Cocoma.ClawApp.Business.Security;
using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClawAppBusiness.Integration.Test.PreparedData
{
    /// <summary>
    /// 測試審核相關邏輯 資料準備
    /// </summary>
    public class TestDepositPrepareData
    {
        public static string storeClientAccount = "20160101001";
        public static Guid storeClientGuid = Guid.Parse("4B963A0C-3956-4E91-80E4-C573732FDCF3");

        public static string testManagerAccount = "MANAGERACCOUNT";
        public static Guid testManagerGuid = Guid.Parse("9462871D-5B86-44EC-A2DB-20BF8F102A38");

        public static string testTaskId = "636315948533157709";
        
        public static string testToken = "G5IaBoE96CvU51c/P40Dh7YDrQZys3jqQqcC7S1M6iLHf18NwQhtan1P2pb/apBt1VpOzzmhE3ow7/Yzl4Ze1GSP2OJfIYmjsAv3pxR0tni5OjEq3aGY3u3EY5GhUy3vOPwLftqQGyXY8lm6NkDxQSHrdTHkW4yVrQ9dy6T1smDMdGOlt/gh8FODwxG8HDT9oWr89o+X1qHl3+LhonzEN12x/ZaXNE/25RKA2dB8ldk0rTOa5ZLRAMvTk7DIQ8118r4fIwmoxZmREmMywHMiCTQwUJaYtPq73Kj6+Z038Zk=";

        public static string memberTestPhone = "0906000986";

        public static Guid testDepositTaskGuid = Guid.Parse("11FE03A4-A6CF-4DB2-A515-F3E072F605C3");


        public static string GetClientEncryptedGuidToken()
        {
            SymmetricEncryption servant = new SymmetricEncryption();

            string result = servant.Encrypt(storeClientGuid.ToString());

            return result;
        }


        /// <summary>
        /// 完整的特約商 測試資料 包含 特約商, 特約商手機帳號, 特約商口袋
        /// </summary>
        /// <returns></returns>
        public static Client GetFullStoreClientData()
        {
            Client client = GetTestClientData();
            ClientPocket clientPoecket = GetTestClientPocket();
            ClientPocket clientPurchasePocket = GetTestClientPurchasePocket();
            Manager manager = GetTestmanager();

            client.ClientPocket.Add(clientPoecket);
            client.Manager.Add(manager);

            return client;
        }

        /// <summary>
        /// 特約商的口袋 測試資料
        /// </summary>
        /// <returns></returns>
        public static ClientPocket GetTestClientPocket()
        {
            ClientPocket clientPoecket = new ClientPocket();
            clientPoecket.CurrencyId = 1;
            clientPoecket.Amount = 1000;
            clientPoecket.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();
            return clientPoecket;
        }

        /// <summary>
        /// 特約商的口袋 測試資料 (購買取得點數)
        /// </summary>
        /// <returns></returns>
        public static ClientPocket GetTestClientPurchasePocket()
        {
            ClientPocket clientPoecket = new ClientPocket();
            clientPoecket.CurrencyId = 2;
            clientPoecket.Amount = 1000;
            clientPoecket.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();

            return clientPoecket;
        }

        /// <summary>
        /// 特約商的手機帳號 測試資料
        /// </summary>
        /// <returns></returns>
        public static Manager GetTestmanager()
        {
            Manager manager = new Manager();
            manager.Account = testManagerAccount;
            manager.GUID = testManagerGuid;
            manager.AccountType = 4;
            return manager;
        }

        /// <summary>
        /// 特約商測試資料
        /// </summary>
        /// <returns></returns>
        public static Client GetTestClientData()
        {
            Client client = new Client();

            client.ClientGUID = storeClientGuid;
            client.Account = "201701010000";
            client.ClientStatusId = 0;
            client.ClientType = 2;
            client.Layer = 1;
            client.ParentClientId = 1;
            client.Name = "SystemTest_Store_Client";
            client.Creator = "SystemTest";
            client.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();
            client.City = "Taipei";
            client.Town = "中山區";
            client.LocationAddress = "中山北路二段";
            client.Longitude = 121.11;
            client.Latitude = 23.11;
            client.Telephone = "0222223333";
            return client;
        }


        public static ClientCategory GetClientCategory() {

            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                var category = entity.ClientCategory.Where(x => x.Name == "娛樂").Single();

                return category;
            }
        }

        /// <summary>
        /// 特約商的提交次數測試資料
        /// </summary>
        /// <returns></returns>
        public static DepositTask GetDepositTask()
        {
            DepositTask depositTask = new DepositTask();

            depositTask.TaskId = testTaskId;
            depositTask.TaskGUID = testDepositTaskGuid;
            depositTask.MemberAccount = memberTestPhone;
            depositTask.StoreGUID = storeClientGuid;
            depositTask.StatusId = 0;
            depositTask.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();
            depositTask.UpdateDateTime = DateTimeZoneNow.GetTaipeiDateTime();
            depositTask.Income = 100;
            depositTask.Deposit = 10;
            depositTask.Updator = testManagerAccount;

            return depositTask;
        }

        /// <summary>
        /// 特約商確認提交次數
        /// </summary>
        /// <returns></returns>
        public static DepositCheckVIewModel GetDepositCheckViewModel()
        {
            DepositCheckVIewModel vm = new DepositCheckVIewModel();

            vm.Check = true;
            vm.TaskId = testTaskId;

            return vm;
        }

        public static long GetMemberId()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                var member = entity.Member.Where(x => x.Account == memberTestPhone).Single();

                return member.MemberId;
            }
        }


        public static long GetClientId()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                var client = entity.Client.Where(x => x.ClientGUID == storeClientGuid).Single();

                return client.ClientId;
            }
        }
    }
}
