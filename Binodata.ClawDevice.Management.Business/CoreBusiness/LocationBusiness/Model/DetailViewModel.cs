using Binodata.ClawDevice.Management.Business.CoreBusiness.PhotoBusiness.ViewModel;
using System;
using System.Collections.Generic;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Models
{
    public partial class DetailViewModel
    {
        public long LocationId { get; set; }
        public Guid? LocationGUID { get; set; }
        public string LocationCode { get; set; }
        public string City { get; set; }
        public string Town { get; set; }
        public string LocationAddress { get; set; }
        public Nullable<double> Longitude { get; set; }
        public Nullable<double> Latitude { get; set; }
        public string BusinessHours { get; set; }
        public string ManagerName { get; set; }
        public string Memo { get; set; }
        public DateTime? CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public IEnumerable<Photo> Photos { get; set; }
        public string Telephone { get; set; }
        public int LocationTypeId { get; set; }
        public string LocationType { get; set; }
        public int CityCode { get; set; }
        public int AreaCode { get; set; }
    }
}