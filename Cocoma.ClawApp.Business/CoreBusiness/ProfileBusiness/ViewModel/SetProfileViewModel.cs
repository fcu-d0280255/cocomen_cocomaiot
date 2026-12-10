using Binodata.IoT.Library.Helper;
using System;
using System.Web;

namespace Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness.ViewModel
{
    public class SetProfileViewModel
    {
        public SetProfileViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;
            Status = 0;
        }

        public int? Gender { get; set; }
        public string Name { get; set; }
        public string NickName { get; set; }
        public string Birthday { get;set; }
        public int? Status { get; set; }

        public DateTime? BirthDay { get; set; }
        public DateTime? UpdateDateTime { get; private set; }
    }
}
