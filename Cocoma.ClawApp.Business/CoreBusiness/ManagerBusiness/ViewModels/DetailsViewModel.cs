using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness.ViewModels
{ 
    public class DetailsViewModel
    {
        public Guid GUID { get; set; }
        public string Account { get; set; }
        public string Name { get; set; }
        public string NickName { get; set; }
        public string CellPhoneNumber { get; set; }
        public string Mail { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public DateTime? CreateDateTime { get; set; }
    }
}