using Cocoma.ClawApp.Business.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.BingoManagementBusiness.ViewModels
{
    public class BingoManagementCreateViewModel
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

        [BingoBallNumber]
        [DisplayName("第五顆彩球編號")]
        [Required]
        public int FifthBallNumber { get; set; }

        [BingoBallNumber]
        [DisplayName("第六顆彩球編號")]
        [Required]
        public int SixthBallNumber { get; set; }

        [BingoBallNumber]
        [DisplayName("第七顆彩球編號")]
        [Required]
        public int SeventhBallNumber { get; set; }

        [BingoBallNumber]
        [DisplayName("第八顆彩球編號")]
        [Required]
        public int EighthBallNumber { get; set; }

        [BingoBallNumber]
        [DisplayName("第九顆彩球編號")]
        [Required]
        public int NinthBallNumber { get; set; }
    }
}
