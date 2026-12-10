using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    public class ClientBankViewModel
    {
        public Guid ClientGUID { get; set; }
        [Required(ErrorMessage = "Email為必要值")]
        [EmailAddress(ErrorMessage = "Email輸入錯誤")]
        public string Email { get; set; }
        [Required(ErrorMessage = "銀行代碼為必要值")]
        [RegularExpression("([0-9]+)", ErrorMessage = "銀行代碼輸入錯誤")]
        [StringLength(7, ErrorMessage = "銀行代碼輸入錯誤")]
        public string FinancialCode { get; set; }
        [Required(ErrorMessage = "銀行戶頭為必要值")]
        [RegularExpression("([0-9]+)", ErrorMessage = "銀行戶頭輸入錯誤")]
        [StringLength(14, ErrorMessage = "銀行戶頭輸入錯誤")]
        public string BankAccount { get; set; }

        [DisplayName("名字簡稱")]
        [Required(ErrorMessage = "名字簡稱為必要值")]
        [StringLength(7)]
        public string Memo { get; set; }
    }
}
