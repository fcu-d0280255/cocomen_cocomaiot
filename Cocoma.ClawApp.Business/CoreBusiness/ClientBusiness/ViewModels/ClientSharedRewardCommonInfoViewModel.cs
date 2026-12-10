using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    public class ClientSharedRewardInfoViewModel
    {
        [Required(ErrorMessage = "銀行戶頭為必要值")]
        [RegularExpression("([0-9]+)", ErrorMessage = "銀行戶頭輸入錯誤")]
        [StringLength(16, ErrorMessage = "銀行戶頭輸入錯誤")]
        public string BankAccount { get; set; }
        [Required(ErrorMessage = "公司編碼為必要值")]
        [RegularExpression("([0-9]+)", ErrorMessage = "公司編碼輸入錯誤")]
        [StringLength(4, ErrorMessage = "公司編碼輸入錯誤")]
        public string CompanyNo { get; set; }
        [Required(ErrorMessage = "身分證/統編為必要值")]
        [StringLength(16, ErrorMessage = "身分證/統編輸入錯誤")]
        public string IDN { get; set; }
        [Required(ErrorMessage = "名稱為必要值")]
        [StringLength(64, ErrorMessage = "名稱輸入錯誤")]
        public string Name { get; set; }
    }
}
