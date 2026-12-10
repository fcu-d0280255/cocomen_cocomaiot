using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.Client;
using Cocoma.ClawApp.Services.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Services.Contracts.AdminWeb
{
    public interface IClientService
    {
        /// <summary>
        /// list
        /// </summary>
        /// <returns></returns>
        PageResult<ClientListVm> GetList(SearchVm search);

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        ClientDetailVm GetDetail(Guid id);
    }
}
