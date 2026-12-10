using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.PropStore.ViewModels
{
    /// <summary>
    /// 購買商城道具(次數買雞腿)
    /// </summary>
    public class PropStoreCreateVm
    {
        /// <summary>
        /// 商城道具編號
        /// </summary>
        public Guid PropId { get; set; }

        /// <summary>
        /// 購買數量
        /// </summary>
        public int Amount { get; set; }
    }
}
