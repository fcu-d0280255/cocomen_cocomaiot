using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.ASAppAccountBusiness.ViewModels
{
    public class ASAppAccountCreateViewModel
    {
        [DisplayName("名稱")]
        public string Name { get; set; }
        public Guid ClientGUID { get; set; }

        [Required]
        [DisplayName("帳號")]
        [Remote("HasAccount", "ASAppAccount")]
        [StringLength(20, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 4)]
        public string Account { get; set; }

        [Required]
        [DisplayName("密碼")]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        public string Password { get; set; }

        [Required]
        [DisplayName("確認密碼")]
        [DataType(DataType.Password)]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        public string ConfirmedPassword { get; set; }

        public long ClientId { get; set; }

        public Guid GUID { get; set; }

        public int AccountType { get; internal set; }

        public DateTime? CreateDateTime { get; private set; }

        public DateTime? UpdateDateTime { get; private set; }

        public ASAppAccountCreateViewModel()
        {
            ClientGUID = Guid.NewGuid();
            GUID = Guid.NewGuid();
            CreateDateTime = DateTime.UtcNow;
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}
