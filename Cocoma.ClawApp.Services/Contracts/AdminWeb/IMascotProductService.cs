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
    /// 吉祥物內購項目
    /// </summary>
    public interface IMascotProductService
    {
        /// <summary>
        /// List
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        PageResult<MascotProductListVm> GetList(SearchVm search);

        /// <summary>
        /// Create-Save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="userId">user account</param>
        /// <returns></returns>
        Result<string> GetCreateSave(MascotProductDetailVm vmD, string userId);

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id">mascot Id</param>
        /// <returns></returns>
        MascotProductDetailVm GetDetail(Guid id);

        /// <summary>
        /// Edit-Save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="userId">user account</param>
        /// <returns></returns>
        Result<string> GetEditSave(MascotProductDetailVm vmD, string userId);
    }
}
