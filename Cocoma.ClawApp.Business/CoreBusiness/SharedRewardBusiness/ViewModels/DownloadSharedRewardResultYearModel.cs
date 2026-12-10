using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.SharedRewardBusiness.ViewModels
{
    public class DownloadSharedRewardResultYearModel
    {
        [Required]
        [Range(2017,2050)]
        /// <summary>
        /// 下載年份
        /// </summary>
        public int Years { get; set; }
    }
}
