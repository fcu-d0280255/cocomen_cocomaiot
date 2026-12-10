using AutoMapper;
using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.AppointedStoreBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.AppointedStoreBusiness
{
    public class AppointedStoreServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<Client> dataAccess = null;
        private GenericDataAccess<ClientPocket> ClientPocketdataBase = null;
        private GenericDataAccess<ClientPocketLog> ClientPocketLogdataBase = null;
        private GenericDataAccess<Manager> ManagerdataBase = null;
        private GenericDataAccess<Picture> PicturedataAccess = null;
        private GenericDataAccess<DepositTask> DepositTaskdataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        private IMapper pMapper = null;
        private string ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
        private string filePath = null;
        private static string timeZone = null;

        public AppointedStoreServant()
        {
            InitMapper();
            InitDataAccess();
            filePath = "http://" + ftpPath + "/upload/Client/";

        }
        public AppointedStoreServant(UserInfo userInfo)
        {
            InitMapper();
            InitDataAccess();
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<Client>(unitofWork);
            ClientPocketdataBase = new GenericDataAccess<ClientPocket>(unitofWork);
            ClientPocketLogdataBase = new GenericDataAccess<ClientPocketLog>(unitofWork);
            ManagerdataBase = new GenericDataAccess<Manager>(unitofWork);
            PicturedataAccess = new GenericDataAccess<Picture>(unitofWork);
            DepositTaskdataAccess = new GenericDataAccess<DepositTask>(unitofWork);
        }

        private void InitMapper()
        {
            pMapper = new MapperConfiguration(cfg =>
            {

                cfg.CreateMap<Client, AppointedStoreViewModel>()
                .ForMember(vm => vm.ParentClientName, model => model.MapFrom(src => src.Client2.Name))
                .ForMember(vm => vm.ClientStatusName, model => model.MapFrom(src => src.ClientStatus.TypeName))
                .ForMember(vm => vm.SystemPoint, model => model.MapFrom(src => src.ClientPocket.Where(x => x.CurrencyId == (int)CurrencyType.SystemPoint).SingleOrDefault() != null
                                            ? src.ClientPocket.Where(x => x.CurrencyId == (int)CurrencyType.SystemPoint).SingleOrDefault().Amount : 0))
                .ForMember(vm => vm.PurchasePoint, model => model.MapFrom(src => src.ClientPocket.Where(x => x.CurrencyId == (int)CurrencyType.PurchasePoint).SingleOrDefault() != null
                                            ? src.ClientPocket.Where(x => x.CurrencyId == (int)CurrencyType.PurchasePoint).SingleOrDefault().Amount : 0));


                cfg.CreateMap<Client, AppointedStoreDetailViewModel>()
              .ForMember(vm => vm.ParentClientName, model => model.MapFrom(src => src.Client2.Name))
              .ForMember(vm => vm.ClientStatusName, model => model.MapFrom(src => src.ClientStatus.TypeName))
              .ForMember(vm => vm.SystemPoint, model => model.MapFrom(src => src.ClientPocket.Where(x => x.CurrencyId == (int)CurrencyType.SystemPoint).SingleOrDefault() != null
                                          ? src.ClientPocket.Where(x => x.CurrencyId == (int)CurrencyType.SystemPoint).SingleOrDefault().Amount : 0))
              .ForMember(vm => vm.PurchasePoint, model => model.MapFrom(src => src.ClientPocket.Where(x => x.CurrencyId == (int)CurrencyType.PurchasePoint).SingleOrDefault() != null
                                          ? src.ClientPocket.Where(x => x.CurrencyId == (int)CurrencyType.PurchasePoint).SingleOrDefault().Amount : 0));


            }).CreateMapper();

        }

        /// <summary>
        /// 若user為Layer0 or 1秀除了Lay0以外全部
        /// 若user為非Layer0 or 1 只秀下層
        /// </summary>
        /// <returns></returns>
        private Expression<Func<Client, Boolean>> ClientFilter(int specialStoreClientType)
        {
            if (user.Layer < 2)
            {
                return x => x.Layer > 0 && x.ClientType == specialStoreClientType;
            }
            else
            {
                return x => x.ParentClientId == user.ClientId && x.ClientType == specialStoreClientType;
            }
        }

        public Optional<List<AppointedStoreViewModel>> List(long clientid)
        {
            return logger.Transaction(() =>
            {
                var specialStoreClientType = GeneralConstType.GetClientTypeCode(AccountTypeName.SpecialStore);

                IQueryable<Client> query = dataAccess.QueryByCondition(ClientFilter(specialStoreClientType)).OrderByDescending(x => x.CreateDateTime);

                List<AppointedStoreViewModel> vms = new List<AppointedStoreViewModel>();

                if (query != null)
                {
                    vms = pMapper.Map<List<Client>, List<AppointedStoreViewModel>>(query.ToList());

                    var client = dataAccess.QueryByCondition(x => x.ClientId == clientid).Single();

                    if (client.ClientType == 1)
                    {
                        var SecondLayerclientId = client.Client1.Where(x => x.ClientType == 1).Select(x => x.ClientId);
                        var FirstLayerclient = query.Where(x => x.ParentClientId == clientid);
                        var Totalclientquery = query.Where(x => SecondLayerclientId.Contains((long)x.ParentClientId)).Union(FirstLayerclient);

                        vms = pMapper.Map<List<Client>, List<AppointedStoreViewModel>>(Totalclientquery.ToList());
                  }
                    foreach (var item in vms)
                    {
                        item.HasBeenUsed = HasBeenUsed(item.ClientGUID.Value);
                    }
                }
                return Optional<List<AppointedStoreViewModel>>.Ok(vms);
            });
        }

        private bool HasBeenUsed(Guid clientGUID)
        {
            var HasbeenUsed = false;
            var result = DepositTaskdataAccess.QueryByCondition(x => x.StoreGUID == clientGUID).Count();
            if (result != 0)
            {
                HasbeenUsed = true;
            }
            return HasbeenUsed;
        }

        public Optional<AppointedStoreDetailViewModel> Detail(Guid guid)
        {
            return logger.Transaction(() =>
            {
                Client client = dataAccess.QueryByCondition(x => x.ClientGUID == guid).Single();

                AppointedStoreDetailViewModel vm = pMapper.Map<Client, AppointedStoreDetailViewModel>(client);
                vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.CreateDateTime, timeZone);
                vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.UpdateDateTime.Value, timeZone);

                vm.AppointedStoreDetailManager = ManagerList(client.ClientId).Value;

                var PictureDataBase = new GenericDataAccess<Picture>(unitofWork);

                IQueryable<Picture> query = PictureDataBase.QueryByCondition(x => x.ClientId == client.ClientId);

                if (query != null)
                {
                    vm.Photos = query.Select(m => new PrizeBusiness.ViewModel.Photo { Id = m.Id, FileName = m.FileName }).ToList();

                    foreach (var photo in vm.Photos)
                    {
                        photo.Src = filePath + photo.FileName;
                    }
                }
                return Optional<AppointedStoreDetailViewModel>.Ok(vm);
            });
        }


        public Optional<List<AppointedStoreDetailManagerViewModel>> ManagerList(long clientid)
        {
            return logger.TryCatch(() =>
            {
                var GetAccountType = GeneralConstType.GetAccountTypeCode(AccountTypeName.SpecialStore);

                IQueryable<Manager> query = ManagerdataBase.QueryByCondition(x => x.AccountType == GetAccountType).Where(x => x.ClientId == clientid).OrderByDescending(x => x.CreateDateTime);

                List<AppointedStoreDetailManagerViewModel> vm = new List<AppointedStoreDetailManagerViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<Manager, AppointedStoreDetailManagerViewModel>(query, (dbm, vms) =>
                    {
                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vms.CreateDateTime, timeZone);
                        vms.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vms.UpdateDateTime.Value, timeZone);
                    });
                }

                return Optional<List<AppointedStoreDetailManagerViewModel>>.Ok(vm);
            });
        }

        public Optional<string> ChangeStatus(AppointedStoreViewModel vm, int status)
        {
            var query = dataAccess.QueryByCondition(x => x.ClientGUID == vm.ClientGUID).SingleOrDefault();

            query.ClientStatusId = status;
            query.Updator = user.Account;
            dataAccess.Update(query);

            return Optional<string>.Ok("record has been updated");
        }

        public List<AppointedStoreViewModel> GetClientListByParentId(long parentId, string clientType)
        {
            var specialStoreClientType = GeneralConstType.GetClientTypeCode(clientType);

            IQueryable<Client> query = dataAccess.QueryByCondition(ClientFilter(specialStoreClientType)).Where(x => x.ParentClientId == parentId).OrderByDescending(x => x.CreateDateTime);

            List<Client> clientList = query.ToList();

            List<AppointedStoreViewModel> vms = pMapper.Map<List<Client>, List<AppointedStoreViewModel>>(clientList);

            return vms;
        }

        public List<AppointedStoreViewModel> GetALLClientList()
        {
            var specialStoreClientType = GeneralConstType.GetClientTypeCode(ClientTypeName.SpecialStore);

            IQueryable<Client> query = dataAccess.QueryByCondition(ClientFilter(specialStoreClientType)).OrderByDescending(x => x.CreateDateTime);

            List<Client> clientList = query.ToList();

            List<AppointedStoreViewModel> vms = pMapper.Map<List<Client>, List<AppointedStoreViewModel>>(clientList);

            return vms;
        }

        public Optional<string> Delete(Guid guid)
        {
            return logger.Transaction(() =>
            {
                Client client = dataAccess.QueryByCondition(x => x.ClientGUID == guid).Single();

                DeletePicture(client.ClientId);
                DeleteManager(client.ClientId);
                DeleteClientPocketLog(client.ClientId);
                DeleteClientPocket(client.ClientId);

                dataAccess.Delete(client);

                return Optional<string>.Ok("AppointedStore has been deleted");
            });
        }

        private void DeletePicture(long clientId)
        {
            List<Picture> pictureList = PicturedataAccess.QueryByCondition(x => x.ClientId == clientId).ToList();

            if (pictureList != null)
            {
                foreach (var picture in pictureList)
                {
                    PicturedataAccess.Delete(picture);
                }
            }
        }

        private void DeleteManager(long clientId)
        {
            List<Manager> managerList = ManagerdataBase.QueryByCondition(x => x.ClientId == clientId).ToList();
            if (managerList != null)
            {
                foreach (var manager in managerList)
                {
                    ManagerdataBase.Delete(manager);
                }
            }
        }

        private void DeleteClientPocketLog(long clientId)
        {
            List<ClientPocketLog> clientPocketLogList = ClientPocketLogdataBase.QueryByCondition(x => x.ClientId == clientId).ToList();
            if (clientPocketLogList != null)
            {
                foreach (var clientPocketLog in clientPocketLogList)
                {
                    ClientPocketLogdataBase.Delete(clientPocketLog);
                }
            }
        }

        private void DeleteClientPocket(long clientId)
        {
            List<ClientPocket> clientPocketList = ClientPocketdataBase.QueryByCondition(x => x.ClientId == clientId).ToList();
            if (clientPocketList != null)
            {
                foreach (var clientPocket in clientPocketList)
                {
                    ClientPocketdataBase.Delete(clientPocket);
                }
            }
        }

        public void Dispose()
        {
            if (dataAccess != null)
            {
                dataAccess.Dispose();
            }
        }
    }
}
