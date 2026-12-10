using System;
using System.ComponentModel.DataAnnotations;


namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Models
{
    public class EditViewModel
    {
        public Guid? ManagerGUID { get; set; }
        public string Account { get; set; }
        public string Role { get; set; }

        [Required]
        public string Name { get; set; }
        public string NickName { get; set; }
                

        [EmailAddress]
        public string Mail { get; set; }
        public string CellPhoneNumber { get; set; }
    }
}