using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Services.Common;

namespace Cocoma.ClawApp.Services.Contracts.AdminWeb
{
    /// <summary>
    /// Beacon管理
    /// </summary>
    public interface IBeaconService
    {
        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        PageResult<BeaconListVm> GetList(SearchVm search);

        /// <summary>
        /// create-save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="userId">user id</param>
        /// <returns></returns>
        Result<string> GetCreateSave(BeaconDetailVm vmD, string userId);

        /// <summary>
        /// detail
        /// </summary>
        /// <param name="id">beacon id</param>
        /// <returns></returns>
        BeaconDetailVm GetDetail(Guid id);

        /// <summary>
        /// edit-save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="userId">user id</param>
        /// <returns></returns>
        Result<string> GetEditSave(BeaconDetailVm vmD, string userId);
    }
}
