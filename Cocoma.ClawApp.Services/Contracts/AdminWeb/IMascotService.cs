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
    /// 吉祥物管理
    /// </summary>
    public interface IMascotService
    {
        /// <summary>
        /// List
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        PageResult<MascotListVm> GetList(SearchVm search);

        /// <summary>
        /// Create-Save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="userId">user account</param>
        /// <returns></returns>
        Result<string> GetCreateSave(MascotDetailVm vmD, string userId);

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id">mascot Id</param>
        /// <returns></returns>
        MascotDetailVm GetDetail(Guid id);

        /// <summary>
        /// Edit-Save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="userId">user account</param>
        /// <returns></returns>
        Result<string> GetEditSave(MascotDetailVm vmD, string userId);

        #region 共用

        /// <summary>
        /// 入店觸發機率與每日獲得次數
        /// </summary>
        /// <returns></returns>
        List<GuidNameVm> GetMascotDayList();

        /// <summary>
        /// 吉祥物等級表
        /// </summary>
        /// <returns></returns>
        List<GuidNameVm> GetMascotGradeList();

        /// <summary>
        /// 獎品獲得率
        /// </summary>
        /// <returns></returns>
        List<GuidNameVm> GetInteractList();

        #endregion
    }
}
