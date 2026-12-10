using Binodata.ClawDevice.Management.Business;
using Binodata.IoT.Library.CommonModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business
{
    /// <summary>
    /// Time Zone Service
    /// </summary>
    public class UserTimeZoneService
    {
        /// <summary>
        /// 取得User 所設定的時區
        /// </summary>
        /// <param name="user">UserInfo class</param>
        /// <returns></returns>
        public static string GetUserTimeZone(UserInfo user)
        {
            if (user != null)
            {
                return user.UserTimeZoneConfig;
            }

            return "UTC";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="user">UserInformation class</param>
        /// <returns></returns>
        public static string GetUserTimeZone2(UserInformation user) {

            if (user != null)
            {
                return user.UserTimeZoneConfig;
            }

            return "UTC";
        }
    }
}
