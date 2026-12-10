using Cocoma.ClawApp.Business.DBBusiness;
using System;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.CoreBusiness.Constants
{
    public enum CurrencyType : int
    {
        //系統贈點
        SystemPoint = 1,
        //購買獲得次數
        PurchasePoint = 2,
        //晶幣
        CoinPoint = 3,
        // 內購獲得次數
        StorePoint = 4
    }
        //public class CurrencyType
        //{
        //    public long GiftPoint { get; private set; }
        //    public long Cash { get; private set; }
        //    public long CrystalCash { get; private set; }

        //    public CurrencyType()
        //    {
        //        Dictionary<string,long> map = CurrencyRecord.ToDictionary( m => m.Type, m => m.CurrencyId );

        //        GiftPoint = map["贈點"];
        //        Cash = map["現金"];
        //        CrystalCash = map["晶幣"];
        //    }
        //}
}
