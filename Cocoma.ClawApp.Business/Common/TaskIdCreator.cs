using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Common
{
    /// <summary>
    /// id 產生者
    /// </summary>
    public static class TickIdCreator
    {
        /// <summary>
        /// Create task id
        /// </summary>
        /// <returns></returns>
        public static string CreateTaskId()
        {
            return DateTime.UtcNow.Ticks.ToString();
        }

        public static string CreateLogId()
        {
            return DateTime.UtcNow.Ticks.ToString();
        }
    }
}
