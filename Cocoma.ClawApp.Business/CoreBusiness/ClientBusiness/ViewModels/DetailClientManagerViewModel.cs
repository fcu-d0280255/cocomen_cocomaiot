using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    public class DetailClientManagerViewModel
    {
        #region AutoMap
        public Guid GUID { get; set; }

        [DisplayName("帳號")]
        public string Account { get; set; }

        [DisplayName("姓名")]
        public string Name { get; set; }

        [DisplayName("暱稱")]
        public string NickName { get; set; }

        [DisplayName("手機")]
        public string CellPhoneNumber { get; set; }

        [DisplayName("信箱")]
        public string Mail { get; set; }

        [DisplayName("更新時間")]
        public Nullable<System.DateTime> UpdateDateTime { get; set; }

        [DisplayName("創立時間")]
        public Nullable<System.DateTime> CreateDateTime { get; set; }

        #endregion

        #region ExtraMap
        /// <summary>
        /// Clients's Name
        /// </summary>
        [DisplayName("所屬單位")]
        public string ClientName { get; set; } //所屬單位文字

        /// <summary>
        /// Clients's GUID
        /// </summary>
        public Guid ClientGUID { get; set; } //所屬單位文字
        #endregion

    }
}
