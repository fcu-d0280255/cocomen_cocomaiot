using Binodata.IoT.Library.Helper;
using System;
using System.ComponentModel.DataAnnotations;

namespace Cocoma.ClawApp.Business.CoreBusiness.CooperationVendorBusiness.ViewModels
{
    public class CreateViewModel
    {
        public long LocationId { get; set; }
        public Guid? LocationGUID { get; set; }
        [Required(ErrorMessage = "店頭資訊為必要值")]
        public string LocationCode { get; set; }
        public string City { get; set; }
        public string Town { get; set; }
        public string BusinessHours { get; set; }
        public string LocationAddress { get; set; }
        //[Longitude]
        public double? Longitude { get; set; }
        //[Latitude]
        public double? Latitude { get; set; }
        public string Memo { get; set; }
        public string Creator { get; set; }
        public DateTime? CreateDateTime { get; set; }
        public string Updator { get; set; }
        public DateTime? UpdateDateTime { get; set; }

        public CreateViewModel()
        {
            LocationGUID = Guid.NewGuid();
            UpdateDateTime = CreateDateTime = DateTime.UtcNow;
            Creator = "Unknow";
        }
    }
}
