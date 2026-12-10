using System;
using System.ComponentModel.DataAnnotations;

namespace Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness.ViewModels
{
    public class EditViewModel
    {
        public Guid GUID { get; set; }
        public string Account { get; set; }

        [Required]
        public string Name { get; set; }
        public string NickName { get; set; }

        [Required]
        [EmailAddress]
        public string Mail { get; set; }
        public string CellPhoneNumber { get; set; }
    }
}
