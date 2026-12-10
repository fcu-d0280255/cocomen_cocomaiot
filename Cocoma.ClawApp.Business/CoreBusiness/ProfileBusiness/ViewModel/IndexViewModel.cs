
using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness.ViewModel
{
    public partial class IndexViewModel
    {
        public long MemberId { get; set; }
        public Guid MemberGuid { get; set; }
        public string Account { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public DateTime? BirthDay { get; set; }
        public int CumNum { get; set; }
        public int SystemPoint { get; set; }
        public int PurchasePoint { get; set; }
        public int CoinPoint { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public int Status { get; set; }
        public string StatusName
        {
            get { return Status == 0 ? "一般" : "進階"; }
        }

        public int Lvl
        {
            get
            {
                return ProfileServant.GetLvlByCumNum(CumNum).Lvl;
            }
        }
        public int BallUpper
        {
            get
            {
                return ProfileServant.GetLvlByCumNum(CumNum).BallUpper;
            }
        }
    }
}
