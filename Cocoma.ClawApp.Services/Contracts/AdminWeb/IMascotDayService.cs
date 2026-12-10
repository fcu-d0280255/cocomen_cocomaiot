using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotDay;
using Cocoma.ClawApp.Services.Common;

namespace Cocoma.ClawApp.Services.Contracts.AdminWeb
{
    /// <summary>
    /// 入店觸發機率與每日獲得次數設定
    /// </summary>
    public interface IMascotDayService
    {
        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        PageResult<MascotDayListVm> GetList(SearchVm search);

        /// <summary>
        /// create-save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="account">Account</param>
        /// <returns></returns>
        Result<string> GetCreateSave(MascotDayDetailVm vmD, string account);

        /// <summary>
        /// detail
        /// </summary>
        /// <param name="id">day id</param>
        /// <returns></returns>
        MascotDayDetailVm GetDetail(Guid id);

        /// <summary>
        /// edit-save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="account">Account</param>
        /// <returns></returns>
        Result<string> GetEditSave(MascotDayDetailVm vmD, string account);
    }
}
