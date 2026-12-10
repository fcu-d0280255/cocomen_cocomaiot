using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models.Mall
{
    public class MallPrizeOrderRecord : EntityBase
    {
        private Prize _prize;

        public MallPrizeOrderRecord()
        {
            this.Id = Guid.NewGuid().ToString();
            this.ShippingInfo = new Shipping();
        }

        public string PrizeId;
        public string UserId;
        public ExchangeStatusEnum Status;
        public ReceivingWayEnum ReceivingWay;
        public string Memo;
        public Shipping ShippingInfo;
        public DateTime? DueDate;
        public DateTime CreateTime;
        public DateTime? ModifyTime;

        public virtual Prize Prize
        {
            get { return this._prize; }
            set
            {
                if (value != null)
                {
                    this.PrizeId = value.Id;
                }
                this._prize = value;
            }
        }
    }
}
