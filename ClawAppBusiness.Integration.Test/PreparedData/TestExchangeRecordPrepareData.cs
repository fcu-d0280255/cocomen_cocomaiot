using Binodata.IoT.Library.Helper;
using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClawAppBusiness.Integration.Test.PreparedData
{
    public class TestExchangeRecordPrepareData
    {
        public static Guid TestExangeRecordGuid = Guid.Parse("5A260811-2D71-4513-8E28-134899A7FFF0");
        public static string TestMemberAccount = "0900000000";
        public static Guid TestPrizeGuid = Guid.Parse("1179FD44-4152-43B5-AC18-2A4ED100EED8");
        public static string TestCondition = "單球TESTTTTTTTTTTTT";


        /// <summary>
        /// 新增 兌獎條件
        /// </summary>
        /// <returns></returns>
        public static PrizeRule GetTestPrizeRule()
        {
            PrizeRule prizeRule = new PrizeRule();

            prizeRule.RuleTypeId = 1;
            prizeRule.Condition =TestCondition;

            return prizeRule;
        }

        /// <summary>
        /// 新增 獎品
        /// </summary>
        /// <returns></returns>
        public static Prize GetTestPrize()
        {
            Prize prize = new Prize();

            prize.GUID = TestPrizeGuid;
            prize.PrizeRuleId = GetPrizeRuleId();
            prize.Title = "獎品";
            prize.Name = "單球獎品兌換";
            prize.Inventory = 0;
            prize.AttributeId = 0;
            prize.Publish = false;
            prize.IsBig = false;
            prize.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();

            return prize;
        }

        /// <summary>
        /// 新增 贈獎紀錄
        /// </summary>
        /// <returns></returns>
        public static ExchangeRecord GetTestExchangeRecord()
        {
            ExchangeRecord exchangeRecord = new ExchangeRecord();

            exchangeRecord.GUID = TestExangeRecordGuid;
            exchangeRecord.Account = TestMemberAccount;
            exchangeRecord.PrizeId = GetPrizeId();
            exchangeRecord.Status = 0; // 準備中
            exchangeRecord.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();

            return exchangeRecord;
        }

        public static long GetPrizeRuleId()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                var query = entity.PrizeRule.Where(x => x.Condition == TestCondition).Single();

                return query.PrizeRuleId;
            }
        }


        public static long GetPrizeId()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                var query = entity.Prize.Where(x => x.GUID == TestPrizeGuid).Single();

                return query.Id;
            }
        }
    }
}
