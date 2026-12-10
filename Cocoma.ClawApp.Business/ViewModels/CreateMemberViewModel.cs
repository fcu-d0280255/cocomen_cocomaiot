using Binodata.IoT.Library.Helper;
using System;

namespace Cocoma.ClawApp.Business.ViewModels
{
    public class CreateMemberViewModel
    {
        public CreateMemberViewModel(string phone)
        {
            Account = phone;
            MemberGuid = Guid.NewGuid();

            Male = string.Empty;
            Name = string.Empty;
            CreateDateTime = DateTime.UtcNow;
            UpdateDateTime = DateTime.UtcNow;
            Status = 0;
        }

        public string Account { get; set; }
        public Guid? MemberGuid { get; set; }
        public string Male { get; set; }
        public string Name { get; set; }
        public int TotalDeposit { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public int CumNum { get; set; }
        public int? Status { get; set; }

    }
}
