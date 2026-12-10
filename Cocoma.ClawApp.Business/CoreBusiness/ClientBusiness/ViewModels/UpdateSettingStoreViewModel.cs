using Binodata.ClawDevice.Management.Business.Attribute;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.Attributes;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    public class UpdateSettingStoreViewModel
    {
        public Guid ClientGUID { get; set; }

        [Required]
        [DisplayName("名稱")]
        public string Name { get; set; }

        [DisplayName("簡稱")]
        public string ClientAliasesName { get; set; }

        [Required(ErrorMessage = "縣市資訊為必要值")]
        public string City { get; set; }

        [Required(ErrorMessage = "區資訊為必要值")]
        public string Town { get; set; }

        [Required(ErrorMessage = "地址資訊為必要值")]
        [DisplayName("地址")]
        public string LocationAddress { get; set; }

        [Required(ErrorMessage = "經度資訊為必要值")]
        [DisplayName("經度")]
        [Binodata.ClawDevice.Management.Business.Attribute.Longitude]
        public double? Longitude { get; set; }

        [Required(ErrorMessage = "緯度資訊為必要值")]
        [DisplayName("緯度")]
        [Latitude]
        public double? Latitude { get; set; }

        [Required(ErrorMessage = "類別資訊為必要值")]
        [DisplayName("類別")]
        public int CategoryId { get; set; }

        public string BusinessHours { get; set; }

        [Required]
        [DisplayName("電話")]
        public string Telephone { get; set; }

        public string Fax { get; set; }

        public string TaxId { get; set; }

        [DisplayName("店家資料")]
        public string Memo { get; set; }

        public DateTime? UpdateDateTime { get; set; }

        public string Updator { get; set; }

        public IEnumerable<long> ThumbList { get; set; }

        public IEnumerable<Photo> Photos { get; set; }


        public UpdateSettingStoreViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}
