using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.CommTaskLogBusiness
{
    public class RequestCommLogModel
    {
        public string DeviceGuid { get; set; }

        public int WhichPage { get; set; }
        
        public int PageSize { get; set; }
    }
}
