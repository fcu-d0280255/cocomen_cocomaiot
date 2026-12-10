using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb
{
    /// <summary>
    /// 吉祥物-內容頁
    /// </summary>
    public class MascotDetailVm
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
        /// 入店觸發機率與每日獲得次數
        /// </summary>
        public Guid? DayId { get; set; }

        /// <summary>
        /// 獎品獲得率
        /// </summary>
        public Guid? InteractId { get; set; }

        /// <summary>
        /// 等級設定
        /// </summary>
        public Guid GradeId { get; set; }

        /// <summary>
        /// 血量設定
        /// </summary>
        public int Hp { get; set; }

        /// <summary>
        /// 經驗值設定
        /// </summary>
        public int Exp { get; set; }

        /// <summary>
        /// 背景圖
        /// </summary>
        public Guid? PhotoId { get; set; }

        /// <summary>
        /// 是否啟用
        /// </summary>
        public bool IsPublish { get; set; }

        /// <summary>
        /// 累計遊玩次數
        /// </summary>
        public int Hits { get; set; }

        /// <summary>
        /// 建立者
        /// </summary>
        public string CreatedBy { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// 修改者
        /// </summary>
        public string UpdatedBy { get; set; }

        /// <summary>
        /// 修改時間
        /// </summary>
        public DateTime UpdatedDate { get; set; }

        /// <summary>
        /// 吉祥物等級範圍
        /// </summary>
        public List<MascotGradeAreaVm> MascotGradeArea { get; set; }
    }
}
