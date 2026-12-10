using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels
{
    public class UpdateClientViewModel
    {
        #region AutoMap
        public Guid ClientGUID { get; set; }

        [DisplayName("簡稱")]
        public string ClientAliasesName { get; set; }

        [DisplayName("電話")]
        public string Telephone { get; set; }

        [DisplayName("傳真")]
        public string Fax { get; set; }

        [DisplayName("全名")]
        public string Name { get; set; }

        [DisplayName("類型")]
        public string ClientType { get; set; }

        [DisplayName("備註")]
        public string Memo { get; set; }

        #endregion

        #region ExtraMap
        public Nullable<System.DateTime> UpdateDateTime { get; set; }

        [DisplayName("上層單位")]
        public string ParentClientName { get; set; }

        #endregion

        public UpdateClientViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}