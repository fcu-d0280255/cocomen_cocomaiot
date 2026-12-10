using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.SharedRewardBusiness.ViewModels
{
    public class SharedRewardRecordViewModel
    {
        public long Id { get; set; }
        /// <summary>
        /// 訂單Id
        /// </summary>
        public long OrderId { get; set; }
        /// <summary>
        /// 訂單編號
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 訂單金額
        /// </summary>
        public int OrderAmount { get; set; }
        /// <summary>
        /// 此筆分潤經銷商編號
        /// </summary>
        public long ClientId { get; set; }
        public string ClientName { get; set; }
        /// <summary>
        /// 此筆分潤金額
        /// </summary>
        public int Amount { get; set; }
        /// <summary>
        /// 分潤狀態
        /// </summary>
        public int SharedRewardStatusId { get; set; }
        public string SharedRewardStatusName { get; set; }
        /// <summary>
        /// 此筆訂單的特約商所服務經銷商編號
        /// </summary>
        public Nullable<long> DealerClientId { get; set; }
        public string DealerClientName { get; set; }
        public System.DateTime CreateDateTime { get; set; }
        public System.DateTime UpdateDateTime { get; set; }
        public string OrderInterval { get; set; }
        public string AppropriationDateTime { get; set; }
        public long AppointedClientId { get; set; }
        public string AppointedClientName { get; set; }
    }
}
