using Microsoft.VisualStudio.TestTools.UnitTesting;
using Binodata.Web.Auth.ActiveRecord;
using Binodata.Web.Auth.Services;
using Binodata.Web.Auth.Models;

namespace Binodata.Web.AuthTest.JWT
{
    /// <summary>
    /// 先註冊otp
    /// </summary>
    [TestClass]
    public class RegisterOTP
    {
        [TestInitialize]
        public void SetUp()
        {
            OTPVerifyRecordT.Delete(m => true);
        }

        [TestMethod]
        public void Test()
        {
            JWTService.RegisterOTP("0963185514");

            OTPVerifyRecordT.Single<OTPVerify>(m => m.EigenValue == "0963185514");
        }
    }

    /// <summary>
    /// 利用註冊的otp取得token
    /// </summary>
    [TestClass]
    public class LoginToken
    {
        private string phone = "0963185514";

        [TestInitialize]
        public void SetUp()
        {
            OTPVerifyRecordT.Delete(m => true);
            JWTRecordT.Delete(m => true);
        }

        /// <summary>
        ///  常數法
        /// </summary>
        [TestMethod]
        public void Test01()
        {
            Assert.IsTrue(JWTService.RegisterOTP(phone));
            string otp = OTPVerifyRecordT.Single<OTPVerify>(m => m.EigenValue == phone).ActiveCode;

            Assert.IsTrue(JWTService.OTPLogin(phone, otp));
            Assert.IsTrue(JWTRecord.Single(m => m.EigenValue == phone));
        }

        /// <summary>
        ///  三角法,拆穿騙局
        /// </summary>
        [TestMethod]
        public void Test02()
        {
            Assert.IsFalse(JWTService.OTPLogin(phone, "xxxxxx"));
            Assert.IsFalse(JWTRecord.Single(m => m.EigenValue == phone));
        }

        /// <summary>
        ///  三角法,拆穿騙局
        /// </summary>
        [TestMethod]
        public void Test03()
        {
            Assert.IsTrue(JWTService.RegisterOTP(phone));
            string otp = OTPVerifyRecordT.Single<OTPVerify>(m => m.EigenValue == phone).ActiveCode;

            Assert.IsFalse(JWTService.OTPLogin(phone, "oooooo"));
            Assert.IsFalse(JWTRecord.Single(m => m.EigenValue == phone));
        }
    }

    /// <summary>
    /// 利用註冊的otp取得token,三角法
    /// </summary>
    [TestClass]
    public class LoginToken2
    {
        private readonly string phone1 = "0928657289";
        private readonly string phone2 = "0963185514";

        private string otp1;
        private string otp2;

        [TestInitialize]
        public void SetUp()
        {
            OTPVerifyRecordT.Delete(m => true);
            JWTRecordT.Delete(m => true);

            otp1 = JWTService.RegisterOTP(phone1).Value;
            otp2 = JWTService.RegisterOTP(phone2).Value;
        }

        [TestMethod]
        public void Test1()
        {
            Assert.IsTrue(JWTService.OTPLogin(phone1, otp1));
            Assert.IsTrue(JWTService.OTPLogin(phone2, otp2));
        }

        [TestMethod]
        public void Test2()
        {
            Assert.IsFalse(JWTService.OTPLogin(phone2, otp1));
            Assert.IsFalse(JWTService.OTPLogin(phone1, otp2));
        }
    }

    /// <summary>
    /// 利用註冊的otp取得token,三角法
    /// </summary>
    [TestClass]
    public class AuthToken
    {
        private readonly string phone1 = "0928657289";
        private readonly string phone2 = "0963185514";

        private string otp1;
        private string otp2;

        private string token1;
        private string token2;

        [TestInitialize]
        public void SetUp()
        {
            OTPVerifyRecordT.Delete(m => true);
            JWTRecordT.Delete(m => true);

            otp1 = JWTService.RegisterOTP(phone1).Value;
            otp2 = JWTService.RegisterOTP(phone2).Value;

            token1 = JWTService.OTPLogin(phone1, otp1).Value;
            token2 = JWTService.OTPLogin(phone2, otp2).Value;
        }

        /// <summary>
        /// 常數法
        /// </summary>
        [TestMethod]
        public void Test1()
        {
            Assert.IsTrue( JWTService.Verify(token1) );
            Assert.IsTrue( JWTService.Verify(token2) );
        }

        /// <summary>
        /// 三角法,錯誤token,拆穿假象
        /// </summary>
        [TestMethod]
        public void Test2()
        {
            Assert.IsFalse( JWTService.Verify("a" + token1) );
            Assert.IsFalse( JWTService.Verify(token2 + "b") );
        }

        /// <summary>
        /// 三角法,電話對token,拆穿假象
        /// </summary>
        [TestMethod]
        public void Test3()
        {
            Assert.IsTrue( JWTService.Verify( token1 ).Value == phone1 );
            Assert.IsTrue( JWTService.Verify( token2 ).Value == phone2 );
        }
    }

    /// <summary>
    /// TODO : 同一支電話只有最後一組token有效
    /// </summary>
    public class OnlyLastToken
    {

    }
}


