using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mascot
{
    public enum ItemTypes : short
    {
        /// <summary>
        /// 次數
        /// </summary>
        Times = 1,
        /// <summary>
        /// 球
        /// </summary>
        Ball = 2,
        /// <summary>
        /// 晶幣
        /// </summary>
        Coin = 3,
        /// <summary>
        /// 贈品(實體或虛擬)
        /// </summary>
        Prize = 4,
        /// <summary>
        /// 無
        /// </summary>
        None = 5,
        /// <summary>
        /// 商城道具(雞腿)
        /// </summary>
        PropStore = 6
    }
}
