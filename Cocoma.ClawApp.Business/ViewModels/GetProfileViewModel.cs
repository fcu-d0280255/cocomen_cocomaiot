
using Cocoma.ClawApp.Business.CoreBusiness.APPVersionBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using System;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.ViewModels
{
    public class GetProfileViewModel
    {
        public string Account { get; set; }
        public int? Gender { get; set; }
        public string Name { get; set; }
        public string NickName { get; set; }
        public string BirthDay { get; set; }
        public int Lvl { get; set; }
        public int TotalDeposit { get; set; }
        public int CoinDeposit { get; set; }
        public int BallCount { get; set; }
        public int MessageCount { get; set; }
        public string CreateDateTime { get; set; }
        public string UpdateDateTime { get; set; }
        public int? Status { get; set; }
        public string photo { get; set; }
        public Guid ActivityPrizeGUID { get; set; }
        public int NoDataAmount { get; set; }
        public int ChattingUnRead { get; set; }
        public bool HasGotDailyFreeDeposit { get; set; }
        public APPVersionsViewModel APPVersion { get; set; }
        public TouchRemindViewModel TouchRemind { get; set; }
    }
}
