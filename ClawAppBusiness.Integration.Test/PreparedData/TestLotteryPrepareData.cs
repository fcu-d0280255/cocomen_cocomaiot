using Binodata.IoT.Library.Helper;
using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClawAppBusiness.Integration.Test.PreparedData
{
    public class TestLotteryPrepareData
    {
        public static Guid lotteryGUID = Guid.Parse("B5C7F8D4-B621-4EB4-8479-09A5A1AF56E1");


        public static LotteryManagement GetTestLottery()
        {
            LotteryManagement lottery = new LotteryManagement();

            lottery.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();
            lottery.GUID = lotteryGUID;
            lottery.Value = "13,40,39,5,20,1";

            return lottery;
        }

        public static LotteryPocket GetTestLotteryPocket()
        {
            LotteryPocket lotteryPocket = new LotteryPocket();

            lotteryPocket.StatusId = 0;
            lotteryPocket.MemberId = TestDepositPrepareData.GetMemberId();
            lotteryPocket.Value = "13,1,2,3,4,-5";
            lotteryPocket.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();

            return lotteryPocket;
        }


        public static long GetLotteryPocketId()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                var query = entity.LotteryPocket.Where(x => x.Value == "13,1,2,3,4,-5").Single();

                return query.Id;
            }
        }
    }
}
