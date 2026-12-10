using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Constants
{
    public enum ExchangeStatusTypeCode : int
    {
        //準備中
        Prepareing = 0,
        //資料未填
        Cancel = 1,
        //自取未領
        PickUpYouself = 2,
        //已經出貨
        Arrival = 3,
        //寄件退還
        Reject = 4,
        //逾時未領
        Overtime = 5,
        //資料有誤
        DataError = 6,
        //核定取消
        ApprovedCancel = 7,
        //出貨中
        Shippping = 8
    }
}
