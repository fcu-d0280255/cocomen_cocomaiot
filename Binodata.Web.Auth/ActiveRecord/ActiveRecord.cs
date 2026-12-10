using Binodata.ActiveRecord;
using Binodata.Web.Auth.Models;

namespace Binodata.Web.Auth.ActiveRecord
{
    public class ApplicationUserRecord : ActiveRecord<ApplicationDbContext, ApplicationUser>
    {}

    public class ApplicationUserRecordT : ActiveRecordT<ApplicationDbContext, ApplicationUser>
    { }

    public class OTPVerifyRecord : ActiveRecord<ApplicationDbContext, OTPVerify>
    {}

    public class OTPVerifyRecordT : ActiveRecordT<ApplicationDbContext, OTPVerify>
    { }

    public class JWTRecord : ActiveRecord<ApplicationDbContext, JsonWebToken>
    { }

    public class JWTRecordT : ActiveRecordT<ApplicationDbContext, JsonWebToken>
    { }
}