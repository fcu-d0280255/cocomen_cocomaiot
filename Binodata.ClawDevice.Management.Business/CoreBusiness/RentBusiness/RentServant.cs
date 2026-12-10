using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.IoT.Cocoma.Entities.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using NLog;
using Binodata.ClawDevice.Management.Business.CoreBusiness.RentBusiness.ViewModel;
using PagedList;
using Binodata.IoT.Library.Utility;
using Binodata.ClawDevice.Management.Business.CoreBusiness.Services;
using System.Linq.Expressions;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using System.Web.Mvc;
using Binodata.IoT.Library.Helper;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.RentBusiness
{
    public partial class RentServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<ClientRentSetting> dataAccess = null;
        private ClientQuery clientQuery = null;
        private RentQuery rentQuery = null;
        private UserInfo user = null;
        private static string timeZone = null;

        public RentServant(UserInfo userInfo)
        {
            user = userInfo;
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            IUnitOfWork unitofWork = factory.GetUnitOfWork<BINODATA_IOT_COCOMAEntities>();
            dataAccess = new GenericDataAccess<ClientRentSetting>(unitofWork);
            clientQuery = new ClientQuery(unitofWork.GetGenericRepository<Clients>());
            rentQuery = new RentQuery(unitofWork.GetGenericRepository<ClientRentSetting>());
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }

        public Optional<CreateRentViewModel> Add()
        {
            return logger.TryCatch<CreateRentViewModel>(() => {
                var vm = AppendReadOnlyData(new CreateRentViewModel());
                return Optional<CreateRentViewModel>.Ok(vm);
            });
        }

        public Optional<string> Add(CreateRentViewModel vm)
        {
            return logger.TryCatch<string>(() => {
                ClientRentSetting rent = AutoMapperInstance.ConvertModel<CreateRentViewModel, ClientRentSetting>(vm);

                var client = clientQuery.SelectByGUID(vm.ClientGuid);
                rent.ClientId = client.ClientId;

                dataAccess.Add(rent);
                return Optional<string>.Ok("Client has been inserted");
            });
        }
        
        public Optional<IPagedList<RentViewModel>> PageList(int page = 1, int pageSize = 10)
        {
            return logger.TryCatch<IPagedList<RentViewModel>>(() =>
            {
                IQueryable<ClientRentSetting> dbms = dataAccess.QueryByCondition(PageListFilter()).OrderBy(x => x.ClientId);
                IPagedList<RentViewModel> pagedVms = AutoMapperInstance.QueryableToPagedList<ClientRentSetting, RentViewModel>(dbms, page, pageSize,
                    (dbm, vm)=> {
                        vm.Name = dbm.Clients.Name;
                        vm.NickName = dbm.Clients.ClientAliasesName;
                        vm.Guid = dbm.Clients.ClientGUID.Value;
                    });
                return Optional<IPagedList<RentViewModel>>.Ok(pagedVms);
            });
        }
        
        private Expression<Func<ClientRentSetting, Boolean>> PageListFilter()
        {
            return x => true;
        }

        public Optional<DetailRentViewModel> Detail(Guid guid)
        {
            return logger.TryCatch<DetailRentViewModel>(() => {
                var rent = rentQuery.SelectByGUID(guid);
                var vm = AutoMapperInstance.ConvertModel<ClientRentSetting, DetailRentViewModel>(rent);
                vm.Name = rent.Clients.Name;
                vm.NickName = rent.Clients.ClientAliasesName;
                vm.Guid = rent.Clients.ClientGUID.Value;
                if (vm.UpdateDateTime!=null)
                {
                    vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.UpdateDateTime.Value, timeZone); ;
                }
                return Optional<DetailRentViewModel>.Ok(vm);
            });
        }

        public Optional<UpdateRentViewModel> Update(Guid guid)
        {
            return logger.TryCatch<UpdateRentViewModel>(() => {
                var dbm = rentQuery.SelectByGUID(guid);
                var vm = AutoMapperInstance.ConvertModel<ClientRentSetting, UpdateRentViewModel>(dbm);
                vm.Guid = guid;
                vm = AppendReadOnlyData(vm);
                return Optional<UpdateRentViewModel>.Ok(vm);
            });
        }

        public Optional<string> Update(UpdateRentViewModel vm)
        {
            return logger.TryCatch<string>(() => {
                var oldDbm = rentQuery.SelectByGUID(vm.Guid);
                var updDbm = AutoMapperInstance.ConvertModel<UpdateRentViewModel, ClientRentSetting>(vm, oldDbm);
                dataAccess.Update(updDbm);
                return Optional<string>.Ok("Update Success");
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

    public partial class RentServant
    {
        public Optional<CreateRentViewModel> AddInvalid(CreateRentViewModel vm)
        {
            return logger.TryCatch<CreateRentViewModel>(() => {
                vm = AppendReadOnlyData(vm);
                return Optional<CreateRentViewModel>.Ok(vm);
            });
        }

        public Optional<UpdateRentViewModel> UpdateInvalid(UpdateRentViewModel vm)
        {
            return logger.TryCatch<UpdateRentViewModel>(() => {
                vm = AppendReadOnlyData(vm);
                return Optional<UpdateRentViewModel>.Ok(vm);
            });
        }

        private CreateRentViewModel AppendReadOnlyData(CreateRentViewModel vm)
        {
            var userClient = clientQuery.FindUserClient(user);
            var usserChildClients = clientQuery.FindChildClients(userClient, child => child.ClientRentSetting == null);
            var clientsSelectList = usserChildClients.Select(childClient => new SelectListItem()
            {
                Value = childClient.ClientGUID.ToString(),
                Text = childClient.Name
            });
            vm.ClientsSelectList = clientsSelectList;
            return vm;
        }

        private UpdateRentViewModel AppendReadOnlyData(UpdateRentViewModel vm)
        {
            var client = clientQuery.SelectByGUID(vm.Guid);
            vm.Name = client.Name;
            vm.NickName = client.ClientAliasesName;
            return vm;
        }
        
    }


}
