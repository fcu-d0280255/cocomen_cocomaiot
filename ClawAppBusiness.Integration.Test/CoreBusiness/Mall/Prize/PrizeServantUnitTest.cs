using System;
using System.Transactions;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.Prize;
using Cocoma.ClawApp.Business.Models;
using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall.Prize;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.Mall.Prize
{
    [TestClass]
    public class PrizeServantUnitTest
    {
        static PrizeCreateRequest _PrizeCreateRequest_NonVoucher = new PrizeCreateRequest()
        {
            Name = "任天堂 Nintendo Switch 主機",
            Description = "電視遊樂器",
            Specification = "尺寸：寬102×長239ｘ高13.9mm 重量：約297g 畫面：電容方式點觸螢幕／6.2寸液晶／1280×720解析度 CPU/GPU：NVIDIA Tegra 記憶體：32GB 內置電池：鋰離充電池／電池容量 4310mAh 電池續航：約2.5～6.5小時 充電時間：約3小時 ※顏色隨機，若遇缺/斷貨保留更換贈品之權利",
            Inventory = 2,
            IsPublic = true,
            ExpirationDays = 30,
            RestrictedReceivingWay = ReceivingWayEnum.All,
            IsVoucher = false,
            Price = 10000,
            ExtraFee = 100
        };
        static PrizeCreateRequest _PrizeCreateRequest_Voucher = new PrizeCreateRequest()
        {
            Name = "小比布偶",
            Description = "小比：來自樂芙利王國，象徵活潑、勇敢的貓王子。",
            Specification = "",
            Inventory = 50,
            IsPublic = true,
            ExpirationDays = 30,
            RestrictedReceivingWay = ReceivingWayEnum.All,
            IsVoucher = true,
            Price = 500,
            ExtraFee = 50
        };
        static PrizeEditRequest _PrizeEditRequest_NonVoucher = new PrizeEditRequest()
        {
            Name = "任天堂 Nintendo Switch 主機",
            Description = "電視遊樂器",
            Specification = "尺寸：寬102×長239ｘ高13.9mm 重量：約297g 畫面：電容方式點觸螢幕／6.2寸液晶／1280×720解析度 CPU/GPU：NVIDIA Tegra 記憶體：32GB 內置電池：鋰離充電池／電池容量 4310mAh 電池續航：約2.5～6.5小時 充電時間：約3小時 ※顏色隨機，若遇缺/斷貨保留更換贈品之權利",
            Inventory = 2,
            IsPublic = true,
            ExpirationDays = 40,
            RestrictedReceivingWay = ReceivingWayEnum.SelfPickUp,
            Price = 10000,
            ExtraFee = 100
        };
        static PrizeEditRequest _PrizeEditRequest_Voucher = new PrizeEditRequest()
        {
            Name = "小比布偶",
            Description = "小比：來自樂芙利王國，象徵活潑、勇敢的貓王子。",
            Specification = "",
            Inventory = 50,
            IsPublic = false,
            ExpirationDays = 40,
            RestrictedReceivingWay = ReceivingWayEnum.Shipping,
            Price = 500,
            ExtraFee = 50
        };
        static PrizeExchangeRequest _PrizeExchangeRequest_NonVoucher = new PrizeExchangeRequest() {
            IsVoucher = false,
            ReceivingWay = ReceivingWayEnum.SelfPickUp,
            ShippingInfo = new ShippingRequest()
            {
                ContactName = "AAA",
                ContactPhone = "0487",
                ContactAddress = "BBB",
                PostalCode = "404"
            }
        };
        static PrizeExchangeRequest _PrizeExchangeRequest_Voucher = new PrizeExchangeRequest()
        {
            IsVoucher = true,
            ReceivingWay = ReceivingWayEnum.Shipping,
            ShippingInfo = new ShippingRequest()
            {
                ContactName = "AAA",
                ContactPhone = "0487",
                ContactAddress = "BBB",
                PostalCode = "404"
            }
        };

        [TestMethod]
        public void PrizeServant_Create_NonVoucher()
        {
            PrizeCreateRequest request;

            request = PrizeServantUnitTest._PrizeCreateRequest_NonVoucher;
            using (TransactionScope scope = new TransactionScope())
            using (PrizeServant prize_servant = new PrizeServant())
            {
                bool expected = true;
                var actual = prize_servant.Create(request, null);

                Assert.AreEqual(expected, actual);
            }
        }

        [TestMethod]
        public void PrizeServant_Create_Voucher()
        {
            PrizeCreateRequest request;

            request = PrizeServantUnitTest._PrizeCreateRequest_Voucher;
            using (TransactionScope scope = new TransactionScope())
            using (PrizeServant prize_servant = new PrizeServant())
            {
                bool expected = true;
                var actual = prize_servant.Create(request, null);

                Assert.AreEqual(expected, actual);
            }
        }

        [TestMethod]
        public void PrizeServant_Update_NonVoucher()
        {
            PrizeCreateRequest create_request;
            PrizeEditRequest edit_request;

            create_request = PrizeServantUnitTest._PrizeCreateRequest_NonVoucher;
            edit_request = PrizeServantUnitTest._PrizeEditRequest_NonVoucher;
            using (TransactionScope scope = new TransactionScope())
            using (PrizeServant prize_servant = new PrizeServant())
            {
                bool expected = true;
                var create_result = prize_servant.Create(create_request, null);
                if (!create_result)
                    Assert.AreEqual(expected, create_result);

                var prize = create_result.Value.Prize;
                edit_request.Id = prize.Id;
                edit_request.ThumbnailIndex = prize.ThumbnailIndex;
                var update_result = prize_servant.Edit(edit_request, null);

                Assert.AreEqual(expected, update_result);
            }
        }

        [TestMethod]
        public void PrizeServant_Update_Voucher()
        {
            PrizeCreateRequest create_request;
            PrizeEditRequest edit_request;

            create_request = PrizeServantUnitTest._PrizeCreateRequest_Voucher;
            edit_request = PrizeServantUnitTest._PrizeEditRequest_Voucher;
            using (TransactionScope scope = new TransactionScope())
            using (PrizeServant prize_servant = new PrizeServant())
            {
                bool expected = true;
                var create_result = prize_servant.Create(create_request, null);
                if (!create_result)
                    Assert.AreEqual(expected, create_result);

                var prize = create_result.Value.Prize;
                edit_request.Id = prize.Id;
                edit_request.ThumbnailIndex = prize.ThumbnailIndex;
                var update_result = prize_servant.Edit(edit_request, null);

                Assert.AreEqual(expected, update_result);
            }
        }

        [TestMethod]
        public void PrizeServant_Exchange_NonVoucher()
        {
            PrizeCreateRequest create_request;
            PrizeExchangeRequest exchange_request;

            create_request = PrizeServantUnitTest._PrizeCreateRequest_NonVoucher;
            exchange_request = PrizeServantUnitTest._PrizeExchangeRequest_NonVoucher;
            using (TransactionScope scope = new TransactionScope())
            using (PrizeServant prize_servant = new PrizeServant())
            {
                bool expected = true;
                var create_result = prize_servant.Create(create_request, null);
                if (!create_result)
                    Assert.AreEqual(expected, create_result);

                var prize = create_result.Value.Prize;
                exchange_request.PrizeId = prize.Id;
                var exchange_result = prize_servant.Exchange(exchange_request, new Member() { Id = "0912088971" });

                Assert.AreEqual(expected, exchange_result);
            }
        }

        [TestMethod]
        public void PrizeServant_Exchange_Voucher()
        {
            PrizeCreateRequest create_request;
            PrizeExchangeRequest exchange_request;

            create_request = PrizeServantUnitTest._PrizeCreateRequest_Voucher;
            exchange_request = PrizeServantUnitTest._PrizeExchangeRequest_Voucher;
            using (TransactionScope scope = new TransactionScope())
            using (PrizeServant prize_servant = new PrizeServant())
            {
                bool expected = true;
                var create_result = prize_servant.Create(create_request, null);
                if (!create_result)
                    Assert.AreEqual(expected, create_result);

                var result = create_result.Value;
                exchange_request.PrizeId = result.Prize.Id;
                var exchange_result = prize_servant.Exchange(exchange_request, new Member() { Id = "0912088971" });

                Assert.AreEqual(expected, exchange_result);
            }
        }
    }
}
