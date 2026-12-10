using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotGiftPrize;
using Cocoma.ClawApp.Services.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Cocoma.ClawApp.Services.Contracts.AdminWeb
{
    /// <summary>
    /// 隨機贈品管理 IService
    /// </summary>
    public interface IMascotGiftPrizeService
    {
        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        PageResult<MascotGiftPrizeListVm> GetList(SearchVm search);

        /// <summary>
        /// 建立實體獎項
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="account">Account</param>
        /// <returns></returns>
        Result<string> GetCreateSave(MascotGiftPrizeDetailVm vmD, string account);

        /// <summary>
        /// 建立虛擬獎項
        /// </summary>
        /// <param name="vmD"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        Result<string> GetVirtualCreateSave(MascotGiftVirtualPrizeDetailVm vmD, string account);

        /// <summary>
        /// 實體獎的 detail
        /// </summary>
        /// <param name="id">day id</param>
        /// <returns></returns>
        MascotGiftPrizeDetailVm GetDetail(Guid id);

        /// <summary>
        /// 虛擬獎的 detail
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        MascotGiftVirtualPrizeDetailVm GetVirtualDetail(Guid id);

        /// <summary>
        /// 編輯 實體獎項
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="account">Account</param>
        /// <returns></returns>
        Result<string> GetEditSave(MascotGiftPrizeDetailVm vmD, string account);

        /// <summary>
        /// 編輯 虛擬獎項
        /// </summary>
        /// <param name="vmD"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        Result<string> GetVirtualEditSave(MascotGiftVirtualPrizeDetailVm vmD, string account);

        /// <summary>
        /// 取得目前機率總合
        /// </summary>
        /// <returns></returns>
        int GetGiftRateAmount();
    }
}
