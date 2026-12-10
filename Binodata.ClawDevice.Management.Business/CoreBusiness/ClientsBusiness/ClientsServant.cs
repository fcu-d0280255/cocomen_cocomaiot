using Binodata.ClawDevice.Management.Business.CoreBusiness.Services;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.IoT.Cocoma.Entities.EF;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Helper;
using NLog;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ClientsBusiness
{
    public partial class ClientsServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<Clients> dataAccess = null;
        private ClientQuery clientQuery = null;
        private UserInfo user = null;
        private static string timeZone = null;

        public ClientsServant(UserInfo userInfo)
        {
            user = userInfo;
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            IUnitOfWork unitofWork = factory.GetUnitOfWork<BINODATA_IOT_COCOMAEntities>();
            dataAccess = new GenericDataAccess<Clients>(unitofWork);
            clientQuery = new ClientQuery(unitofWork.GetGenericRepository<Clients>());
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }
        
        /// <summary>
        /// 新增下層營運商的商業邏輯層
        /// 主要對應Controller之 action name 的接口
        /// 由此商業邏輯層去負責統整下層營運商相關功能的邏輯
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        public Optional<string> Add(CreateClientViewModel vm)
        {
            return logger.TryCatch<string>(() =>
            {
                Clients clients = AutoMapperInstance.ConvertModel<CreateClientViewModel, Clients>(vm);
                clients.Creator = clients.Updator = user.Account;
                clients.Layer = user.Layer + 1;
                clients.ParentClientId = user.ClientId;

                dataAccess.Add(clients);
                return Optional<string>.Ok("Client has been inserted");
            });
        }

        public Optional<IPagedList<ClientViewModel>> PageList(int page = 1, int pageSize = 10)
        {
            return logger.TryCatch<IPagedList<ClientViewModel>>(() => {
                IQueryable<Clients> dbms = dataAccess.QueryByCondition(PageListFilter()).OrderBy(x => x.ClientId);
                IPagedList<ClientViewModel> pagedVms = AutoMapperInstance.QueryableToPagedList<Clients, ClientViewModel>(dbms, page, pageSize,
                    (dbm, vm) => {
                        vm.ParentClientName = dbm.Clients2.Name;
                    });
                return Optional<IPagedList<ClientViewModel>>.Ok(pagedVms);
            });
        }

        /// <summary>
        /// 若user為Layer0 秀除了Lay0以外全部
        /// 若user為非Layer0 只秀下層
        /// </summary>
        /// <returns></returns>
        private Expression<Func<Clients, Boolean>> PageListFilter()
        {
            if (user.Layer == 0)
            {
                return x => x.Layer > 0;
            }
            else
            {
                return x => x.ParentClientId == user.ClientId;
            }
        }

        public Optional<string> Delete(Guid guid)
        {
            return logger.TryCatch<string>(() => {
                var clients = clientQuery.SelectByGUID(guid);
                dataAccess.Delete(clients);
                return Optional<string>.Ok("Client has been deleted");
            });

        }

        public Optional<DetailClientViewModel> Detail(Guid guid)
        {
            return logger.TryCatch<DetailClientViewModel>(() => {
                var clients = clientQuery.SelectByGUID(guid);
                var vm = AutoMapperInstance.ConvertModel<Clients, DetailClientViewModel>(clients);
                vm.ParentClientName = clients.Clients2.Name;
                vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.CreateDateTime, timeZone);
                if (vm.UpdateDateTime!=null)
                {
                    vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.UpdateDateTime.Value, timeZone);
                }
                return Optional<DetailClientViewModel>.Ok(vm);
            });
        }

        public Optional<UpdateClientViewModel> Update(Guid guid)
        {
            return logger.TryCatch<UpdateClientViewModel>(() => {
                var clients = clientQuery.SelectByGUID(guid);
                var vm = AutoMapperInstance.ConvertModel<Clients, UpdateClientViewModel>(clients);
                vm.ParentClientName = clients.Clients2.Name;
                return Optional<UpdateClientViewModel>.Ok(vm);
            });

        }

        public Optional<string> Update(UpdateClientViewModel vm)
        {
            return logger.TryCatch<string>(() => {
                var clients = clientQuery.SelectByGUID(vm.ClientGUID);
                var updClients = AutoMapperInstance.ConvertModel<UpdateClientViewModel, Clients>(vm, clients);
                updClients.Updator = user.Account;
                dataAccess.Update(updClients);
                return Optional<string>.Ok("Client has been updated");
            });
        }
        
        public Optional<UpdateClientViewModel> AppendReadOnlyData(UpdateClientViewModel vm)
        {
            return logger.TryCatch<UpdateClientViewModel>(() => {
                var userClient = clientQuery.FindUserClient(user);
                var parentClient = clientQuery.FindParentClient(userClient);
                vm.ParentClientName = parentClient.Name;
                return Optional<UpdateClientViewModel>.Ok(vm);
            });
        }

        public void Dispose()
        {
            if (dataAccess != null)
            {
                dataAccess.Dispose();
            }
        }
    }

    public partial class ClientsServant
    {
        /// <summary>
        /// 檢查全名和暱稱是否與其他資料重複
        /// </summary>
        /// <param name="vm"></param>
        public Optional<ModelStateDictionary> CheckViewModel(CreateClientViewModel vm)
        {
            return logger.CheckViewModel(modelState =>
            {
                CheckNameUsed(modelState, vm.Name);
                CheckAliasUsed(modelState, vm.ClientAliasesName);
            });
        }
        
        /// <summary>
        /// 檢查全名和暱稱是否與其他資料重複
        /// </summary>
        /// <param name="vm"></param>
        public Optional<ModelStateDictionary> CheckViewModel(UpdateClientViewModel vm)
        {
            return logger.CheckViewModel(modelState => {
                var selfClient = clientQuery.SelectByGUID(vm.ClientGUID);
                
                if (vm.Name != selfClient.Name)
                    CheckNameUsed(modelState, vm.Name);

                if (vm.ClientAliasesName != selfClient.ClientAliasesName)
                    CheckAliasUsed(modelState, vm.ClientAliasesName);
            });
        }

        private void CheckNameUsed(ModelStateDictionary modelState, string name)
        {
            if (clientQuery.IsNameUsed(name))
                modelState.AddModelError("Name", "全名已重複");
        }
        private void CheckAliasUsed(ModelStateDictionary modelState, string alias)
        {
            if (clientQuery.IsAliasUsed(alias))
                modelState.AddModelError("ClientAliasesName", "簡稱已重複");
        }
        
        public Optional<ModelStateDictionary> CheckDelete(Guid clientGuid)
        {
            return logger.CheckViewModel(modelState => {
                var selfClient = clientQuery.SelectByGUID(clientGuid);
                if (selfClient.ClientRentSetting != null)
                    modelState.AddModelError("", "其刪除的下層單位，有包含收租，若需要刪除，請先刪除收租，再刪除下層單位。");

                if (selfClient.Managers.Count != 0)
                    modelState.AddModelError("", "其刪除的下層單位，有包含其他子下層單位，若需要刪除，請先刪除所有子下層單位，再刪除下層單位。");

                if (selfClient.Clients1.Count != 0)
                    modelState.AddModelError("", "其刪除的下層單位，有包含下層單位的管理帳號，若需要刪除，請先刪除該下層單位管理者，再刪除下層單位。");
            });
        }
    }
}
