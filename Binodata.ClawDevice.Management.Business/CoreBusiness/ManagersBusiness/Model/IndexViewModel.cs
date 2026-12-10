using System;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Models
{
    public class IndexViewModel
    {
        public Guid? ManagerGUID { get; set; }
        public string Account { get; set; }
        public string Name { get; set; }
        public string NickName { get; set; }
        public string Role { get; set; }
        public string CellPhoneNumber { get; set; }
        public string Mail { get; set; }
    }
}