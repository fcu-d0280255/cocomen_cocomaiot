using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ClientsBusiness.ViewModels
{
    public class ClientManagerViewModel
    {
        #region AutoMap
        public Guid ManagerGUID { get; set; }
        public string Account { get; set; }
        public string Name { get; set; }
        public string Mail { get; set; }
        public string NickName { get; set; }
        public string CellPhoneNumber { get; set; }
        #endregion

        #region ExtraMap
        /// <summary>
        /// Clients's Name
        /// </summary>
        [DisplayName("所屬單位")]
        public string ClientName { get; set; }
        #endregion

    }
}
