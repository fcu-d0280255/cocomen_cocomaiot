using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    public class CreateClientManagerViewModel
    {
        #region AutoMap
        public Guid GUID { get; set; }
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
        [DisplayName("姓名")]
        public string Name { get; set; }

        [DisplayName("暱稱")]
        public string NickName { get; set; }

        //[Required]
        [Phone(ErrorMessage = "電話格式錯誤")]
        [DisplayName("手機")]
        public string CellPhoneNumber { get; set; }

        //[Required]
        [EmailAddress(ErrorMessage = "信箱格式錯誤")]
        [DataType(DataType.EmailAddress)]
        [DisplayName("信箱")]
        public string Mail { get; set; }

        public DateTime? CreateDateTime { get; private set; }

        public DateTime? UpdateDateTime { get; private set; }
        #endregion

        #region ExtraMap
        [Required]
        [DisplayName("帳號")]
        [Remote("HasAccount", "Client")]
        public string Account { get; set; }

        [DisplayName("所屬單位")]
        public Guid ClientGuid { get; set; }

        public long ClientId { get; set; }

        public int AccountType { get; set; }
        //未完成的欄位
        //clientManager.AccountStatus;
        //clientManager.AccountType;

        /// <summary>
        /// 下拉選單
        /// </summary>
        //public IEnumerable<SelectListItem> ClientsSelectList { get; set; }

        #endregion

        public CreateClientManagerViewModel()
        {
            GUID = Guid.NewGuid();
            CreateDateTime = DateTime.UtcNow;
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}