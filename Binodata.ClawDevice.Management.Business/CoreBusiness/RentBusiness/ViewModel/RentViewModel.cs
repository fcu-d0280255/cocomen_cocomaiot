using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.RentBusiness.ViewModel
{
    public class RentViewModel
    {
        public int FinalMonthlyPayDay { get; set; }
        public int PayTWD { get; set; }
        public Nullable<int> PayType { get; set; }

        #region ExtraMap
        /// <summary>
        /// 來自Clients的Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 來自Clients的ClientAliasName
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 來自Clients的clientGuid
        /// </summary>
        public Guid Guid { get; set; }
        #endregion
        
    }
}
