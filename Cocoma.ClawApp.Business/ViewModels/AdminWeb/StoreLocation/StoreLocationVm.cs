using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb
{
    /// <summary>
    /// 店家資訊
    /// </summary>
    public class StoreLocationVm
    {
        /// <summary>
        /// key
        /// </summary>
        public Guid LocationGuid { get; set; }

        /// <summary>
        /// 店名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 縣市名稱
        /// </summary>
        public string CityName { get; set; }

        /// <summary>
        /// 鄉鎮區名稱
        /// </summary>
        public string TownName { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }
    }
}
