using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using Binodata.IoT.Cocoma.Entities.EF;
using System;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.RentBusiness.ViewModel
{
    public class DetailRentViewModel
    {
        #region AutoMap
        public long ClientId { get; set; }
        public int FinalMonthlyPayDay { get; set; }
        public int PayTWD { get; set; }
        public Nullable<int> PayType { get; set; }
        public Nullable<System.DateTime> UpdateDateTime { get; set; }

        #endregion

        #region ExtraMap
        /// <summary>
        /// Clients's Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Clients's ClientAliasName
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// Clients's ClientGuid
        /// </summary>
        public Guid Guid { get; set; }

        #endregion
        
    }
}
