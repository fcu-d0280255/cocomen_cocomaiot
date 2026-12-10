using Cocoma.ClawApp.Business.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.FourStarManagementBusiness.ViewModels
{
    public class FourStarManagementCreateViewModel
    {
        [BingoBallNumber]
        [DisplayName("第一顆彩球編號")]
        [Required]
        public int FirstBallNumber { get; set; }

        [BingoBallNumber]
        [DisplayName("第二顆彩球編號")]
        [Required]
        public int SecondBallNumber { get; set; }

        [BingoBallNumber]
        [DisplayName("第三顆彩球編號")]
        [Required]
        public int ThirdBallNumber { get; set; }

        [BingoBallNumber]
        [DisplayName("第四顆彩球編號")]
        [Required]
        public int FourthBallNumber { get; set; }

    }
}
