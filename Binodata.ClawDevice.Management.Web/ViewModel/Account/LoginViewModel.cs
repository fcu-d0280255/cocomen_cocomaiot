

using System.ComponentModel.DataAnnotations;

namespace Binodata.ClawDevice.Management.Web.ViewModel.Account
{
    public class LoginViewModel
    {
        [Required]
        public string Account { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}