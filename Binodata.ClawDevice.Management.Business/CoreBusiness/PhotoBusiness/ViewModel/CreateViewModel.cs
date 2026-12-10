using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.PhotoBusiness.ViewModel
{
    public class CreateViewModel
    {
        public string FileName { get; set; }
        public DateTime CreateDateTime { get; set; }

        public CreateViewModel()
        {
            CreateDateTime = DateTime.UtcNow;
        }
    }
}
