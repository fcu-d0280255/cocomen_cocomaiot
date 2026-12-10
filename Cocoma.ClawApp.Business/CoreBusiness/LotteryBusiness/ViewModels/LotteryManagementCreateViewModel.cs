using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness.ViewModels
{
    public class LotteryManagementCreateViewModel
    {
        [DisplayName("第一顆樂透號碼球")]
        [Required]
        [Range(1, 49,ErrorMessage = "請輸入1~49整數")]
        public int FirstLotteryNumber { get; set; }

        [DisplayName("第二顆樂透號碼球")]
        [Required]
        [Range(1, 49, ErrorMessage = "請輸入1~49整數")]
        public int SecondLotteryNumber { get; set; }

        [DisplayName("第三顆樂透號碼球")]
        [Required]
        [Range(1, 49, ErrorMessage = "請輸入1~49整數")]
        public int ThirdLotteryNumber { get; set; }

        [DisplayName("第四顆樂透號碼球")]
        [Required]
        [Range(1, 49, ErrorMessage = "請輸入1~49整數")]
        public int FourthLotteryNumber { get; set; }

        [DisplayName("第五顆彩球編號")]
        [Required]
        [Range(1, 49, ErrorMessage = "請輸入1~49整數")]
        public int FifthLotteryNumber { get; set; }

        [DisplayName("第六顆彩球編號")]
        [Required]
        [Range(1, 49, ErrorMessage = "請輸入1~49整數")]
        public int SixthLotteryNumber { get; set; }
    }
}
