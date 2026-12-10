using Binodata.IoT.Library.Helper;
using System;
using System.ComponentModel.DataAnnotations;

namespace Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness.ViewModels
{
    public class UpdateViewModel
    {
        [Required]
        public string Name { get; set; }
        public string NickName { get; set; }
        public string Mail { get; set; }
        public string CellPhoneNumber { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public UpdateViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}
