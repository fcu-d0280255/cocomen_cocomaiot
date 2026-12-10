using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.SharedRewardBusiness.ViewModels
{
    public class SharedRewardRecordInfoViewModel
    {
        /// <summary>
        /// 分潤總金額
        /// </summary>
        public int TotalMoney { get; set; }
        /// <summary>
        /// 未入帳金額
        /// </summary>
        public int UnTransferMoney { get; set; }
        /// <summary>
        /// 此筆分潤經銷商編號
        /// </summary>
        public long ClientId { get; set; }
        /// <summary>
        /// 此筆分潤經銷商名稱
        /// </summary>
        public int ClientName { get; set; }

        public List<MonthRecord> RecordList { get; set; }
    }

    public class MonthRecord
    {
        public string Interval { get; set; }
        public int SharedNumber { get; set; }
        public int SharedAmount { get; set; }
    }

}
