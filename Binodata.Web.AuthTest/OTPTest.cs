using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Binodata.Web.Auth.ActiveRecord;
using System.Configuration;
using Binodata.Web.Auth.Services;
using Binodata.Web.Auth.Models;

namespace Binodata.Web.AuthTest.OTP
{
    /// <summary>
    ///   確定App.config在
    /// </summary>
    [TestClass]
    public class AppConfigTest
    {
        [TestMethod]
        public void TestAppConfig()
        {
            var value = ConfigurationManager.AppSettings["TestValue"];
            Assert.IsFalse(String.IsNullOrEmpty(value), "No App.Config found.");
        }
    }

    /// <summary>
    ///  確定測試資料庫在
    /// </summary>
    [TestClass]
    public class DbConnect
    {
        [TestMethod]
        public void TestDbConnect()
        {
            OTPVerifyRecordT.Delete(m => true);
        }
    }

    [TestClass]
    public class OTPQuota
    {
        [TestInitialize]
        public  void SetUp()
        {
            OTPVerifyRecordT.Delete(m => true);
        }

        [TestMethod]
        public void TestTableExist()
        {
            Assert.IsTrue( OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.Ticks), "資料庫創建OTP#失敗");
            Assert.IsTrue( OTPVerifyRecord.Single(m => m.EigenValue == "sean@binodata.com"), "資料庫創建OTP#失敗");
        }

