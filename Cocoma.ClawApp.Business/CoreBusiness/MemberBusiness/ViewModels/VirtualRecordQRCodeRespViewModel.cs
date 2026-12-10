using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels
{
    public class VirtualRecordQRCodeRespViewModel
    {
        public string Name { get; set; }
        public string Abbreviation { get; set; }
        public string Category { get; set; }
        public int TypeId { get; set; }
        public string Encode { get; set; }
        public string PrizeName { get; set; }
        public string DueDateTime { get; set; }
        public string Description { get; set; }
        public PrizeBundle Bundle { get; set; }
    }

    public class PrizeDetail
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public Guid Guid { get; set; }
        public string PicUrl { get; set; }
    }

    public class PrizeBundle
    {
        public string BundleTitle { get; set; }
        public string BundleName { get; set; }
        public string BundleDesc { get; set; }
        public List<PrizeDetail> Prize { get; set; }
    }
}
