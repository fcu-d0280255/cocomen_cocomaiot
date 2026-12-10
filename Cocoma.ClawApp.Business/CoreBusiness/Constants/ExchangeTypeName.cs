using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Constants
{
    public enum ExchangeTypeName : int
    {
        //宅配
        Delivery = 0,
        //自取
        PickUpYouself = 1,
        //超商取貨
        ConvenienceStore = 2,
        //智能櫃
        SmartCabinet = 3,
        //都可
        Both = 4,
        //序號
        SerialNumber = 5

    }
}
