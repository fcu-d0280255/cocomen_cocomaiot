using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Common
{
    /// <summary>
    /// 時間格式
    /// </summary>
    public static class DateTimeHelper
    {
        /// <summary>
        /// utc時間轉台北時間
        /// </summary>
        /// <param name="utcTime">utc時間(遠端時間)</param>
        /// <returns></returns>
        public static DateTime ToTaipeiTime(this DateTime utcTime)
        {
            TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("Taipei Standard Time");
            return TimeZoneInfo.ConvertTime(utcTime, tzi);
        }
    }
}
