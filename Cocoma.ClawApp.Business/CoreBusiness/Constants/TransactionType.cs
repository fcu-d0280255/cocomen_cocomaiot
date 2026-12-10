using Cocoma.ClawApp.Business.DBBusiness;
using System;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.CoreBusiness.Constants
{
    public enum TransactionType : int
    {
        //系統贈次
        System = 1,
        //購買次數
        Purchase = 2,
        //贈送次數(系統次數)
        GiftSystm = 3,
        //贈送次數(購買次數)
        GiftPurchase = 4,
        //移轉(系統次數)
        TransferSystm = 5,
        //移轉(購買次數)
        TransferPurchase = 6,
        //遊戲(系統次數)
        GameSystm = 7,
        //遊戲(購買次數)
        GamePurchase = 8,
        //移轉(充值預扣)
        TransferReserve = 9,
        //移轉(充值歸還)
        TransferReturn = 10,
        //虛擬遊戲(系統次數)
        VirtualGameSystem = 11,
        //虛擬遊戲(購買次數)
        VirtualGamePurchase = 12,
        //虛擬遊戲(晶幣)
        VirtualGameCoin = 13,
        //虛擬遊戲(內購項目)
        VirtualGameStorePoint = 14,
        //返回貨幣(系統次數)
        RecycleSystem = 15,
        //返回貨幣(購買次數)
        RecyclePurchase = 16,
        //返回貨幣(晶幣)
        RecycleCoin = 17,
        //返回貨幣(內購次數)
        RecycleStorePoint = 18
    }
}
