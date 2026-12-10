using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels
{
    public class CreateClientViewModel
    {
        public Guid ClientGUID { get; set; }

        [DisplayName("簡稱")]
        public string ClientAliasesName { get; set; }

        [DisplayName("電話")]
        public string Telephone { get; set; }

        [DisplayName("傳真")]
        public string Fax { get; set; }

        [Required]
        [DisplayName("全名")]
        public string Name { get; set; }

        [DisplayName("類型")]
        public string ClientType { get; set; }

        [DisplayName("備註")]
        public string Memo { get; set; }

        public DateTime? CreateDateTime { get; private set; }

        public DateTime? UpdateDateTime { get; private set; }

        public CreateClientViewModel()
        {
            ClientGUID = Guid.NewGuid();
            CreateDateTime = UpdateDateTime = DateTime.UtcNow;
        }
    }
}