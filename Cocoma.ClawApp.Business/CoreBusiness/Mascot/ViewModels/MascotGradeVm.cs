using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mascot.ViewModels
{
    /// <summary>
    /// 吉祥物升級所需
    /// </summary>
    public class MascotGradeVm
    {
        /// <summary>
        /// 等級
        /// </summary>
        public int Grade { get; set; }

        /// <summary>
        /// 目前HP值
        /// </summary>
        public int Hp { get; set; }

        /// <summary>
        /// 目前經驗值
        /// </summary>
        public int Exp { get; set; }
    }
}
