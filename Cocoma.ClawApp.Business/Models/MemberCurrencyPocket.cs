using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models
{
    public class MemberCurrencyPocket
    {
        public List<MemberCurrencyPocketItem> Items { get; set; }

        public int TotalAmount
        {
            get
            {
                if (this.Items == null || this.Items.Count == 0)
                    return 0;

                return this.Items.Where(m => m.Category != CurrencyType.CoinPoint)
                                 .Sum(m => m.Amount);
            }
        }

        public int GetAmount(CurrencyType category)
        {
            var item = this.Items.Where(m => m.Category == category)
                                 .FirstOrDefault();

            return item != null ? item.Amount : 0;
        }

        public void Consume(CurrencyType category, int amount)
        {
            var item = this.Items.Where(m => m.Category == category)
                                 .FirstOrDefault();

            if (item == null)
                return;

            item.Amount -= amount;
        }
    }
}
