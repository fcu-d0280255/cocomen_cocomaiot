using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.PropStore;
using Cocoma.ClawApp.Services.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Services.Contracts.AdminWeb
{
    /// <summary>
    /// 商城道具項目
    /// </summary>
    public interface IPropStoreService
    {
        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        PageResult<PropStoreListVm> GetList(SearchVm search);

        /// <summary>
        /// create-save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="userId">user id</param>
        /// <returns></returns>
        Result<string> GetCreateSave(PropStoreDetailVm vmD, string userId);

        /// <summary>
        /// detail
        /// </summary>
        /// <param name="id">prop id</param>
        /// <returns></returns>
        PropStoreDetailVm GetDetail(Guid id);

        /// <summary>
        /// edit-save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="userId">user id</param>
        /// <returns></returns>
        Result<string> GetEditSave(PropStoreDetailVm vmD, string userId);
    }
}
