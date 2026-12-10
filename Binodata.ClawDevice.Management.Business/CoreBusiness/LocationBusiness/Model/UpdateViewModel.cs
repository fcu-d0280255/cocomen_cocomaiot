using Binodata.ClawDevice.Management.Business.Attribute;
using Binodata.ClawDevice.Management.Business.CoreBusiness.PhotoBusiness.ViewModel;
using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Models
{
    public partial class UpdateViewModel
    {
        public long LocationId { get; set; }

        public Guid? LocationGUID { get; set; }
        [Required]
        public string LocationCode { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string Town { get; set; }
        [Required]
        public string LocationAddress { get; set; }
        [Longitude]
        public double? Longitude { get; set; }
        [Latitude]
        public double? Latitude { get; set; }
        public string BusinessHours { get; set; }

        public string ManagerName { get; set; }

        public string Memo { get; set; }

        public string Telephone { get; set; }

        public DateTime? UpdateDateTime { get; set; }

        public List<string> ManagerNames { get; set; }

        public IEnumerable<Photo> Photos { get; set; }

        public IEnumerable<long> ThumbList { get; set; }

        public IEnumerable<SelectListItem> LocationTypeList { get; set; }

        public int LocationTypeId { get; set; }

        public UpdateViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}