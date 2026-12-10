using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;

namespace Cocoma.ClawApp.Services.Contracts.AdminWeb
{
    /// <summary>
    /// 店家管理
    /// </summary>
    public interface IStoreLocationService
    {
        /// <summary>
        /// List
        /// </summary>
        /// <returns></returns>
        List<StoreLocationVm> GetList();

        /// <summary>
        /// 取得未指定吉祥物的店家
        /// </summary>
        /// <param name="id">mascotId</param>
        /// <returns></returns>
        List<StoreLocationVm> GetMascotList(Guid? id);

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id">guid</param>
        /// <returns></returns>
        StoreLocationVm GetDetail(Guid id);
    }
}
