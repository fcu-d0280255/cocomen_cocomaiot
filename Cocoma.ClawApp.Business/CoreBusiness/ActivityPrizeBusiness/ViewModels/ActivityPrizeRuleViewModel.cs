using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness.ViewModels
{
    public class ActivityPrizeRuleViewModel
    {
        public int Id { get; set; }
        public string TitleName { get; set; }
        public string ActivityPrizeType { get; set; }
        public long ActivityPrizeId { get; set; }
        public string PrizeInfo { get; set; }
        public int Count { get; set; }
    }
}
