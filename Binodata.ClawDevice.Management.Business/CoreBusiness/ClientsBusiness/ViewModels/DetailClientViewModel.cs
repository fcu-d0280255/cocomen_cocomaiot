using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels
{
    public class DetailClientViewModel
    {
        #region AutoMap
        public Guid ClientGUID { get; set; }

        [DisplayName("全名")]
        public string Name { get; set; }

        [DisplayName("簡稱")]
        public string ClientAliasesName { get; set; }

        [DisplayName("類型")]
        public string ClientType { get; set; }

        [DisplayName("電話")]
        public string Telephone { get; set; }

        [DisplayName("傳真")]
        public string Fax { get; set; }

        [DisplayName("更新時間")]
        public DateTime CreateDateTime { get; set; }

        [DisplayName("創立時間")]
        public Nullable<DateTime> UpdateDateTime { get; set; }

        [DisplayName("備註")]
        public string Memo { get; set; }

        #endregion

        #region ExtraMap
        [DisplayName("上層加盟商")]
        public string ParentClientName { get; set; }
        #endregion
    }


}
