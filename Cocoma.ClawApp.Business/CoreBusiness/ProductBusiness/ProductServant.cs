using System;
using System.Collections.Generic;
using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness.ViewModel;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.Model;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using System.Transactions;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using System.Linq;
using Cocoma.Member.Entities;
using System.Web.Configuration;
using Binodata.Redis.Utility;
using System.Web.Script.Serialization;
using Binodata.IoT.Library.Utility;
using NLog;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using AutoMapper;
using Cocoma.ClawApp.Business.SpGateway.Models;
using Cocoma.ClawApp.Business.SpGateway;
using Cocoma.ClawApp.Business.CoreBusiness.ProductBusiness.ViewModel;
using Binodata.IoT.Library.Helper;

namespace Cocoma.ClawApp.Business.CoreBusiness.ProductBusiness
{
    public class ProductServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private UserInfo user = null;
        private GenericDataAccess<Product> dataAccess = null;
        private static string timeZone = null;
        private IUnitOfWork unitofWork = null;

        private MapperConfiguration config;

        public ProductServant()
        {
            InitDataAccess();
            InitMapperConfig();
        }

        public ProductServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            InitMapperConfig();
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<Product>(unitofWork);
        }

        private void InitMapperConfig()
        {
            config = new MapperConfiguration(cfg =>
            {
                
            });
        }

        public Optional<List<PocketProductListViewModel>> List()
        {
            return logger.Transaction(() =>
            {
                IQueryable<Product> query = dataAccess.QueryByCondition(x => true).OrderByDescending(x => x.UpdateDateTime);

                List<PocketProductListViewModel> vm = new List<PocketProductListViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<Product, PocketProductListViewModel>(query, (dbm, vms) =>
                    {
                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone);
                        vms.ExpireDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.ExpireDateTime.Value, timeZone);
                    });
                }

                return Optional<List<PocketProductListViewModel>>.Ok(vm);
            });
        }

        public Optional<List<PocketProductListViewModel>> ProductList()
        {
            return logger.Transaction(() =>
            {
                IQueryable<Product> query = dataAccess.QueryByCondition(x => true && x.ExpireDateTime >= DateTime.UtcNow).OrderByDescending(x => x.UpdateDateTime);

                List<PocketProductListViewModel> vm = new List<PocketProductListViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<Product, PocketProductListViewModel>(query, (dbm, vms) =>
                    {
                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.CreateDateTime, timeZone);
                        vms.ExpireDateTime = TimeZoneFactory.GetTimeByZoneInfo(dbm.ExpireDateTime.Value, timeZone);
                    });
                }

                return Optional<List<PocketProductListViewModel>>.Ok(vm);
            });
        }

        public Optional<string> Create(PocketProductCreateViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                Product product = AutoMapperInstance.ConvertModel<PocketProductCreateViewModel, Product>(vm);
                product.ExpireDateTime = TimeZoneFactory.GetUtcTimeByZoneInfo(vm.ExpireDateTime,timeZone); 
                dataAccess.Add(product);
                return Optional<string>.Ok("Product has been inserted");
            });
        }

        public Optional<PocketProductUpdateViewModel> Update(int id)
        {
            return logger.Transaction<PocketProductUpdateViewModel>(() =>
            {
                PocketProductUpdateViewModel vm = new PocketProductUpdateViewModel();
               var product =  dataAccess.QueryByCondition(x => x.Id == id).SingleOrDefault();
                if (product!=null)
                {
                    vm = AutoMapperInstance.ConvertModel<Product, PocketProductUpdateViewModel>(product);
                    if (vm.ExpireDateTime!=null)
                    {
                        vm.ExpireDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.ExpireDateTime, timeZone);
                    }
                    return Optional<PocketProductUpdateViewModel>.Ok(vm);
                }
                return Optional<PocketProductUpdateViewModel>.Error("Product not found");
            });
        }

        public Optional<string> Update(PocketProductUpdateViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                var product = dataAccess.QueryByCondition(x => x.Id == vm.Id).SingleOrDefault();
                if (product != null)
                {
                    product.ExpireDateTime = vm.ExpireDateTime = TimeZoneFactory.GetUtcTimeByZoneInfo(vm.ExpireDateTime, timeZone);
                    product.UpdateDateTime = DateTime.UtcNow;
                    dataAccess.Update(product);

                    return Optional<string>.Ok("Success");
                }
                return Optional<string>.Error("Product not found");
            });
        }

        public Product GetProduct(int id)
        {
            var query = dataAccess.QueryByCondition(x => x.Id == id).First();

            return query;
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
