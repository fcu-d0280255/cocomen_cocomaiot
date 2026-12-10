using Binodata.IoT.Cocoma.Entities.EF;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.Client;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Services.AdminWeb
{
    public class ClientService : BaseService<Client>, IClientService
    {
        /// <summary>
        /// service
        /// </summary>
        /// <param name="dbModel">dbModel</param>
        /// <param name="iotDbModel">iotDbModel</param>
        public ClientService(COCOMA_MEMBER_DBEntities dbModel, BINODATA_IOT_COCOMAEntities iotDbModel) : base(dbModel, iotDbModel)
        {

        }

        /// <summary>
        /// List
        /// </summary>
        /// <returns></returns>
        public PageResult<ClientListVm> GetList(SearchVm search)
        {
            var data = DbModel.Client.Where(x => x.ClientGUID != null).Select(x => new ClientListVm
            {
                ClientGUID = (Guid)x.ClientGUID,
                Name = x.Name
            }).ToList();

            if(string.IsNullOrWhiteSpace(search.Sorting))
            {
                search.Sorting = "Name";
            }
            var query = QueryHelper.Sorting(data.AsQueryable(), search.Sorting, search.SortingDesc);
            return QueryHelper.ToPageResult(query, search);
        }

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ClientDetailVm GetDetail(Guid id)
        {
            return DbModel.Client.Where(x => x.ClientGUID == id).Select(x => new ClientDetailVm
            {
                ClientGUID = (Guid)x.ClientGUID,
                Name = x.Name
            }).FirstOrDefault();
        }

        
    }
}
