using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels
{
    public class DeviceLocationViewModel
    {
        /// <summary>
        /// 店的地點編號
        /// </summary>
        public string LocationCode { get; set; }

        /// <summary>
        /// 店名
        /// </summary>
        public string LocationName { get; set; }

        /// <summary>
        /// 店的地址
        /// </summary>
        public string LocationAddress { get; set; }


        /// <summary>
        /// 經度
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// 緯度
        /// </summary>
        public double Latitude { get; set; }
    }
}
