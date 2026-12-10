using AutoMapper;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ClientsBusiness.ViewModels;
using Binodata.ClawDevice.Management.Business.CoreBusiness.CommTaskLogBusiness.ViewModels;
using Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels;
using Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels.api;
using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Model;
using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Models;
using Binodata.ClawDevice.Management.Business.CoreBusiness.RentBusiness.ViewModel;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using Binodata.IoT.Cocoma.Entities.EF;
using Cocoma.Member.Entities;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business
{
    public class AutoMapperInstance
    {
        /// <summary>
        /// Mapper config
        /// </summary>
        private static MapperConfiguration config = null;

        /// <summary>
        /// 
        /// </summary>
        private static void InitAutoMapperConfig()
        {
            if (null == config)
            {
                config = new MapperConfiguration(cfg =>
                {
                    //Devices
                    cfg.CreateMap<Devices, DeviceWebViewModel>();
                    cfg.CreateMap<CreateDeviceViewModel, Devices>();
                    cfg.CreateMap<Devices, DetailDeviceViewModel>();
                    cfg.CreateMap<Devices, UpdateDeviceViewModel>();
                    cfg.CreateMap<UpdateDeviceViewModel, Devices>();
                    cfg.CreateMap<AddDeviceViewModel, Devices>();
                    cfg.CreateMap<Devices, DeviceViewModel>().ForMember(x => x.LocationGuid, y => y.MapFrom(s => s.StoreLocations.LocationGUID));
                    cfg.CreateMap<Devices, DeviceLocationsViewModel>();

                    //Device Location
                    cfg.CreateMap<StoreLocations, DeviceLocationViewModel>();
                    cfg.CreateMap<Managers, DeviceStoreManager>();
                    cfg.CreateMap<StoreLocations, CocoMachineSite>();
                    cfg.CreateMap<StoreLocations, UpdateViewModel>();
                    cfg.CreateMap<StoreLocations, DetailViewModel>();
                    cfg.CreateMap<StoreLocations, IndexViewModel>();
                    cfg.CreateMap<StoreLocations, CoreBusiness.LocationBusiness.Models.CreateViewModel>();
                    cfg.CreateMap<CoreBusiness.LocationBusiness.Models.CreateViewModel, StoreLocations>();
                    cfg.CreateMap<UpdateViewModel, StoreLocations>();
                    cfg.CreateMap<StoreLocations, CocoMachineSiteViewModel>();
                    cfg.CreateMap<StoreLocations, CocoMachineSiteDetailViewModel>();
                    cfg.CreateMap<StoreLocations, CocoMachineSiteListViewModel>();
                    cfg.CreateMap<StoreLocations, CocoMachineSiteSearchListViewModel>();

                    //下層單位
                    cfg.CreateMap<CreateClientViewModel, Clients>();
                    cfg.CreateMap<Clients, ClientViewModel>();
                    cfg.CreateMap<Clients, DetailClientViewModel>();
                    cfg.CreateMap<Clients, UpdateClientViewModel>();
                    cfg.CreateMap<UpdateClientViewModel, Clients>();
                    //下層單位帳號
                    cfg.CreateMap<CreateClientManagerViewModel, Managers>();
                    cfg.CreateMap<Managers, ClientManagerViewModel>();
                    cfg.CreateMap<Managers, DetailClientManagerViewModel>();
                    cfg.CreateMap<Managers, UpdateClientManagerViewModel>();
                    cfg.CreateMap<UpdateClientManagerViewModel, Managers>();
                    //收租
                    cfg.CreateMap<CreateRentViewModel, ClientRentSetting>();
                    cfg.CreateMap<ClientRentSetting, RentViewModel>();
                    cfg.CreateMap<ClientRentSetting, DetailRentViewModel>();
                    cfg.CreateMap<ClientRentSetting, UpdateRentViewModel>();
                    cfg.CreateMap<UpdateRentViewModel, ClientRentSetting>();
                    //Picture
                    cfg.CreateMap<CoreBusiness.PhotoBusiness.ViewModel.CreateViewModel, Binodata.IoT.Cocoma.Entities.EF.Picture>();
                    //CommTask
                    cfg.CreateMap<CommTask, CommTaskViewModel>();
                });
            }
        }

        /// <summary>
        /// get auto mapper only one config in dal layer
        /// </summary>
        /// <returns>MapperConfiguration config object</returns>
        public static MapperConfiguration GetAutoMapperConfigInstance()
        {
            if (null == config)
            {
                InitAutoMapperConfig();
            }

            return config;
        }

        /// <summary>
        /// 適合更新資料
        /// </summary>
        /// <typeparam name="From"></typeparam>
        /// <typeparam name="To"></typeparam>
        /// <param name="source"></param>
        /// <param name="destination"></param>
        /// <returns></returns>
        public static To ConvertModel<From, To>(From source, To destination)
        {
            var config = AutoMapperInstance.GetAutoMapperConfigInstance();
            IMapper mapper = config.CreateMapper();
            return mapper.Map<From, To>(source, destination);
        }

        /// <summary>
        /// 適合新增和查詢資料
        /// </summary>
        /// <typeparam name="From"></typeparam>
        /// <typeparam name="To"></typeparam>
        /// <param name="source"></param>
        /// <returns></returns>
        public static To ConvertModel<From, To>(From source)
        {
            var config = AutoMapperInstance.GetAutoMapperConfigInstance();
            IMapper mapper = config.CreateMapper();
            return mapper.Map<From, To>(source);
        }

        /// <summary>
        /// 查詢換頁用
        /// </summary>
        /// <typeparam name="M">Model</typeparam>
        /// <typeparam name="VM">ViewModel</typeparam>
        /// <param name="dbms"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static IPagedList<VM> QueryableToPagedList<M, VM>(IQueryable<M> dbms, int page, int pageSize)
        {
            IPagedList<M> pagedDbms = dbms.ToPagedList(page, pageSize);
            IEnumerable<VM> vms = AutoMapperInstance.ConvertModel<IEnumerable<M>, IEnumerable<VM>>(pagedDbms);
            IPagedList<VM> pagedVms = new StaticPagedList<VM>(vms, pagedDbms.GetMetaData());
            return pagedVms;
        }

        public static IPagedList<VM> QueryableToPagedList<M, VM>(IQueryable<M> dbms, int page, int pageSize, Action<M, VM> extraMapping)
        {
            IPagedList<M> pagedDbms = dbms.ToPagedList(page, pageSize);
            IEnumerable<VM> vms = pagedDbms.Select(dbm =>
            {
                var vm = AutoMapperInstance.ConvertModel<M, VM>(dbm);
                extraMapping(dbm, vm);
                return vm;
            });
            IPagedList<VM> pagedVms = new StaticPagedList<VM>(vms, pagedDbms.GetMetaData());
            return pagedVms;
        }

        public static IEnumerable<VM> QueryableToIEnumerable<M, VM>(IQueryable<M> dbms, Action<M, VM> extraMapping)
        {
            var dbEumerable = dbms.ToList();
            IEnumerable<VM> vms = dbEumerable.Select(dbm =>
            {
                var vm = AutoMapperInstance.ConvertModel<M, VM>(dbm);
                extraMapping(dbm, vm);
                return vm;
            }).ToList();

            return vms;
        }

        public static List<To> ConvertList<From, To>(IQueryable<From> query, Action<From, To> extraMapping)
        {
            List<From> dbms = query.ToList();
            IEnumerable<To> vms = dbms.Select(dbm =>
            {
                var vm = AutoMapperInstance.ConvertModel<From, To>(dbm);
                extraMapping(dbm, vm);
                return vm;
            });

            return vms.ToList();
        }
    }

}
