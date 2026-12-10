using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels
{
    public class PreDepositSubRespViewModel
    {
        public int Success { get; set; }
        public DateTime UpdateDateTime { get; set; }

        public PreDepositSubRespViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;
            Success = 0; //false
        }
    }
}
