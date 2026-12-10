using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mascot.ViewModels
{
    /// <summary>
    /// Beacon列表
    /// </summary>
    public class BeaconListVm
    {
        /// <summary>
        /// beacon編號
        /// </summary>
        public Guid BeaconId { get; set; }

        /// <summary>
        /// 名稱
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// major
        /// </summary>
        public string Major { get; set; }

        /// <summary>
        /// minor
        /// </summary>
        public string Minor { get; set; }

        /// <summary>
        /// 吉祥物編號
        /// </summary>
        public Guid MascotId { get; set; }

        /// <summary>
        /// 吉祥物名稱
        /// </summary>
        public string MascotName { get; set; }

        /// <summary>
        /// 營業地點編號
        /// </summary>
        public Guid LocationGuid { get; set; }

        /// <summary>
        /// 營業地點-類型
        /// </summary>
        public string LocationTypeName { get; set; }

        /// <summary>
        /// 營業地點-店名
        /// </summary>
        public string LocationName { get; set; }

        /// <summary>
        /// 營業地點-縣市
        /// </summary>
        public string LocationCityName { get; set; }

        /// <summary>
        /// 營業地點-鄉鎮區
        /// </summary>
        public string LocationTownName { get; set; }

        /// <summary>
        /// 營業地點-地址
        /// </summary>
        public string LocationAddress { get; set; }

        /// <summary>
        /// 營業地點-經度
        /// </summary>
        public double? LocationLongitude { get; set; }

        /// <summary>
        /// 營業地點-緯度
        /// </summary>
        public double? LocationLatitude { get; set; }
    }
}
