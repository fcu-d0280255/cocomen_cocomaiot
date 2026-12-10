using Binodata.IoT.Library.Helper;
using System;
using System.ComponentModel.DataAnnotations;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Models
{
    public class CreateViewModel
    {
        public Guid? ManagerGUID { get; set; }

        [Required]
        [System.Web.Mvc.Remote("HasAccount", "Managers")]
        public string Account { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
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

        public CreateViewModel()
        {
            ManagerGUID = Guid.NewGuid();
            UpdateDateTime = CreateDateTime = DateTime.UtcNow;
        }
    }
}