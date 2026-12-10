using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Model
{
    /// <summary>
    /// un lock location
    /// </summary>
    public class UnLockLocationViewModel
    {
        /// <summary>
        /// 
        /// </summary>
        public Guid? LocationGUID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string LocationCode { get; set; }
        
        /// <summary>
        /// Is binding flag
        /// </summary>
        public bool IsBinding { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// Task id
        /// </summary>
        public string TaskId { get; set; }
    }
}
