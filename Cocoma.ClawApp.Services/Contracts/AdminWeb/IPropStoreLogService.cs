using Cocoma.ClawApp.Business.ViewModels.AdminWeb.PropStoreLog;
using Cocoma.ClawApp.Services.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Services.Contracts.AdminWeb
{
    /// <summary>
    /// 商城道具交換紀錄
    /// </summary>
    public interface IPropStoreLogService
    {
        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        PageResult<PropStoreLogVm> GetList(PropStoreLogSearchVm search);
    }
}
