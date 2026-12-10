using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb
{
    /// <summary>
    /// 吉祥物管理-列表
    /// </summary>
    public class MascotListVm
    {
        /// <summary>
        /// 吉祥物編號
        /// </summary>
        public Guid MascotId { get; set; }

        /// <summary>
        /// 吉祥物名稱
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 店家編號
        /// </summary>
        public Guid? LocationGuid { get; set; }

        /// <summary>
        /// 店家名稱
        /// </summary>
        public string LocationName { get; set; }

        /// <summary>
        /// 入店觸發機率與每日獲得次數
        /// </summary>
        public string DayName { get; set; }

        /// <summary>
        /// 獎品獲得率-名稱
        /// </summary>
        public string InteractName { get; set; }

        /// <summary>
        /// 目前等級
        /// </summary>
        public int Grade { get; set; }

        /// <summary>
        /// 目前血量
        /// </summary>
        public int Hp { get; set; }

        /// <summary>
        /// 目前經驗值
        /// </summary>
        public int Exp { get; set; }

        /// <summary>
        /// 累計遊玩次數
        /// </summary>
        public int Hits { get; set; }

        /// <summary>
        /// 是否啟用
        /// </summary>
        public bool IsPublish { get; set; }
    }
}
