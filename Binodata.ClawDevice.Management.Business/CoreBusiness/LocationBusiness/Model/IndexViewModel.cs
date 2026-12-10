using System;
using System.ComponentModel.DataAnnotations;
using Binodata.IoT.Library.Format.DateFormat;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Models
{
    public partial class IndexViewModel
    {
        public Guid? LocationGUID { get; set; }
        public string LocationCode { get; set; }
        public string City { get; set; }
        public string Town { get; set; }
        public string ManagerName { get; set; }
        public string ManagerPhone { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{yyyy/MM/dd HH:mm:ss}")]
        public DateTime? CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public string LocationAddress { get; set; }
        public int LocationTypeId { get; set; }
        public string LocationType { get; set; }

        public string CreateDateTimeText
        {
            get { return CreateDateTime.Value.ToYYYYMMDD(); }
        }

        public string UpdateDateTimeText
        {
            get { return UpdateDateTime.Value.ToYYYYMMDD(); }
        }
    }
}