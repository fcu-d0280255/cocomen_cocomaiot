using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualPrizeBusiness.ViewModels
{
    public class BundleRelationListViewModel
    {
        public long BundleId { get; set; }
        public string BundleTitle { get; set; }
        public string BundleName { get; set; }
        public string BundleDescription { get; set; }
        public List<BundlePrizeDetail> PrizeDetail { get; set; }
    }
    public class BundlePrizeDetail
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public bool IsMain { get; set; }
        public bool Publish { get; set; }
    }
}
