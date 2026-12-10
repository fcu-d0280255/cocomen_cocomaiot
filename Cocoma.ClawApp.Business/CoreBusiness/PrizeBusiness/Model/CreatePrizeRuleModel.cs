using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.Model
{
    public class CreatePrizeRuleModel
    {
        public int RuleTypeId { get; set; }
        public string Condition { get; set; }
        public string ImageFileName { get; set; }
        public string ImageFilePath { get; set; }
    }
}
