using Binodata.IoT.Library.Helper;
using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClawAppBusiness.Integration.Test.PreparedData
{
    public class TestBallPocketPrepareData
    {
        public static long GetBallId_111()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                var query = entity.Ball.Where(x => x.BallNumber == 111).Single();

                return query.Id;
            }
        }

        public static long GetBallId_112()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                var query = entity.Ball.Where(x => x.BallNumber == 112).Single();

                return query.Id;
            }
        }
        public static BallPocket GetTestBallPocket_111()
        {
            BallPocket ballPocket = new BallPocket();

            ballPocket.MemberId = TestDepositPrepareData.GetMemberId();
            ballPocket.Ball_Id = GetBallId_111();
            ballPocket.Amount = 3;
            ballPocket.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();
            ballPocket.UpdateDateTime = DateTimeZoneNow.GetTaipeiDateTime();

            return ballPocket;
        }


        public static BallPocket GetTestBallPocket_112()
        {
            BallPocket ballPocket = new BallPocket();

            ballPocket.MemberId = TestDepositPrepareData.GetMemberId();
            ballPocket.Ball_Id = GetBallId_112();
            ballPocket.Amount = 0;
            ballPocket.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();
            ballPocket.UpdateDateTime = DateTimeZoneNow.GetTaipeiDateTime();

            return ballPocket;
        }
    }
}
