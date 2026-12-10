using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models
{
    public class MemberBallPocket
    {
        public List<MemberBallPocketItem> Items { get; set; }

        public int TotalAmount
        {
            get { return this.Items != null ? this.Items.Sum(m => m.Amount) : 0; }
        }

        public int GetAmount(string ball_id)
        {
            var ball = this.Items.Where(m => m.Id == ball_id)
                                 .FirstOrDefault();

            return ball != null ? ball.Amount : 0;
        }

        public void Consume(string ball_id, int amount)
        {
            var item = this.Items.Where(m => m.BallId == ball_id)
                                 .FirstOrDefault();

            if (item == null)
                return;

            item.Amount -= amount;
        }
    }
}
