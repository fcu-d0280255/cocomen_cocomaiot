using System;
using System.Linq;
using System.Collections.Generic;
using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Models;
using Binodata.IoT.Cocoma.Entities.EF;
using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Model;
using Binodata.IoT.Library.DataResult;
using NLog;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Utility;
using Binodata.ClawDevice.Management.Business.CoreBusiness.PhotoBusiness;
using System.Web.Configuration;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Helper;
using Binodata.Libary.Utility;
using System.Web.Mvc;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ConstBusiness;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness
{
    public class LocationServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private UserInfo user = null;
        private GenericDataAccess<StoreLocations> dataAccess = null;
        private GenericDataAccess<Managers> managersDataAccess = null;
        private GenericDataAccess<Picture> pictureDataAccess = null;
        private GenericDataAccess<Devices> devicesDataAccess = null;
        private GenericDataAccess<DeviceType> deviceTypeDataAccess = null;
        private GenericDataAccess<StoreLocationType> storeLocationTypeTypeDataAccess = null;
        private static string timeZone = null;
        private IUnitOfWork unitofWork = null;
        private string ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
        private string filePath = null;
        private string commServerApi = WebConfigurationManager.AppSettings["CommServerApi"];

        public LocationServant()
        {
            InitDataAccess();
            filePath = "http://" + ftpPath + "/upload/Device/";
        }
        public LocationServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
            filePath = "http://" + ftpPath + "/upload/Device/";
        }
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<BINODATA_IOT_COCOMAEntities>();
            dataAccess = new GenericDataAccess<StoreLocations>(unitofWork);
            managersDataAccess = new GenericDataAccess<Managers>(unitofWork);
            pictureDataAccess = new GenericDataAccess<Picture>(unitofWork);
            devicesDataAccess = new GenericDataAccess<Devices>(unitofWork);
            deviceTypeDataAccess = new GenericDataAccess<DeviceType>(unitofWork);
            storeLocationTypeTypeDataAccess = new GenericDataAccess<StoreLocationType>(unitofWork);
        }


        /// <summary>
        /// 
        /// </summary>
        public Optional<List<IndexViewModel>> Index()
        {
            return logger.Transaction(() =>
            {
                List<IndexViewModel> locationList = GetlocationList();
                return Optional<List<IndexViewModel>>.Ok(locationList);
            });

        }

        public List<IndexViewModel> GetlocationList()
        {
            IQueryable<StoreLocations> query = dataAccess.QueryByCondition(x => true).OrderByDescending(x => x.CreateDateTime);

            var vm = new List<IndexViewModel>();

            if (query != null)
            {
                vm = AutoMapperInstance.ConvertList<StoreLocations, IndexViewModel>(query, (dbm, vms) =>
                {
                    vms.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.UpdateDateTime.Value, timeZone);
                    vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime.Value, timeZone);
                    vms.LocationType = storeLocationTypeTypeDataAccess.QueryByCondition(x => x.LocationType == dbm.LocationTypeId).FirstOrDefault().LocationTypeName;
                });
            }

            return vm;
        }

        public Optional<List<IndexViewModel>> IndexBy(string Account)
        {
            return logger.Transaction(() =>
            {
                IQueryable<StoreLocations> query = dataAccess.QueryByCondition(x => x.Managers.Any(m => m.Account == Account)).OrderByDescending(x => x.CreateDateTime);

                var vm = new List<IndexViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<StoreLocations, IndexViewModel>(query, (dbm, vms) =>
                    {
                        vms.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.UpdateDateTime.Value, timeZone);
                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime.Value, timeZone);
                    });
                }

                return Optional<List<IndexViewModel>>.Ok(vm);
            });

        }

        public Optional<List<IndexViewModel>> IndexByUnLock(string Account)
        {
            return logger.TryCatch(() =>
            {
                IQueryable<StoreLocations> query = dataAccess.QueryByCondition(x => x.Managers.Any(m => m.Account == Account) && x.IsBinding == false).OrderByDescending(x => x.CreateDateTime);

                var vm = new List<IndexViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<StoreLocations, IndexViewModel>(query, (dbm, vms) =>
                   {
                       vms.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.UpdateDateTime.Value, timeZone);
                       vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime.Value, timeZone);
                   });
                }
                return Optional<List<IndexViewModel>>.Ok(vm);
            });

        }

        public Optional<string> LockLocation(UnLockLocationViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                StoreLocations location = dataAccess.QueryByCondition(m => m.LocationGUID == vm.LocationGUID &&
                                                                         m.Managers.Any(x => x.Account == vm.Account)).Single();
                if (location != null)
                {
                    location.IsBinding = vm.IsBinding;
                    dataAccess.Update(location);
                    return Optional<string>.Ok("update locations success");
                }

                return Optional<string>.Error("店家不存在", 199);
            });
        }

        public Optional<CreateViewModel> Add()
        {
            return logger.Transaction(() =>
            {
                var result = new CreateViewModel();
                result.ManagerNames = MachineManagerNames();
                result.LocationTypeList = GetLocaitonTypeListData();
                return Optional<CreateViewModel>.Ok(result);
            });
        }

        private List<SelectListItem> GetLocaitonTypeListData()
        {
            var locationType = storeLocationTypeTypeDataAccess.QueryByCondition(x => true).ToList();
            var locationTypeSelectList = InitSelectList();

            locationTypeSelectList.AddRange(locationType.Select(location => new SelectListItem()
            {
                Value = location.LocationType.ToString(),
                Text = location.LocationTypeName.ToString()
            }));

            return locationTypeSelectList;
        }

        private List<SelectListItem> InitSelectList()
        {
            List<SelectListItem> initSelectList = new List<SelectListItem>();
            initSelectList.Add(new SelectListItem() { Value = "", Text = "無" });

            return initSelectList;
        }

        public UpdateViewModel Update(Guid guid)
        {
            var query = dataAccess.QueryByCondition(m => m.LocationGUID == guid).First();
            var queryPic = pictureDataAccess.QueryByCondition(x => x.LocationId == query.LocationId);

            UpdateViewModel vm = AutoMapperInstance.ConvertModel<StoreLocations, UpdateViewModel>(query);

            if (queryPic != null)
            {
                vm.Photos = queryPic.Select(m => new PhotoBusiness.ViewModel.Photo { Id = m.Id, FileName = m.FileName }).ToList();
            }

            vm.ManagerNames = MachineManagerNames();
            vm.LocationTypeList = GetLocaitonTypeListData();

            return vm;
        }


        public Optional<string> Add(CreateViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                StoreLocations location = AutoMapperInstance.ConvertModel<CreateViewModel, StoreLocations>(vm); ;
                location.Creator = "Creator";

                var manager = managersDataAccess.QueryByCondition(x => x.Name == vm.ManagerName).Single();
                if (manager != null)
                {
                    location.Managers.Add(manager);
                }

                dataAccess.Add(location);

                var loc = dataAccess.QueryByCondition(x => x.LocationGUID == vm.LocationGUID).First();
                if (vm.ThumbList != null)
                {
                    PhotoRecord.Update(m => vm.ThumbList.Contains(m.Id), entity => entity.LocationId = loc.LocationId);
                }

                return Optional<string>.Ok("Location has been inserted");
            });
        }

        /// <summary>
        /// 驗證店名是否重複
        /// </summary>
        /// <param name="locationcode">店名</param>
        /// <returns></returns>
        public VOptional<bool> HasLocationCode(string locationCode)
        {
            var location = dataAccess.QueryByCondition(m => m.LocationCode == locationCode).SingleOrDefault();
            bool result = (location == null ? true : false);

            return VOptional<bool>.Ok(result);
        }


        public Optional<string> Update(UpdateViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {

                StoreLocations location = dataAccess.QueryByCondition(x => x.LocationId == vm.LocationId).Single();

                location.LocationCode = vm.LocationCode;
                location.City = vm.City;
                location.Town = vm.Town;
                location.BusinessHours = vm.BusinessHours;
                location.LocationAddress = vm.LocationAddress;
                location.Longitude = vm.Longitude;
                location.Latitude = vm.Latitude;
                location.Memo = vm.Memo;
                location.UpdateDateTime = vm.UpdateDateTime;
                location.LocationTypeId = vm.LocationTypeId;
                location.Telephone = vm.Telephone;

                var manager = managersDataAccess.QueryByCondition(x => x.Name == vm.ManagerName).Single();
                if (manager != null)
                {
                    location.Managers.Add(manager);
                }

                dataAccess.Update(location);

                long locationId = location.LocationId;

                if (vm.ThumbList != null)
                {
                    PhotoRecord.Update(m => vm.ThumbList.Contains(m.Id), entity => entity.LocationId = locationId);
                }

                return Optional<string>.Ok("Location has been updated");
            });
        }

        public Optional<DetailViewModel> Detail(Guid guid)
        {
            return logger.TryCatch(() =>
            {
                var query = dataAccess.QueryByCondition(x => x.LocationGUID == guid).Single();
                var vm = AutoMapperInstance.ConvertModel<StoreLocations, DetailViewModel>(query);
                vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.CreateDateTime.Value, timeZone);
                vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.UpdateDateTime.Value, timeZone);
                vm.LocationType = storeLocationTypeTypeDataAccess.QueryByCondition(x => x.LocationType == vm.LocationTypeId).Select(x => x.LocationTypeName).SingleOrDefault();

                var queryPic = pictureDataAccess.QueryByCondition(x => x.LocationId == vm.LocationId);

                if (queryPic != null)
                {
                    vm.Photos = queryPic.Select(m => new PhotoBusiness.ViewModel.Photo { Id = m.Id, FileName = m.FileName }).ToList();

                    foreach (var photo in vm.Photos)
                    {
                        var ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
                        var url = "http://" + ftpPath + "/upload/Device/" + photo.FileName;

                        photo.Src = url;
                    }
                }
                return Optional<DetailViewModel>.Ok(vm);
            });
        }

        public Optional<List<DetailViewModel>> FindAllLocation()
        {
            return logger.TryCatch(() =>
            {
                IQueryable<StoreLocations> query = dataAccess.QueryByCondition(x => true).OrderBy(x => x.LocationId);

                List<DetailViewModel> vm = AutoMapperInstance.ConvertModel<List<StoreLocations>, List<DetailViewModel>>(query.ToList());

                var result = GetPictureFilename(vm);

                return Optional<List<DetailViewModel>>.Ok(result);
            });

        }

        public List<DetailViewModel> GetPictureFilename(List<DetailViewModel> vms)
        {
            foreach (var vm in vms)
            {
                List<Picture> picList = pictureDataAccess.QueryByCondition(x => x.LocationId == vm.LocationId).ToList();

                if (picList != null)
                {
                    vm.Photos = picList.Select(m => new PhotoBusiness.ViewModel.Photo { Id = m.Id, FileName = m.FileName }).ToList();
                    foreach (var photo in vm.Photos)
                    {
                        var url = filePath + photo.FileName;
                        photo.Src = url;
                    }
                }
            }
            return vms;
        }

        public void Delete(Guid guid)
        {
            StoreLocations news = dataAccess.QueryByCondition(x => x.LocationGUID == guid).Single();
            dataAccess.Delete(news);
        }

        public ApiResult<IEnumerable<CocoMachineSiteViewModel>> CocoMachineSites(CocoMachineSitesViewModel vm)
        {
            try
            {
                IQueryable<StoreLocations> query = dataAccess.QueryByCondition(GetQueryCondition(vm));
                var cocoMachineSiteList = new List<CocoMachineSiteViewModel>();

                if (query != null)
                {
                    cocoMachineSiteList = AutoMapperInstance.ConvertList<StoreLocations, CocoMachineSiteViewModel>(query, (dbm, vms) =>
                    {
                        vms.Id = dbm.LocationGUID.Value;
                        vms.Name = dbm.LocationCode;
                        vms.City = dbm.City;
                        vms.Town = dbm.Town;
                        vms.LocationAddress = dbm.LocationAddress;
                        vms.Longitude = dbm.Longitude;
                        vms.Latitude = dbm.Latitude;
                        vms.BusinessHours = dbm.BusinessHours;
                        vms.Telephone = dbm.Telephone;
                        vms.LocationType = GetLocationType(dbm.LocationTypeId.Value);
                        vms.DeviceType = GetDeviceType(dbm.LocationId);
                        vms.PicSrc = GetLocationPictureFileNameList(dbm.LocationGUID.Value);
                        vms.Memo = dbm.Memo;
                    });
                }

                return OK(cocoMachineSiteList);

            }
            catch (Exception)
            {
                return Error("其他錯誤( 199 )");
            }
        }

        public ApiResult<IEnumerable<CocoMachineSiteListViewModel>> CocoMachineSitesList(CocoMachineSitesViewModel vm)
        {
            try
            {
                IQueryable<StoreLocations> query = dataAccess.QueryByCondition(GetQueryCondition(vm));
                var cocoMachineSiteList = new List<CocoMachineSiteListViewModel>();

                if (query != null)
                {
                    cocoMachineSiteList = AutoMapperInstance.ConvertList<StoreLocations, CocoMachineSiteListViewModel>(query, (dbm, vms) =>
                    {
                        vms.LocationGUID = dbm.LocationGUID.Value;
                        vms.Name = dbm.LocationCode;
                        vms.LocationAddress = dbm.LocationAddress;
                        vms.Longitude = dbm.Longitude;
                        vms.Latitude = dbm.Latitude;
                        vms.DeviceType = GetDeviceType(dbm.LocationId);
                        vms.LocationType = GetLocationType(dbm.LocationTypeId.Value);
                    });
                }
                return OK(cocoMachineSiteList);
            }
            catch (Exception)
            {
                return NewError("其他錯誤( 199 )");
            }
        }

        public Optional<CocoMachineSiteDetailViewModel> CocoMachineDetail(CocoMachineSiteAPIViewModel value)
        {
            return logger.TryCatch(() =>
            {
                StoreLocations location = dataAccess.QueryByCondition(x => x.LocationGUID == value.LocationGUID).SingleOrDefault();

                if (location != null)
                {
                    CocoMachineSiteDetailViewModel vm = AutoMapperInstance.ConvertModel<StoreLocations, CocoMachineSiteDetailViewModel>(location);
                    vm.LocationGUID = location.LocationGUID.Value;
                    vm.Name = location.LocationCode;
                    vm.LocationType = GetLocationType(location.LocationTypeId.Value);
                    vm.PicSrc = GetLocationPictureFileNameList(location.LocationGUID.Value);
                    var device = GetDeviceByLocationId(location.LocationId);
                    //if (device != null)
                    //{
                    //    List<CocoMachineSiteJSONViewModel> commserverResult = DeserializeCommServerResult();
                    //    var cocoMachine = GetCocoMachineInfo(device.DeviceGUID.Value, commserverResult);
                    //    vm.UseStatus = (cocoMachine?.status);
                    //    vm.Play = (cocoMachine?.play);
                    //}

                    return Optional<CocoMachineSiteDetailViewModel>.Ok(vm);
                }

                return Optional<CocoMachineSiteDetailViewModel>.Error("查無此店");
            });
        }

        private CocoMachineSiteJSONViewModel GetCocoMachineInfo(Guid deviceGUID, List<CocoMachineSiteJSONViewModel> vm)
        {
            var result = vm.Where(x => x.guid == deviceGUID.ToString()).SingleOrDefault();
            return result;
        }

        private List<CocoMachineSiteJSONViewModel> DeserializeCommServerResult()
        {
            //Get Json Data
            WebClient webClient = new WebClient();
            webClient.Encoding = System.Text.Encoding.UTF8;// Define object language 
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            webClient.Headers.Add("Content", "application/json");
            webClient.Headers.Add("Authorization", "Basic cmVkZGllOmJpbm9kYXRh");
            string jsonString = webClient.DownloadString(commServerApi);

            //Json Deserialize
            List<CocoMachineSiteJSONViewModel> vm = JsonConvert.DeserializeObject<List<CocoMachineSiteJSONViewModel>>(jsonString);

            return vm;
        }

        /// <summary>
        /// 取得尋寶機的GUID
        /// </summary>
        /// <param name="locationId"></param>
        /// <returns></returns>
        private Devices GetDeviceByLocationId(long locationId)
        {
            var type = (int)DeviceTypeCode.Special; //尋寶機
            var device = devicesDataAccess.QueryByCondition(x => x.LocationId == locationId && x.DeviceTypeId == type).FirstOrDefault();
            if (device != null)
                return device;
            return null;
        }

        /// <summary>
        /// 搜尋所有店家
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Optional<IEnumerable<CocoMachineSiteSearchListViewModel>> CocoMachineSearch(CocoMachineSiteSearchAPIViewModel value)
        {
            return logger.TryCatch(() =>
            {
                var searchContent = value.SearchContent.Replace(" ", "").Trim();
                IQueryable<StoreLocations> query = dataAccess.QueryByCondition(x => (x.LocationCode.Contains(searchContent) || x.Town.Contains(searchContent)
                                                                               || x.City.Contains(searchContent) || x.LocationAddress.Contains(searchContent)) &&
                                                                               x.LocationTypeId != 4);
                var cocoMachineSiteList = new List<CocoMachineSiteSearchListViewModel>();
                //List<CocoMachineSiteJSONViewModel> commserverResult = DeserializeCommServerResult();

                if (query.Count() != 0)
                {
                    cocoMachineSiteList = AutoMapperInstance.ConvertList<StoreLocations, CocoMachineSiteSearchListViewModel>(query, (dbm, vms) =>
                    {
                        vms.LocationGUID = dbm.LocationGUID.Value;
                        vms.Name = dbm.LocationCode;
                        vms.LocationAddress = dbm.LocationAddress;
                        vms.Longitude = dbm.Longitude;
                        vms.Latitude = dbm.Latitude;
                        vms.DeviceType = GetDeviceType(dbm.LocationId);
                        vms.LocationType = GetLocationType(dbm.LocationTypeId.Value);
                        var device = GetDeviceByLocationId(dbm.LocationId);
                        //if (device != null)
                        //{
                        //    var cocoMachine = GetCocoMachineInfo(device.DeviceGUID.Value, commserverResult);
                        //    vms.UseStatus = (cocoMachine?.status);
                        //}
                        vms.UseStatus = "  ";
                    });
                    return Optional<IEnumerable<CocoMachineSiteSearchListViewModel>>.Ok(cocoMachineSiteList);
                }
                return Optional<IEnumerable<CocoMachineSiteSearchListViewModel>>.Error("查無資料，請重新輸入");
            });
        }

        public string GetLocationType(int locationtypeid)
        {
            var query = storeLocationTypeTypeDataAccess.QueryByCondition(x => x.LocationType == locationtypeid);

            if (query != null)
            {
                var locationType = query.Select(x => x.LocationTypeName).SingleOrDefault();

                return locationType;
            }
            return null;
        }


        public List<string> GetDeviceType(long locationid)
        {
            List<string> deviceType = new List<string>();

            var deviceTypeId = devicesDataAccess.QueryByCondition(x => x.LocationId == locationid).Select(x => x.DeviceTypeId).Distinct().ToList();

            if (deviceTypeId != null)
            {
                foreach (var typeId in deviceTypeId)
                {
                    deviceType.Add(deviceTypeDataAccess.QueryByCondition(x => x.DeviceIdType == typeId.Value).Select(x => x.DeviceTypeName).FirstOrDefault());
                }

                return deviceType;
            }
            return null;
        }

        public List<string> GetLocationPictureFileNameList(Guid guid)
        {
            var vm = LocationRecord.First<DetailViewModel>(m => m.LocationGUID == guid);
            var query = PhotoRecord.Find<Picture>(x => x.LocationId == vm.LocationId);
            List<string> returnValue = new List<string>();
            var ftpPath = WebConfigurationManager.AppSettings["FTPpath"];

            if (query != null)
            {
                vm.Photos = query.Select(m => new PhotoBusiness.ViewModel.Photo { Id = m.Id, FileName = m.FileName }).ToList();
                foreach (var photo in vm.Photos)
                {
                    returnValue.Add("http://" + ftpPath + "/upload/Device/" + photo.FileName);

                }
            }
            return returnValue;
        }

        /// <summary>
        /// 取得列表條件 條件包含 Town, City
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        private System.Linq.Expressions.Expression<Func<StoreLocations, bool>> GetQueryCondition(CocoMachineSitesViewModel vm)
        {
            return x => x.Town == (vm.Town == string.Empty ? x.Town : vm.Town)
                                            && x.City == (vm.City == string.Empty ? x.City : vm.City) && x.LocationTypeId != 4;
        }


        public List<string> MachineManagerNames()
        {

            IQueryable<Managers> query = managersDataAccess.QueryByCondition(manager => manager.Role == "主機管理者");

            List<string> managerName = null;

            if (query != null)
            {
                managerName = query.Select(x => x.Name).ToList();
            }
            return managerName;

        }

        private ApiResult<IEnumerable<CocoMachineSiteListViewModel>> OK(IEnumerable<CocoMachineSiteListViewModel> value)
        {
            return new ApiResult<IEnumerable<CocoMachineSiteListViewModel>>
            {
                Valid = true,
                Value = value
            };
        }

        private ApiResult<IEnumerable<CocoMachineSiteListViewModel>> NewError(string errorMessage)
        {
            return new ApiResult<IEnumerable<CocoMachineSiteListViewModel>>
            {
                Valid = false,
                ResultMessage = errorMessage,
                ResultCode = 199
            };
        }

        private ApiResult<IEnumerable<CocoMachineSiteViewModel>> OK(IEnumerable<CocoMachineSiteViewModel> value)
        {
            return new ApiResult<IEnumerable<CocoMachineSiteViewModel>>
            {
                Valid = true,
                Value = value
            };
        }

        private ApiResult<IEnumerable<CocoMachineSiteViewModel>> Error(string errorMessage)
        {
            return new ApiResult<IEnumerable<CocoMachineSiteViewModel>>
            {
                Valid = false,
                ResultMessage = errorMessage,
                ResultCode = 199
            };
        }

        public void Dispose()
        {
            if (dataAccess != null)
            {
                dataAccess.Dispose();
            }
        }
    }



    public class LocationRecord : EntityAccess<BINODATA_IOT_COCOMAEntities, StoreLocations>
    { }
}

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Models
{
    public partial class IndexViewModel
    {
        public ICollection<Managers> Managers
        {
            set
            {
                ManagerName = value.Any() ? value.First().Name : string.Empty;
                ManagerPhone = value.Any() ? value.First().CellPhoneNumber : string.Empty;
            }
        }
    }

    public partial class DetailViewModel
    {
        public ICollection<Managers> Managers
        {
            set
            {
                ManagerName = value.Any() ? value.First().Name : string.Empty;
            }
        }
    }

    public partial class UpdateViewModel
    {
        public ICollection<Managers> Managers
        {
            set
            {
                ManagerName = value.Any() ? value.First().Name : string.Empty;
            }
        }
    }
}