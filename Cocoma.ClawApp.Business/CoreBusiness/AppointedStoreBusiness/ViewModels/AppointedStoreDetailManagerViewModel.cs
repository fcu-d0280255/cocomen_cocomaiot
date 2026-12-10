using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.AppointedStoreBusiness.ViewModels
{
    public class AppointedStoreDetailManagerViewModel
    {
        public Guid GUID { get; set; }
        public string Account { get; set; }
        public string Name { get; set; }
        public string CellPhoneNumber { get; set; }
        public string Mail { get; set; }
        public System.DateTime CreateDateTime { get; set; }
        public Nullable<System.DateTime> UpdateDateTime { get; set; }
    }
}
