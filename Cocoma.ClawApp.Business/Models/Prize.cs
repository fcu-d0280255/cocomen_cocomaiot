using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models
{
    public class Prize : EntityBase
    {
        /// <summary>
        /// 名稱
        /// </summary>
        public string Name { get; set; }

        public string Description { get; set; }

        /// <summary>
        /// 可兌換數量
        /// </summary>
        public int Inventory { get; set; }

        /// <summary>
        /// 是否以兌換卷方式發布
        /// </summary>
        public bool IsVoucher { get; set; }

        public string ClientName { get; set; }

        /// <summary>
        /// 圖片編號
        /// </summary>
        public List<PrizePhoto> Photos { get; set; }

        /// <summary>
        /// 公開
        /// </summary>
        public bool IsPublic { get; set; }

        public User Creator { get; set; }

        public User Modifier { get; set; }

        public DateTime CreateTime { get; set; }

        public DateTime ModifyTime { get; set; }
    }
}
