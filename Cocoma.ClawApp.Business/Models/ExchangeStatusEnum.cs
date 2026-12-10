using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models
{
    public enum ExchangeStatusEnum : int
    {
        [Description("未選擇")]
        None = -1,
        
        [Description("準備中")]
        Prepareing = 0,
        
        [Description("資料未填")]
        Cancel = 1,
        
        [Description("自取未領")]
        PickUpYouself = 2,
        
        [Description("已經出貨")]
        Arrival = 3,
        
        [Description("寄件退還")]
        Reject = 4,
        
        [Description("逾時未領")]
        Overtime = 5,
        
        [Description("資料有誤")]
        DataError = 6,
        
        [Description("核定取消")]
        ApprovedCancel = 7,
        
        [Description("出貨中")]
        Shippping = 8
    }
}
