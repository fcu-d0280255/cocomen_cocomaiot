using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness
{
    public static class DateTimeExtension
    {
        public static string Regular(this DateTime time)
        {
            return time.ToString("yyyyMMddHHmmss");
        }

        public static string Regular(this DateTime? time)
        {
            return time.HasValue ? time.Value.Regular() : null;
        }
    }
}
