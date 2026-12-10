//using Binodata.ClawDevice.Management.Business.Attribute;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Cocoma.ClawApp.Business.Attributes;
using System.Collections.Generic;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;

namespace Cocoma.ClawApp.Business.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "店頭資訊為必要值")]
        [DisplayName("名稱")]
        public string Name { get; set; }

        [DisplayName("簡稱")]
        public string ClientAliasesName { get; set; }

        [Required]
        [DisplayName("電話")]
        public string Telephone { get; set; }

        [DisplayName("傳真")]
        public string Fax { get; set; }

        [Required(ErrorMessage = "統一編號為必要值")]
        [DisplayName("統一編號")]
        public string TaxId { get; set; }

        [Required(ErrorMessage = "縣市資訊為必要值")]
        public string City { get; set; }
        [Required(ErrorMessage = "區資訊為必要值")]
        public string Town { get; set; }

        [DisplayName("營業時間")]
        public string BusinessHours { get; set; }
        
        [Required(ErrorMessage = "地址資訊為必要值")]
        [DisplayName("地址")]
        public string LocationAddress { get; set; }

        [Required(ErrorMessage = "經度資訊為必要值")]
        [DisplayName("經度")]
        [Longitude]
        public double? Longitude { get; set; }

        [Required(ErrorMessage = "緯度資訊為必要值")]
        [DisplayName("緯度")]
        [Latitude]
        public double? Latitude { get; set; }

        [Required(ErrorMessage = "類別資訊為必要值")]
        [DisplayName("類別")]
        public int CategoryId { get; set; }

        public Guid ClientGUID { get; set; }

        [DisplayName("店家資料")]
        public string Memo { get; set; }

        public IEnumerable<long> ThumbList { get; set; }

        public AccountViewModel AccountViewModel { get; set; }

        public bool IsOnSite { get; set; }

        public int ClientStatusId { get; set; }

        #region ==== 於AP 經銷商 相關資訊後更新 ====
        public long ClientId { get; set; }
        
        public int Layer { get; set; }
        #endregion

        public RegisterViewModel()
        {
            ClientGUID = Guid.NewGuid();
            AccountViewModel = new AccountViewModel();
            IsOnSite = false;
            ClientStatusId= GeneralConstType.GetClientStatusCode(ClientStatusName.Review);
        }
        
    }

    public class AccountViewModel
    {
        #region  ==== 用戶填寫 =====
        [Required]
        [DisplayName("帳號")]
        [Remote("HasAccount", "Account",HttpMethod = "POST")]
        public string Account { get; set; }

        [Required]
        [DisplayName("密碼")]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        public string Password { get; set; }

        [Required]
        [DisplayName("確認密碼")]
        [DataType(DataType.Password)]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        public string ConfirmedPassword { get; set; }
        
        [Required]
        public string Name { get; set; }

        [EmailAddress(ErrorMessage = "信箱格式錯誤")]
        public string Mail { get; set; }

        [Phone(ErrorMessage = "電話格式錯誤")]
        public string CellPhoneNumber { get; set; }


        #endregion
        public long ClientId { get; set; }

        public Guid GUID { get; set; }

        public int AccountType { get; internal set; }

        public DateTime? CreateDateTime { get; private set; }

        public DateTime? UpdateDateTime { get; private set; }

        public AccountViewModel()
        {
            GUID = Guid.NewGuid();
            CreateDateTime = DateTime.UtcNow;
            UpdateDateTime = DateTime.UtcNow;
        }
    }

}
