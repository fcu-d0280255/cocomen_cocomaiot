using System;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness.ViewModel
{
    public class EditViewModel
    {
        public Guid? MemberGuid { get; set; }
        public string Account { get; set; }
        public string Name { get; set; }
        public int? Gender { get; set; }
        public string Birthday { get; set; }
        public int Deposit { get; set; }
        public int MarkStatus { get; set; }
        public string MarkMemo { get; set; }
        public Dictionary<int, string> MarkStatusList { get; set; }

    }
}
