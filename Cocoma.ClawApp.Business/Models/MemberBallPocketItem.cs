using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models
{
    public class MemberBallPocketItem : EntityBase
    {
        public string MemberId { get; set; }
        public string BallId { get; set; }
        public int Amount { get; set; }
    }
}
