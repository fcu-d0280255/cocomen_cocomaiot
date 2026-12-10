using System;
using System.ComponentModel.DataAnnotations;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Models
{
    public class ResetPasswordViewModel
    {
        public Guid? ManagerGUID { get; set; }
        public string Account { get; set; }
    
        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }
}
