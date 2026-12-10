using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    /// <summary>
    /// 
    /// </summary>
    public class UpdateClientManagerViewModel
    {
        #region AutoMap
        public Guid GUID { get; set; }

        [Required]
        [DisplayName("姓名")]
        public string Name { get; set; }

        [Required]
        [DisplayName("暱稱")]
        public string NickName { get; set; }

        [Phone(ErrorMessage = "電話格式錯誤")]
        [DisplayName("手機")]
        public string CellPhoneNumber { get; set; }

        [EmailAddress(ErrorMessage = "信箱格式錯誤")]
        [DataType(DataType.EmailAddress)]
        [DisplayName("信箱")]
        public string Mail { get; set; }

        public Nullable<System.DateTime> UpdateDateTime { get; set; }
        #endregion

        #region ExtraMap
        /// <summary>
        /// Manager's Account,read only
        /// </summary>
        [DisplayName("帳號")]
        public string Account { get; set; }

        /// <summary>
        /// Clients's Name
        /// </summary>
        public string ClientName { get; set; } //所屬單位文字
        
        #endregion

        public UpdateClientManagerViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}
