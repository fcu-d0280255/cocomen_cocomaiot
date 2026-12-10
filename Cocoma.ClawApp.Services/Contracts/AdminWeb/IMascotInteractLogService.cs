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
    /// 吉祥物使用者貢獻度記錄
    /// </summary>
    public interface IMascotInteractLogService
    {
        /// <summary>
        /// List
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        PageResult<MascotInteractLogListVm> GetList(SearchVm search);
    }
}
