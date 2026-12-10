using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels
{
    public class DepositTaskQRCodeRespViewModel
    {
        public string Name { get; set; }
        public string Abbreviation { get; set; }
        public string Category { get; set; }
        public int TypeId { get; set; }
        public string Encode { get; set; }
        public int Deposit { get; set; }
        public string CurrencyType { get; set; }
        public PrizeBundle Bundle { get; set; } = new PrizeBundle
        {
            BundleDesc = null,
            BundleName = null,
            BundleTitle = null,
            Prize = new List<PrizeDetail>()
        };

    }
}
