using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Constants
{
    public static class OrderStatusTypeCode
    {
        public const int Unpaid = 0; //未付款
        public const int Paid = 1;  //已付款
        public const int Pending = 2;   //待轉帳
        public const int Fail = 3;   //交易失敗
    }
}
