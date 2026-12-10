using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels
{
    public class StoreQRCodeRespViewModel
    {
        public string Name { get; set; }
        public string Abbreviation { get; set; }
        public string Category { get; set; }
        public int Ratio { get; set; }
        public Guid StoreGUID { get; set; }
        public int TypeId { get; set; }
    }
}
