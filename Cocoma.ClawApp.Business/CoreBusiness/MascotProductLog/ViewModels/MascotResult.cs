using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MascotProductLog.ViewModels
{
    public class MascotResult<T>
    {
        public bool Valid { get; set; }
        public string ResultMessage { get; set; }
        public int ResultCode { get; set; }
        public int TaskId { get; set; }
        public T Value { get; set; }
    }
}
