using Binodata.IoT.Library.Helper;
using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClawAppBusiness.Integration.Test.PreparedData
{
    public class TestMangerPrepareData
    {
        public static Guid TestManagerGUID = Guid.Parse("FD6E6815-8D78-42C8-8DE2-BD5BB2D48B1E");
        public static string testManagerAccount = "12345678900000";
        private static string testManagerMail="123@binodata.com";
        private static string testManagerName = "JACINDA";
        private static string testManagerNickName = "JAC";
        private static string testManagerPhone="0900000000";

        /// <summary>
        /// 特約商個人帳號測試資料
        /// </summary>
        /// <returns></returns>
        public static Manager GetTestManagerData()
        {
            Manager manager = new Manager();
            manager.GUID = TestManagerGUID;
            manager.ClientId = TestDepositPrepareData.GetClientId();
            manager.Account = testManagerAccount;
            manager.AccountType = 4;  //特約商手機帳號
            manager.Mail = testManagerMail;
            manager.Name = testManagerName;
            manager.NickName = testManagerNickName;
            manager.CellPhoneNumber = testManagerPhone;
            manager.UpdateDateTime = DateTimeZoneNow.GetTaipeiDateTime();
            manager.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();

            return manager;
        }
    }
}
