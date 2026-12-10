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
    public class UpdateSettingClientManagerViewModel
    {
        public Guid GUID { get; set; }

        [Required]
        [DisplayName("姓名")]
        public string Name { get; set; }

        [Phone(ErrorMessage = "電話格式錯誤")]
        [DisplayName("手機")]
        public string CellPhoneNumber { get; set; }

        [EmailAddress(ErrorMessage = "信箱格式錯誤")]
        [DataType(DataType.EmailAddress)]
        [DisplayName("信箱")]
        public string Mail { get; set; }

        public Nullable<System.DateTime> UpdateDateTime { get; set; }

        public UpdateSettingClientManagerViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}
