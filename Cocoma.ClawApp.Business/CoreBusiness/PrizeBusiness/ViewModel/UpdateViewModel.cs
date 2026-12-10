using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel
{
    public class UpdateViewModel
    {
        public Guid GUID { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public IEnumerable<long> ThumbList { get; set; }
        public string Description { get; set; }
        public int Inventory { get; set; }
        public int PrizeClass { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public bool IsBig { get; set; }
        public int ShippingType { get; set; }
        public int KeepDays { get; set; }
        public UpdateViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}
