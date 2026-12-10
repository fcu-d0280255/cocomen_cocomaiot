using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Binodata.ClawDevice.Management.Business.Attribute;
using Binodata.IoT.Library.Helper;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Models
{
    public partial class CreateViewModel
    {
        [Required]
        [System.Web.Mvc.Remote("HasLocationCode", "Location")]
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

        public DateTime? CreateDateTime { get; set; }

        public DateTime? UpdateDateTime { get; set; }
        public Guid? LocationGUID { get; set; }

        public IEnumerable<long> ThumbList { get; set; }

        public IEnumerable<SelectListItem> LocationTypeList { get; set; }
        
        public int LocationTypeId { get; set; }
    }

    /// <summary>
    /// helper 屬性
    /// </summary>
    public partial class CreateViewModel
    {
        public CreateViewModel()
        {
            UpdateDateTime = CreateDateTime = DateTime.UtcNow;
            LocationGUID = Guid.NewGuid();
        }

        public List<string> ManagerNames { get; set; }
    }
}