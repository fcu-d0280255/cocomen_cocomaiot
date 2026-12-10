using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Constants
{
    public static class SharedRewardStatusCode
    {
        public const int NonDone = 0; //未分潤
        public const int Done = 1;    //已分潤
        public const int NoNeed = 2;  //無須分潤
        public const int ALLFail = 3;    //皆失敗
        public const int UpperFail = 4;    //上層失敗
        public const int DealerFail = 5;    //下層失敗
    }
}
