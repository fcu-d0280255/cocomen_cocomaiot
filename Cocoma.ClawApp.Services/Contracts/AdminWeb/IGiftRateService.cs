using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Services.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Services.Contracts.AdminWeb
{
    /// <summary>
    /// 獎品獲得率
    /// </summary>
    public interface IGiftRateService
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="search">search 參數</param>
        /// <returns></returns>
        PageResult<GiftRateListVm> GetList(SearchVm search);

        /// <summary>
        /// Detail-Create用
        /// </summary>
        /// <returns></returns>
        GiftRateDetailVm GetDetail();

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id">Interact編號</param>
        /// <returns></returns>
        GiftRateDetailVm GetDetail(Guid id);

        /// <summary>
        /// edit save
        /// </summary>
        /// <param name="vms">參數</param>
        /// <param name="userId">user</param>
        /// <returns></returns>
        Result<string> GetCreateSave(GiftRateDetailVm vms, string userId);

        /// <summary>
        /// edit save
        /// </summary>
        /// <param name="vms">參數</param>
        /// <param name="userId">user</param>
        /// <returns></returns>
        Result<string> GetEditSave(GiftRateDetailVm vms, string userId);
    }
}
