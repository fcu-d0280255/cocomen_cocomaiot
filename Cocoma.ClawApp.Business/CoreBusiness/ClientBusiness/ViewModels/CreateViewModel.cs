using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.Attributes;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    public class CreateViewModel
    {
        public long ClientId { get; set; }
        public Guid? ClientGUID { get; set; }

        [Required(ErrorMessage = "名稱為必要值")]
        [DisplayName("名稱（銀行戶名）")]
        [StringLength(20)]
        public string Name { get; set; }

        [DisplayName("簡稱")]
        public string ClientAliasesName { get; set; }

        [DisplayName("手機")]
        [StringLength(15)]
        [Required(ErrorMessage = "手機為必要值")]
        public string Telephone { get; set; }

        [DisplayName("傳真")]
        public string Fax { get; set; }

        public string City { get; set; }

        public string Town { get; set; }

        [DisplayName("營業時間")]
        public string BusinessHours { get; set; }

        [DisplayName("地址")]
        public string LocationAddress { get; set; }

        [Longitude]
        [DisplayName("經度")]
        public double? Longitude { get; set; }

        [Latitude]
        [DisplayName("緯度")]
        public double? Latitude { get; set; }

        [DisplayName("類型")]
        public int ClientType { get; set; }
        

        public DateTime? CreateDateTime { get; set; }

        public DateTime? UpdateDateTime { get; set; }

        #region ==== 金流所需資訊 ====

        [DisplayName("名字簡稱")]
        [Required(ErrorMessage = "名字簡稱為必要值")]
        [StringLength(7)]
        public string Memo { get; set; }

        [DisplayName("身分證/統編")]
        [Required(ErrorMessage = "身分證/統編為必要值")]
        [System.Web.Mvc.Remote("HasIDN", "Client")]
        [StringLength(10)]
        public string IDN { get; set; }

        [Required(ErrorMessage = "Email為必要值")]
        [DisplayName("Email")]
        [StringLength(50)]
        [EmailAddress(ErrorMessage = "Email輸入錯誤")]
        public string Email { get; set; }

        [Required(ErrorMessage = "銀行代碼為必要值")]
        [DisplayName("銀行代碼")]
        [RegularExpression("([0-9]+)", ErrorMessage = "銀行代碼輸入錯誤")]
        [StringLength(7, ErrorMessage = "銀行代碼輸入錯誤")]
        public string FinancialCode { get; set; }

        [Required(ErrorMessage = "銀行戶頭為必要值")]
        [DisplayName("銀行戶頭")]
        [RegularExpression("([0-9]+)", ErrorMessage = "銀行戶頭輸入錯誤")]
        [StringLength(14, ErrorMessage = "銀行戶頭輸入錯誤")]
        public string BankAccount { get; set; }

        #endregion

        #region ==== 於AP 取得User 相關資訊後更新 ====
        public string Creator { get; set; }

        public string Updator { get; set; }

        public int Layer { get; set; }

        public Nullable<long> ParentClientId { get; set; }

        public string Account { get; set; }
        #endregion

        public CreateViewModel()
        {
            ClientGUID = Guid.NewGuid();
            UpdateDateTime = CreateDateTime = DateTime.UtcNow;
            Creator = "Unknow";
        }
    }
}
