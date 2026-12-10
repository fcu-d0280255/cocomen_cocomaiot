using Binodata.IoT.Library.Helper;
using System;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness.ViewModels
{
    public class CreateViewModel
    {
        public Guid GUID { get; set; }

        [Required]
        public string Account { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        [Required]
        public string Name { get; set; }
        public string NickName { get; set; }

        [Required]
        public string Role { get; set; }
        
        [EmailAddress(ErrorMessage = "信箱格式錯誤")]
        public string Mail { get; set; }

        [Phone(ErrorMessage = "電話格式錯誤")]
        public string CellPhoneNumber { get; set; }

        public DateTime? CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }

        public System.Collections.Generic.IEnumerable<SelectListItem> RoleList { get; set; }

        public CreateViewModel()
        {
            GUID = Guid.NewGuid();
            UpdateDateTime = CreateDateTime = DateTime.UtcNow;
        }
    }
}