using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mascot.ViewModels
{
    public class MascotDetailViewModel
    {
        /// <summary>
        /// 吉祥物名字
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 店名
        /// </summary>
        public string LocationName { get; set; }

        /// <summary>
        /// 等級
        /// </summary>
        public int? Grade { get; set; }

        /// <summary>
        /// 貢獻值
        /// </summary>
        public int? GpTotal { get; set; } 
    }
}
