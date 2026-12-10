using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    public class ClientManagerViewModel
    {
        #region AutoMap
        public Guid GUID { get; set; }
        public string Account { get; set; }
        public string Name { get; set; }
        public string Mail { get; set; }
        public string NickName { get; set; }
        public string CellPhoneNumber { get; set; }
        public DateTime? CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }


        public ClientManagerViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;
        }

        #endregion

        #region ExtraMap
        /// <summary>
        /// Clients's Name
        /// </summary>
        [DisplayName("所屬單位")]
        public string ClientName { get; set; }
        public Guid ClientGuid { get; set; }
        #endregion



    }
}
