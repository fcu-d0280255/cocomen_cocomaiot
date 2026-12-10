using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels
{
    public class MemberViewModel
    {
        public long MemberId { get; set; }
        public Nullable<System.Guid> MemberGuid { get; set; }
        public string Account { get; set; }
        public Nullable<System.DateTime> BirthDay { get; set; }
        public Nullable<int> Gender { get; set; }
        public string Name { get; set; }
        public System.DateTime CreateDateTime { get; set; }
        public Nullable<System.DateTime> UpdateDateTime { get; set; }
        public int CumNum { get; set; }
        public string Photo { get; set; }
    }
}
