using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb
{
    /// <summary>
    /// guid & name
    /// </summary>
    public class GuidNameVm
    {
        /// <summary>
        /// key
        /// </summary>
        public Guid PageId { get; set; }

        /// <summary>
        /// name
        /// </summary>
        public string PageName { get; set; }
    }
}
