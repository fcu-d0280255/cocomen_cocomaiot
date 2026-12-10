using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels
{
    public class DepositCheckRespVIewModel
    {
        public int Success { get; set; }
        public string UpdateDateTime { get; set; }
        public DepositCheckRespVIewModel()
        {
            UpdateDateTime = DateTime.UtcNow.Regular();
        }
    }
}
