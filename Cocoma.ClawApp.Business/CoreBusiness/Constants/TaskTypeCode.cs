using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Constants
{
    public enum TaskTypeCode : int
    {
        //升級獎勵
        Upgrade = 0,
        //遊玩次數
        Play = 1,
        //領獎次數
        Exchange = 2,
        //失敗次數      
        Fail = 3
    }
}
