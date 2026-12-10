using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mascot
{
    /// <summary>
    /// 餵食寵物內容
    /// </summary>
    public class FeedItem
    {
        /// <summary>
        /// 吉祥物編號
        /// </summary>
        public Guid MascotId { get; set; }

        /// <summary>
        /// 餵食內容
        /// </summary>
        public ItemTypes ItemType { get; set; }

        /// <summary>
        /// 餵食球號
        /// </summary>
        public int? BallNumber { get; set; }

        /// <summary>
        /// 商城道具編號(雞腿)
        /// </summary>
        public Guid? PropId { get; set; }
    }
}
