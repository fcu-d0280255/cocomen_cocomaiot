using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels
{
    public class ClientViewModel
    {
        #region AutoMap
        [DisplayName("加盟商編號")]
        public long ClientId { get; set; }

        [DisplayName("加盟商代表號")]
        public Guid ClientGuid { get; set; }

        [DisplayName("全名")]
        public string Name { get; set; }

        [DisplayName("簡稱")]
        public string ClientAliasesName { get; set; }

        [DisplayName("電話")]
        public string Telephone { get; set; }

        [DisplayName("當月收租狀態")]
        public string RentPaymenetStatus { get; set; }

        [DisplayName("收租提醒")]
        public string NotifyRentPayment { get; set; }
        
        [DisplayName("類型")]
        public string ClientType { get; set; }
        #endregion

        #region ExtraMap
        
        [DisplayName("上層加盟商")]
        public string ParentClientName { get; set; }

        #endregion
    }
    
}