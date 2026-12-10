using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.Prize;
using Cocoma.ClawApp.Services.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Services.Contracts.AdminWeb
{
    /// <summary>
    /// 贈品資料 IService
    /// </summary>
    public interface IPrizeService
    {
        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        PageResult<PrizeListVm> GetList(SearchVm search);

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id">贈品編號 GUID</param>
        /// <returns>贈品資料 Detail</returns>
        PrizeDetailVm GetDetail(Guid id);
    }
}
