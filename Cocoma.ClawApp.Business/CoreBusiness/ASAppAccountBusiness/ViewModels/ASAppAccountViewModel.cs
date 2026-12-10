using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ASAppAccountBusiness.ViewModels
{
    public class ASAppAccountViewModel
    {
        public long Id { get; set; }
        public System.Guid GUID { get; set; }
        public long ClientId { get; set; }
        public string Account { get; set; }
        public Nullable<System.DateTime> CreateDateTime { get; set; }
        public Nullable<System.DateTime> UpdateDateTime { get; set; }

    }
}
