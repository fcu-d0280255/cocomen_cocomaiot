using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.APPVersionBusiness.ViewModels
{
    public class APPVersionUpdateViewModel
    {
        public long Id { get; set; }
        public string OS { get; set; }
        public int VerCode { get; set; }
        public string VerName { get; set; }
        public string Description { get; set; }
    }
}
