using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Constants
{
    public enum ReservedStatusCode : int
    {
        //還沒預約
        None = 0,
        //已經預約
        Reserved = 1,
        //無法預約
        NoneService = 2

    }
}
