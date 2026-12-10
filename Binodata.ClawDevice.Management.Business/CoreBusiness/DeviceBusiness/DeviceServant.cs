using System;
using System.Collections.Generic;
using System.Linq;
using Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels;
using Binodata.IoT.Library.Utility;
using PagedList;
using NLog;
using Binodata.IoT.Cocoma.Entities.EF;
using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness;
using System.Web.Mvc;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ConstBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using Binodata.ClawDevice.Management.Business.CoreBusiness.CommTaskLogBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels.api;
using System.Web;
using Binodata.ClawDevice.Management.Business.Security;
using Binodata.IoT.Library.Helper;
using Binodata.IoT.Library.Extension;
using Binodata.ClawDevice.Management.Business.CoreBusiness.CommTaskLogBusiness.ViewModels;
using Cocoma.Member.Entities;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness
{
    public class DeviceServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<Devices> dataAccess = null;
        private GenericDataAccess<StoreLocations> storeLocationsDataAccess = null;
        private GenericDataAccess<DeviceType> deviceTypeDataAccess = null;
        private DeviceQuery deviceQuery = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        private static string timeZone = null;

        public DeviceServant()
        {
            InitDeviceServantDataAccess();
        }

        public DeviceServant(UserInfo userInfo)
        {
            user = userInfo;
            InitDeviceServantDataAccess();
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }

        private void InitDeviceServantDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<BINODATA_IOT_COCOMAEntities>();
            dataAccess = new GenericDataAccess<Devices>(unitofWork);
            storeLocationsDataAccess = new GenericDataAccess<StoreLocations>(unitofWork);
            deviceTypeDataAccess = new GenericDataAccess<DeviceType>(unitofWork);
            deviceQuery = new DeviceQuery(unitofWork.GetGenericRepository<Devices>());
        }

        public Optional<List<DeviceWebViewModel>> Index()
        {
            return logger.Transaction(() =>
            {
                IQueryable<Devices> query = dataAccess.QueryByCondition(x => true);

                List<DeviceWebViewModel> vm = new List<DeviceWebViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<Devices, DeviceWebViewModel>(query, (dbm, vms) =>
                    {
                        vms.DeviceContractNumber = dbm.DeviceContractNumber;
                        vms.DeviceType = ConstServant.GetDeviceTypeName(dbm.DeviceTypeId.Value);
                        vms.LocationName = dbm.StoreLocations.LocationCode;
                        vms.DeviceManager = GetDeviceMangerName(dbm);
                        vms.Client = GetClientName(dbm);
                        vms.ActivateStatusText = ConstServant.GetActiveStatusText(dbm.ActivateStatus); ;
                        vms.UseStatusText = ConstServant.GetUseStatusName(dbm.UseStatusId);
                    });
                }
                return Optional<List<DeviceWebViewModel>>.Ok(vm);
            });
        }

        private string GetClientName(Devices dbm)
        {
            Clients client = dbm.Clients.SingleOrDefault(c => c.Layer == dbm.Clients.Max(x => x.Layer));
            if (client != null)
            {
                return client.Name;
            }
            return string.Empty;
        }

        private string GetDeviceMangerName(Devices dbm)
        {
            Managers manager = dbm.StoreLocations.Managers.SingleOrDefault();
            if (manager != null)
            {
                return manager.Name;
            }
            return string.Empty;
        }

        public Optional<DetailDeviceViewModel> Detail(Guid guid)
        {
            return logger.TryCatch(() =>
            {
                Devices device = deviceQuery.SelectByGUID(guid);
                var vm = AutoMapperInstance.ConvertModel<Devices, DetailDeviceViewModel>(device);
                vm.DeviceType = ConstServant.GetDeviceTypeName(device.DeviceTypeId.Value);
                vm.UseStatusText = ConstServant.GetUseStatusName(device.UseStatusId);
                vm.ActivateStatusText = ConstServant.GetActiveStatusText(device.ActivateStatus);
                vm.LocationViewModel = AutoMapperInstance.ConvertModel<StoreLocations, DeviceLocationViewModel>(device.StoreLocations);
                ConvertManger(device, vm);
                ConvertClient(device, vm);
                vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.CreateDateTime, timeZone);
                vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.UpdateDateTime, timeZone);
                ConvertMoreDeviceDetail(device, vm);
                return Optional<DetailDeviceViewModel>.Ok(vm);
            });
        }

        public Optional<List<CommTaskViewModel>> List(Guid guid)
        {
            return logger.Transaction(() =>
            {
                CommTaskLogServant servant = new CommTaskLogServant();

                Dictionary<string, string> timeZoneHeaders = new Dictionary<string, string>();
                timeZoneHeaders.Add("ClientTimeZoneInfo", timeZone);

                var vms = servant.GetDeviceCommLog(new RequestCommLogModel(){ DeviceGuid = guid.ToString(), PageSize = 5000, WhichPage = 1 }, timeZoneHeaders);
                
                return Optional<List<CommTaskViewModel>>.Ok(vms);
            });
        }

        public Optional<List<DeviceViewModel>> GetDevices(ListDeviceCondition condition)
        {
            return logger.TryCatch(() =>
            {
                Guid locationGuid;
                bool parseResult = Guid.TryParse(condition.LocationGUID, out locationGuid);
                List<Devices> devices = deviceQuery.SelectByStore(condition.Account, locationGuid);
                List<DeviceViewModel> vms = AutoMapperInstance.ConvertModel<List<Devices>, List<DeviceViewModel>>(devices);

                return Optional<List<DeviceViewModel>>.Ok(vms);
            });
        }

        public Optional<List<DeviceLocationsViewModel>> GetDeviceLocation()
        {
            return logger.TryCatch(() =>
            {
                IQueryable<Devices> query = dataAccess.QueryByCondition(x => true);

                var vm = new List<DeviceLocationsViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<Devices, DeviceLocationsViewModel>(query, (dbm, vms) =>
                    {
                        vms.LocationCode = dbm.StoreLocations.LocationCode;
                    });
                }

                return Optional<List<DeviceLocationsViewModel>>.Ok(vm);
            });
        }

        private static void ConvertMoreDeviceDetail(Devices device, DetailDeviceViewModel vm)
        {
            SymmetricEncryption encryptService = new SymmetricEncryption();
            CommTaskLogServant logServant = new CommTaskLogServant();
            DeviceQRCodeServant codeServant = new DeviceQRCodeServant();
            vm.QRCodeText = HttpUtility.UrlEncode(encryptService.Encrypt(device.DeviceGUID.ToString()));
        }

        public string GetDeviceMacAddressByGuid(Guid deviceGuid)
        {
            return dataAccess.QueryByCondition(x => x.DeviceGUID == deviceGuid).Single().DeviceMacAddress;
        }

        private static void ConvertClient(Devices device, DetailDeviceViewModel vm)
        {
            Clients client = device.Clients.SingleOrDefault(c => c.Layer == device.Clients.Max(x => x.Layer));
            if (client != null)
            {
                vm.ClientViewModel = AutoMapperInstance.ConvertModel<Clients, DetailClientViewModel>(client);
            }
        }

        private static void ConvertManger(Devices device, DetailDeviceViewModel vm)
        {
            Managers manager = device.StoreLocations.Managers.SingleOrDefault();
            if (manager != null)
            {
                vm.DeviceManagerViewModel = AutoMapperInstance.ConvertModel<Managers, DeviceStoreManager>(manager);
            }
        }

        /// <summary>
        /// init add device view model with admin user
        /// </summary>
        /// <returns></returns>
        public Optional<CreateDeviceViewModel> InitAdd()
        {
            return logger.TryCatch(() =>
            {
                return InitAdd(new CreateDeviceViewModel());
            });
        }

        public Optional<CreateDeviceViewModel> InitAdd(CreateDeviceViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                vm.ClientList = GetClientListData();
                vm.LocationList = GetLocationListData();
                vm.DeviceTypeList = GetDeviceTypeListData();
                return Optional<CreateDeviceViewModel>.Ok(vm);
            });
        }

        private List<SelectListItem> GetLocationListData()
        {
            using (var servant = new LocationServant(user))
            {
                var locaions = servant.GetlocationList();

                var locactionSelectList = InitSelectList();

                locactionSelectList.AddRange(locaions.Select(l => new SelectListItem()
                {
                    Value = l.LocationGUID.Value.ToString(),
                    Text = l.LocationCode
                }));

                return locactionSelectList;
            }
        }

        private List<SelectListItem> GetClientListData()
        {
            ClientQuery clientQuery = new ClientQuery(unitofWork.GetGenericRepository<Clients>());
            var clients = clientQuery.FindAll();
            var clientsSelectList = InitSelectList();
            clientsSelectList.AddRange(clients.Where(c => c.Layer != 0 && c.Layer != user.Layer).Select(client => new SelectListItem()
            {
                Value = client.ClientGUID.ToString(),
                Text = client.Name
            }));
            return clientsSelectList;
        }

        private List<SelectListItem> GetDeviceTypeListData()
        { 
            var deviceType = deviceTypeDataAccess.QueryByCondition(x => true).ToList();
            var deviceTypeSelectList = InitSelectList();
           
                deviceTypeSelectList.AddRange(deviceType.Select(device => new SelectListItem()
                {
                    Value = device.DeviceIdType.ToString(),
                    Text = device.DeviceTypeName.ToString()
                }));
            
            return deviceTypeSelectList;
        }

        private List<SelectListItem> InitSelectList()
        {
            List<SelectListItem> initSelectList = new List<SelectListItem>();
            initSelectList.Add(new SelectListItem() { Value = "", Text = "無" });

            return initSelectList;
        }

        /// <summary>
        /// Add Device in services
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        public Optional<string> Add(CreateDeviceViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                var locationAccess = new GenericDataAccess<StoreLocations>(unitofWork);
                Devices device = AutoMapperInstance.ConvertModel<CreateDeviceViewModel, Devices>(vm);
                device.Creator = device.Updator = user.Account;
                Clients cleint = GetClientByClientGuid(vm.ClientGuid);
                device.Clients.Add(cleint);

                StoreLocations location = locationAccess.QueryByCondition(x => x.LocationGUID == vm.LocationGuid).SingleOrDefault();
                if (location != null)
                {
                    device.LocationId = location.LocationId;
                    dataAccess.Add(device);
                    return Optional<string>.Ok("Device has been inserted");
                }

                return Optional<string>.Error("Device not insert, location or client data might be wrong");
            });
        }

        public Optional<string> Add(AddDeviceViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                var locationAccess = new GenericDataAccess<StoreLocations>(unitofWork);
                Devices device = AutoMapperInstance.ConvertModel<AddDeviceViewModel, Devices>(vm);
                StoreLocations location = locationAccess.QueryByCondition(x => x.LocationGUID == vm.LocationGUID).SingleOrDefault();
                if (location != null)
                {
                    if (!HasDeviceMacAddress(vm.DeviceMacAddress))
                    {
                        device.LocationId = location.LocationId;
                        dataAccess.Add(device);
                        return Optional<string>.Ok("Device has been inserted");
                    }
                    return Optional<string>.Error("Device Mac address has been conflict", 204);
                }
                return Optional<string>.Error("Device not insert, location or client data might be wrong", 201);
            });
        }

        private bool HasDeviceMacAddress(string deviceMacAddress)
        {
            bool hasDevice = false;
            if (deviceMacAddress != null && !deviceMacAddress.Equals(""))
            {
                var device = dataAccess.QueryByCondition(d => d.DeviceMacAddress == deviceMacAddress).SingleOrDefault();
                if (device != null)
                {
                    hasDevice = true;
                }
            }
            return hasDevice;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="guid"></param>
        /// <returns></returns>
        public Optional<UpdateDeviceViewModel> Update(Guid guid)
        {
            return logger.TryCatch(() =>
            {
                var device = deviceQuery.SelectByGUID(guid);
                UpdateDeviceViewModel vm = AutoMapperInstance.ConvertModel<Devices, UpdateDeviceViewModel>(device);
                vm.DeviceType = ConstServant.GetDeviceTypeName(device.DeviceTypeId.Value);
                vm.UseStatusText = ConstServant.GetUseStatusName(device.UseStatusId);
                vm.ActivateStatusText = ConstServant.GetActiveStatusText(device.ActivateStatus);
                vm.LocationViewModel = AutoMapperInstance.ConvertModel<StoreLocations, DeviceLocationViewModel>(device.StoreLocations);
                Clients client = device.Clients.SingleOrDefault(c => c.Layer == device.Clients.Max(x => x.Layer));
                if (client != null)
                {
                    vm.ClientName = client.Name;
                    vm.ClientGuid = client.ClientGUID.ToString();
                }
                vm.ClientList = GetClientListData();

                return Optional<UpdateDeviceViewModel>.Ok(vm);
            });

        }

        /// <summary>
        /// update device
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>

        public Optional<string> Update(UpdateDeviceViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                Devices device = deviceQuery.SelectByGUID(vm.DeviceGUID);
                Devices updDevice = AutoMapperInstance.ConvertModel<UpdateDeviceViewModel, Devices>(vm, device);
                updDevice.Updator = user.Account;
                updDevice.UpdateDateTime = vm.UpdateDateTime;

                Clients client = GetClientByClientGuid(vm.ClientGuid);

                if (!CheckClientJoinDevice(updDevice, client))
                {
                    updDevice.Clients.Add(client);
                }
                dataAccess.Update(updDevice);
                return Optional<string>.Ok("Device has been updated");
            });

        }

        public Optional<string> ActivateDevice(ActivateDeviceViewModel vModel)
        {
            return logger.TryCatch(() =>
            {
                var deviceGuidResult = GuidParseResult.ParseGuid(vModel.DeviceGuid);
                var locationGuidParse = GuidParseResult.ParseGuid(vModel.LocationGUID);
                if (deviceGuidResult && locationGuidParse)
                {
                    bool exist = HasExistMacAddressDevice(vModel.DeviceMacAddress, deviceGuidResult.GuidResult);
                    if (exist)
                    {
                        return Optional<string>.Error("Device Mac address has been conflict", 204);
                    }
                    Devices device = dataAccess.QueryByCondition(x => x.DeviceGUID == deviceGuidResult.GuidResult
                                                                && x.StoreLocations.LocationGUID == locationGuidParse.GuidResult).SingleOrDefault();
                    if (device != null)
                    {
                        device.UpdateDateTime = DateTime.UtcNow;
                        device.Updator = vModel.Account;
                        device.ActivateStatus = vModel.ActivateStatus;
                        device.DeviceMacAddress = vModel.DeviceMacAddress;
                        dataAccess.Update(device);
                        return Optional<string>.Ok("Device activate status has been changed");
                    }
                }
                return Optional<string>.Error("Device activated fail, please check your data", 202);
            });
        }

        private bool HasExistMacAddressDevice(string macAddress, Guid deviceGuid)
        {
            bool HasDevice = false;

            if (macAddress != null && !macAddress.Equals(""))
            {
                var result = dataAccess.QueryByCondition(x => x.DeviceGUID != deviceGuid && x.DeviceMacAddress == macAddress).SingleOrDefault();
                if (result != null)
                {
                    HasDevice = true;
                }
            }
            return HasDevice;
        }

        public Optional<string> BatchActivateDevice(BatchActiveDeviceViewModel vModel)
        {
            return logger.TryCatch(() =>
            {
                var locationGuidParse = GuidParseResult.ParseGuid(vModel.LocationGUID);
                if (locationGuidParse)
                {
                    List<Devices> devices = dataAccess.QueryByCondition(x => x.StoreLocations.LocationGUID == locationGuidParse.GuidResult).ToList();
                    List<Devices> updateDevices = new List<Devices>();
                    foreach (var item in vModel.Devices)
                    {
                        var deviceGuidParse = GuidParseResult.ParseGuid(item.DeviceGuid);
                        if (deviceGuidParse)
                        {
                            var device = devices.Where(d => d.DeviceGUID == deviceGuidParse.GuidResult).SingleOrDefault();
                            if (device != null)
                            {
                                device.UpdateDateTime = DateTime.UtcNow;
                                device.Updator = item.Account;
                                device.ActivateStatus = item.ActivateStatus;
                                device.DeviceMacAddress = item.DeviceMacAddress;
                                updateDevices.Add(device);
                            }
                        }
                    }
                    dataAccess.Update(updateDevices);
                    return Optional<string>.Ok("Device activate status has been batch changed");
                }
                return Optional<string>.Error("Batch Device activated fail, please check your data", 202);
            });
        }


        private static bool CheckClientJoinDevice(Devices updDevice, Clients client)
        {
            if (updDevice.Clients.Where(c => c.ClientId == client.ClientId).SingleOrDefault() != null)
            {
                return true;
            }
            return false;
        }

        private Clients GetClientByClientGuid(string clientGuidStr)
        {
            Clients client = null;
            if (clientGuidStr != null)
            {
                ClientQuery clientQuery = new ClientQuery(unitofWork.GetGenericRepository<Clients>());
                Guid guid;
                bool isGuid = Guid.TryParse(clientGuidStr, out guid);
                if (isGuid)
                {
                    client = clientQuery.SelectByGUID(guid);
                }
            }
            return client;
        }

        public Optional<string> Delete(Guid guid)
        {
            return logger.TryCatch(() =>
            {
                DeleteDeviceByGuid(guid);
                return Optional<string>.Ok("Device has been deleted");
            });
        }

        private void DeleteDeviceByGuid(Guid guid)
        {
            var device = deviceQuery.SelectByGUID(guid);
            dataAccess.Delete(device);
        }

        public Optional<string> Delete(DeleteDeviceViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                var managerAccess = new GenericDataAccess<Managers>(unitofWork);
                var manager = managerAccess.QueryByCondition(x => x.Account == vm.Account).SingleOrDefault();

                if (manager != null)
                {
                    var locationGuid = GuidParseResult.ParseGuid(vm.LocationGUID);
                    var isHasLocation = manager.StoreLocations.Any(x => x.LocationGUID == locationGuid.GuidResult);
                    if (isHasLocation)
                    {
                        Guid deviceGuid;
                        var parseResult = Guid.TryParse(vm.DeviceGUID, out deviceGuid);
                        if (parseResult)
                        {
                            DeleteDeviceByGuid(deviceGuid);
                            return Optional<string>.Ok("Device has been deleted");
                        }
                    }

                }

                return Optional<string>.Error("Device has not been deleted, you might give the wrong account, location and device", 203);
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

    /// <summary>
    /// Parse guid and get result
    /// </summary>
    class GuidParseResult
    {

        /// <summary>
        /// Guid result
        /// </summary>
        public Guid GuidResult { get; set; }

        /// <summary>
        /// Is ok
        /// </summary>
        public bool IsOk { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="guidStr"></param>
        /// <returns></returns>
        public static GuidParseResult ParseGuid(string guidStr)
        {

            GuidParseResult result = new GuidParseResult();
            Guid refGuid;
            result.IsOk = Guid.TryParse(guidStr, out refGuid);
            result.GuidResult = refGuid;
            return result;
        }

        /// <summary>
        /// boolean 運算式可以使用此方法
        /// </summary>
        /// <param name="result"></param>
        public static implicit operator bool(GuidParseResult result)
        {
            return result.IsOk;
        }

    }
}
