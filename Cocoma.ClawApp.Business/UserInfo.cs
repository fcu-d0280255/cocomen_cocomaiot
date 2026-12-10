using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class UserInfo
    {
        /// <summary>
        /// User account
        /// </summary>
        public string Account { get; set; }
        public string UserId { get; set; }
        public string NickName { get; set; }
        public string[] Roles { get; set; }
        public int Layer { get; set; }
        public long ClientId { get; set; }

        /// <summary>
        /// User 
        /// </summary>
        public string UserTimeZoneConfig { get; set; }

        public UserInfo()
        {
            UserTimeZoneConfig = "Taipei";
        }
        
    }
}
