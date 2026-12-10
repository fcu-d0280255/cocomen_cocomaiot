using Binodata.IoT.Library.Helper;
using System;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Models
{
    public class UpdateViewModel
    {
        public Guid? ManagerGUID { get; set; }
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