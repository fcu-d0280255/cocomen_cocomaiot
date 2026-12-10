using Cocoma.ClawApp.Business.DBBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;

namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness
{
    /// <summary>
    /// 所有 獎品資料驗證邏輯 服務
    /// </summary>
    public static class PrizeValidServant
    {
        /// <summary>
        /// 是否已經存在
        /// </summary>
        /// <param name="PrizeRuleId"></param>
        /// <returns></returns>
        public static bool Any(int PrizeRuleId)
        {
            return PrizeRecord.Any(m => m.PrizeRuleId == PrizeRuleId);
        }

        /// <summary>
        /// 是否有重複的獎項名稱(Attribute)
        /// </summary>
        /// <param name="PrizeTitle"></param>
        /// <returns></returns>
        public static bool AnyTitle(string PrizeTitle)
        {
            return PrizeRecord.Any(m => m.Title == PrizeTitle);
        }

        /// <summary>
        /// 是否有重複的獎品名稱(Attribute)
        /// </summary>
        /// <param name="PrizeName"></param>
        /// <returns></returns>
        public static bool AnyName(string PrizeName)
        {
            return PrizeRecord.Any(m => m.Name == PrizeName);
        }

        /// <summary>
        /// 是否有重複的獎項名稱(Controller)
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        public static bool IsTitleRepeat(UpdateViewModel vm)
        {
            return PrizeRecord.Any(m => m.GUID != vm.GUID && m.Title == vm.Title);
        }

        /// <summary>
        /// 是否有重複的獎品名稱(Controller)
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        public static bool IsNameRepeat(UpdateViewModel vm)
        {
            return PrizeRecord.Any(m => m.GUID != vm.GUID && m.Name == vm.Name);
        }
    }
}
