using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mascot.ViewModels
{
    /// <summary>
    /// 吉祥物-User目前數量
    /// </summary>
    public class MascotUserVm
    {
        /// <summary>
        /// 目前使用者貢獻度
        /// </summary>
        public int GpCount { get; set; } = -1;

        /// <summary>
        /// 遊戲次數
        /// </summary>
        public int GameCount { get; set; } = -1;

        /// <summary>
        /// 剩餘球的數量
        /// </summary>
        public int BallCount { get; set; } = -1;

        /// <summary>
        /// 晶幣數量
        /// </summary>
        public int CoinCount { get; set; } = -1;
    }
}
