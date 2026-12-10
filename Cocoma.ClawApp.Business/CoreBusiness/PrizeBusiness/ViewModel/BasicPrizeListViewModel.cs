using System;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.Member.Entities;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel
{
    public class BasicPrizeListViewModel
    {
        public long Id { get; set; }
        public Guid Guid { get; set; }
        public long PrizeRuleId { get; set; }
        public Guid ClinetGUID { get; set; }
        public bool IsAudit { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Inventory { get; set; }
        public int AttributeId { get; set; }
        public bool Publish { get; set; }
        public bool IsBig { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public virtual PrizeAttribute PrizeAttribute { get; set; }
        public virtual PrizeRule PrizeRule { get; set; }
    }
}
