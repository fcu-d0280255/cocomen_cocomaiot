using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClawAppBusiness.Integration.Test.PreparedData
{
    public class TestMemberAddressPrepareData
    {
        public static string TestContactName = "Test_Name";
        public static string TestContactPhone = "0925000000";
        public static string TestPostalCode = "108";
        public static string TestContactAddress = "Taipei TEST_Address";


        public static MemberAddress GetMemberCreateAddress()
        {
            MemberAddress memberAddress = new MemberAddress();
            memberAddress.MemberId = TestDepositPrepareData.GetMemberId();
            memberAddress.ContactName = TestContactName;
            memberAddress.ContactPhone = TestContactPhone;
            memberAddress.ContactAddress = TestContactAddress;
            memberAddress.PostalCode = TestPostalCode;
            memberAddress.CreateDateTime = DateTimeZoneNow.GetTaipeiDateTime();
            memberAddress.UpdateDateTime = DateTimeZoneNow.GetTaipeiDateTime();

            return memberAddress;
        }

        public static long GetMemberAddressId()
        {
            using (COCOMA_MEMBER_DBEntities entity = new COCOMA_MEMBER_DBEntities())
            {
                var query = entity.MemberAddress.Where(x => x.ContactAddress == TestContactAddress).Single();

                return query.Id;
            }
        }

    }
}
