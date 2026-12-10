using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cocoma.ClawApp.Business.CoreBusiness.Mascot;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb
{
    /// <summary>
    /// 養成遊戲-互動記錄
    /// </summary>
    public class MascotInteractLogListVm
    {
        /// <summary>
        /// key
        /// </summary>
        public Guid LogId { get; set; }

        /// <summary>
        /// 店家編號
        /// </summary>
        public Guid? LocationGuid { get; set; }

        /// <summary>
        /// 店家名稱
        /// </summary>
        public string LocationName { get; set; }

        /// <summary>
        /// 吉祥物編號
        /// </summary>
        public Guid MascotId { get; set; }

        /// <summary>
        /// 吉祥物名稱
        /// </summary>
        public string MascotName { get; set; }

        /// <summary>
        /// 會員編號
        /// </summary>
        public long MemberId { get; set; }

        /// <summary>
        /// 會員帳號
        /// </summary>
        public string MemberAccount { get; set; }

        /// <summary>
        /// 會員姓名
        /// </summary>
        public string MemberName { get; set; }

        /// <summary>
        /// 互動行為
        /// </summary>
        public string ActionName { get; set; }

        /// <summary>
        /// 餵食類型(1次數2球3晶幣4贈品5無)
        /// </summary>
        public string ItemTypeName { get; set; }

        /// <summary>
        /// 餵食獎勵(1次數2球3晶幣4贈品5無)
        /// </summary>
        public string GiftTypeName { get; set; }

        /// <summary>
        /// 餵食獎勵數量
        /// </summary>
        public int GiftAmount { get; set; }

        /// <summary>
        /// 餵食：球/道具名稱
        /// </summary>
        public string PropsName { get; set; }

        /// <summary>
        /// 獎品編號
        /// </summary>
        public Guid? PrizeGuid { get; set; }

        /// <summary>
        /// 獎品名稱
        /// </summary>
        public string PrizeName { get; set; }

        /// <summary>
        /// 是否為虛擬贈品
        /// </summary>
        public bool? IsPrizeVirtual { get; set; }

        /// <summary>
        /// 互動完成日期
        /// </summary>
        public DateTime CreatedDate { get; set; }
    }
}
