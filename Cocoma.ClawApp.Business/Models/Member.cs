using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models
{
    public class Member : User
    {
        public Member()
        {
            this.Profile = new MemberProfile();
        }

        public string Token { get; set; }

        public string Os { get; set; }
        public MemberStatusEnum Status { get; set; }

        public MemberProfile Profile { get; set; }
    }
}
