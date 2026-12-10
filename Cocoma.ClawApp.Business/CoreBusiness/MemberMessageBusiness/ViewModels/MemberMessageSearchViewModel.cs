using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberMessageBusiness.ViewModels
{
    public class MemberMessageSearchViewModel
    {
        public string Account { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public MemberMessageSearchViewModel()
        {
            StartTime = DateTime.UtcNow.AddYears(-3);
            EndTime = DateTime.UtcNow;
        }
    }
}