        /// <summary>
        /// 一天不得超過十次,顯示實現
        /// </summary>
        [TestMethod]
        public void TestOneDayLimit()
        {
            for(int times=1; times<=10; ++times)
                Assert.IsTrue(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.Ticks), "資料庫創建OTP" + times );
            Assert.IsFalse(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.Ticks));

            OTPVerifyRecordT.DeleteFirst(m => m.EigenValue == "sean@binodata.com");
            Assert.IsTrue(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.Ticks), "資料庫創建OTP");
        }

        /// <summary>
        /// 一天不得超過十次,三角法(混雜昨天+1)
        /// </summary>
        [TestMethod]
        public void TestOneDayLimit2()
        {
            for (int times = 1; times <= 9; ++times)
                Assert.IsTrue(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.Ticks), "資料庫創建OTP" + times);
            Assert.IsTrue(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.AddDays(-1.01).Ticks), "資料庫創建OTP");

            Assert.IsTrue(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.Ticks), "資料庫創建OTP");
            Assert.IsFalse(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.Ticks));
        }

        /// <summary>
        /// 一天不得超過十次,三角法(混雜昨天+2)
        /// </summary>
        [TestMethod]
        public void TestOneDayLimit3()
        {
            for (int times = 1; times <= 8; ++times)
                Assert.IsTrue(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.Ticks), "資料庫創建OTP" + times);
            Assert.IsTrue(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.AddDays(-1.01).Ticks), "資料庫創建OTP");
            Assert.IsTrue(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.AddDays(-1.01).Ticks), "資料庫創建OTP");

            Assert.IsTrue(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.Ticks), "資料庫創建OTP");
            Assert.IsTrue(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.Ticks), "資料庫創建OTP");
            Assert.IsFalse(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.Ticks));
        }

        /// <summary>
        /// 一天不得超過十次,三角法(混雜昨天+9)
        /// </summary>
        [TestMethod]
        public void TestOneDayLimit4()
        {
            for (int times = 1; times <= 9; ++times)
                Assert.IsTrue(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.AddDays(-1.01).Ticks), "資料庫創建OTP" + times);

            for (int times = 1; times <= 10; ++times)
                Assert.IsTrue(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.Ticks), "資料庫創建OTP");

            Assert.IsFalse(OTPHistoryService.Create("sean@binodata.com", DateTime.UtcNow.Ticks));
        }

    }

    [TestClass]
    public class OTPUseNewest
    {
        private static long oldTime = DateTime.UtcNow.AddSeconds(1).Ticks;
        private static long oldTime2 = DateTime.UtcNow.AddSeconds(2).Ticks;
        private static long newTime = DateTime.UtcNow.AddSeconds(3).Ticks;
        
        private static string email = "sean@binodata.com";

        [TestInitialize]
        public void SetUp()
        {
            OTPVerifyRecordT.Delete(m => true);

            OTPHistoryService.Create(email, oldTime);
            OTPHistoryService.Create(email, newTime);
            OTPHistoryService.Create(email, oldTime2);
        }

        /// <summary>
        ///  最新的OTP才有效,顯式實現
        /// </summary>
        [TestMethod]
        public void TestUseNewOTP()
        {
            var newOTP = OTPVerifyRecordT.Single<OTPVerify>(m => m.CreatedTime == newTime).ActiveCode;
            Assert.IsTrue( OTPHistoryService.Confirm(email, newOTP) );
        }

        /// <summary>
        ///  最新的OTP才有效,三角法
        /// </summary>
        [TestMethod]
        public void TestUseOldOTP()
        {
            var oldOTP = OTPVerifyRecordT.Single<OTPVerify>(m => m.CreatedTime == oldTime).ActiveCode;
            Assert.IsFalse(OTPHistoryService.Confirm(email, oldOTP));
        }

        /// <summary>
        ///  最新的OTP才有效,三角法2
        /// </summary>
        [TestMethod]
        public void TestUseOldOTP2()
        {
            var oldOTP = OTPVerifyRecordT.Single<OTPVerify>(m => m.CreatedTime == oldTime2).ActiveCode;
            Assert.IsFalse(OTPHistoryService.Confirm(email, oldOTP));
        }
    }

    /// <summary>
    /// 二組不同email測試,各自有各自的otp群,三角法
    /// </summary>
    [TestClass]
    public class OTPUseNewest2
    {
        private static long oldTime = DateTime.UtcNow.AddSeconds(1).Ticks;
        private static long newTime = DateTime.UtcNow.AddSeconds(2).Ticks;
        private static string email = "sean@binodata.com";

        private static long oldTime2 = DateTime.UtcNow.AddSeconds(3).Ticks;
        private static long newTime2 = DateTime.UtcNow.AddSeconds(4).Ticks;
        private static string email2 = "gaussian1998@gmail.com";

        [TestInitialize]
        public void SetUp()
        {
            OTPVerifyRecordT.Delete(m => true);

            OTPHistoryService.Create(email, oldTime);
            OTPHistoryService.Create(email, newTime);

            OTPHistoryService.Create(email2, oldTime2);
            OTPHistoryService.Create(email2, newTime2);
        }


        [TestMethod]
        public void TestUseNewOTP()
        {
            var newOTP = OTPVerifyRecordT.Single<OTPVerify>(m => m.CreatedTime == newTime).ActiveCode;
            Assert.IsTrue(OTPHistoryService.Confirm(email, newOTP));
        }

        [TestMethod]
        public void TestUseNewOTP2()
        {
            var newOTP = OTPVerifyRecordT.Single<OTPVerify>(m => m.CreatedTime == newTime2).ActiveCode;
            Assert.IsTrue(OTPHistoryService.Confirm(email2, newOTP));
        }

        [TestMethod]
        public void TestUseOldOTP()
        {
            var oldOTP = OTPVerifyRecordT.Single<OTPVerify>(m => m.CreatedTime == oldTime).ActiveCode;
            Assert.IsFalse(OTPHistoryService.Confirm(email, oldOTP));
        }

        [TestMethod]
        public void TestUseOldOTP2()
        {
            var oldOTP = OTPVerifyRecordT.Single<OTPVerify>(m => m.CreatedTime == oldTime2).ActiveCode;
            Assert.IsFalse(OTPHistoryService.Confirm(email2, oldOTP));
        }
    }

    /// <summary>
    /// OTP十分鐘內有效
    /// </summary>
    [TestClass]
    public class OTPTimeout
    {
        private static long t0 = DateTime.UtcNow.Ticks;
        private static long t2 = DateTime.UtcNow.AddMinutes(2).Ticks;
        private static long t11 = DateTime.UtcNow.AddMinutes(-11).Ticks;


        private static string email = "sean@binodata.com";

        [TestInitialize]
        public void SetUp()
        {
            OTPVerifyRecordT.Delete(m => true);
        }

        /// <summary>
        /// 未過期,顯式實現
        /// </summary>
        [TestMethod]
        public void Test01()
        {
            OTPHistoryService.Create(email, t0);
            var otp = OTPVerifyRecordT.Single<OTPVerify>(m => m.EigenValue == email).ActiveCode;

            Assert.IsTrue( OTPHistoryService.Confirm(email,otp) );
        }

        /// <summary>
        /// 未過期,三角法
        /// </summary>
        [TestMethod]
        public void Test02()
        {
            OTPHistoryService.Create(email, t2);
            var otp = OTPVerifyRecordT.Single<OTPVerify>(m => m.EigenValue == email).ActiveCode;

            Assert.IsTrue(OTPHistoryService.Confirm(email, otp));
        }

        /// <summary>
        /// 過期,三角法
        /// </summary>
        [TestMethod]
        public void Test03()
        {
            OTPHistoryService.Create(email, t11);
            var otp = OTPVerifyRecordT.Single<OTPVerify>(m => m.EigenValue == email).ActiveCode;

            Assert.IsFalse(OTPHistoryService.Confirm(email, otp), ((t11- DateTime.UtcNow.Ticks) / 10000000).ToString() );
        }
    }


    /// <summary>
    /// OTP不能輸入錯誤太多次
    /// </summary>
    [TestClass]
    public class OTPEmailErrorLimit
    {
        private static long t0 = DateTime.UtcNow.AddSeconds(1).Ticks;
        private static long t1 = DateTime.UtcNow.AddSeconds(2).Ticks;
        private static string email = "sean@binodata.com";

        private string errorOTP;
        private string rightOTP;

        [TestInitialize]
        public void SetUp()
        {
            OTPVerifyRecordT.Delete(m => true);

            OTPHistoryService.Create(email, t0);
            OTPHistoryService.Create(email, t1);
            errorOTP = OTPVerifyRecordT.Single<OTPVerify>(m => m.CreatedTime == t0).ActiveCode;
            rightOTP = OTPVerifyRecordT.Single<OTPVerify>(m => m.CreatedTime == t1).ActiveCode;
        }
        
        /// <summary>
        /// 可以錯一次
        /// </summary>
        [TestMethod]
        public void Test01()
        {
            Assert.IsFalse(OTPHistoryService.Confirm(email, errorOTP));
            Assert.IsTrue(OTPHistoryService.Confirm(email, rightOTP));
        }

        /// <summary>
        /// 可以錯二次
        /// </summary>
        [TestMethod]
        public void Test02()
        {
            Assert.IsFalse(OTPHistoryService.Confirm(email, errorOTP));
            Assert.IsFalse(OTPHistoryService.Confirm(email, errorOTP));
            Assert.IsTrue(OTPHistoryService.Confirm(email, rightOTP));
        }

        /// <summary>
        /// 不能錯三次
        /// </summary>
        [TestMethod]
        public void Test03()
        {
            Assert.IsFalse(OTPHistoryService.Confirm(email, errorOTP));
            Assert.IsFalse(OTPHistoryService.Confirm(email, errorOTP));
            Assert.IsFalse(OTPHistoryService.Confirm(email, errorOTP));
            Assert.IsFalse(OTPHistoryService.Confirm(email, rightOTP));
        }
    }


    /// <summary>
    /// OTP只能用一次
    /// </summary>
    [TestClass]
    public class OTPConsume
    {
        private static string email = "sean@binodata.com";

        [TestInitialize]
        public void SetUp()
        {
            OTPVerifyRecordT.Delete(m => true);

            OTPHistoryService.Create(email, DateTime.UtcNow.Ticks);
        }

        [TestMethod]
        public void Test()
        {
            var otp = OTPVerifyRecordT.Single<OTPVerify>(m => m.EigenValue == email).ActiveCode;
            Assert.IsTrue( OTPHistoryService.Confirm(email,otp) );
            Assert.IsFalse(OTPHistoryService.Confirm(email, otp));
        }
    }
}
