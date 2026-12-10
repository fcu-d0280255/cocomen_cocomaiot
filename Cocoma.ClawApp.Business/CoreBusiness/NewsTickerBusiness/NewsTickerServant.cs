using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Format.DateFormat;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Cocoma.ClawApp.Business.CoreBusiness.NewsTickerBusiness.ViewModels;

namespace Cocoma.ClawApp.Business.CoreBusiness.NewsTickerBusiness
{
    public class NewsTickerServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<NewsTicker> dataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;

        public NewsTickerServant()
        {
            InitDataAccess();
        }
        public NewsTickerServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<NewsTicker>(unitofWork);
        }

        public Optional<List<NewsTickerListViewModel>> List(NewsTickerApiViewModel value)
        {
            return logger.Transaction(() =>
            {
                var tickers = dataAccess.QueryByCondition(x => x.Type == value.Type && x.DueDateTime.CompareTo(DateTime.UtcNow) > 0).ToList();

                List<NewsTickerListViewModel> vm = new List<NewsTickerListViewModel>();

                if (tickers != null)
                {
                    vm = AutoMapperInstance.ConvertModel< List<NewsTicker>, List<NewsTickerListViewModel>>(tickers);
                }

                return Optional<List<NewsTickerListViewModel>>.Ok(vm);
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
}
