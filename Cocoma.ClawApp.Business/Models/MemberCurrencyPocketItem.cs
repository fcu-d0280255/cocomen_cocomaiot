using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Cocoma.ClawApp.Business.Models
{
    public class MemberCurrencyPocketItem : EntityBase
    {
        public string MemberId { get; set; }
        public CurrencyType Category { get; set; }
        public int Amount { get; set; }
    }
}