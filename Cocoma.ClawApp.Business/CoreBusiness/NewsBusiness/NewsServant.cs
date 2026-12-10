using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Format.DateFormat;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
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

namespace Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness
{
    public class NewsServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<News> dataAccess = null;
        private GenericDataAccess<Picture> PicturedataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        private string ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
        private string filePath = null;

        public NewsServant()
        {
            InitDataAccess();
            filePath = "http://" + ftpPath + "/upload/News/";
        }
        public NewsServant(UserInfo userInfo)
        {
            InitDataAccess();
            filePath = "http://" + ftpPath + "/upload/News/";
            user = userInfo;
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<News>(unitofWork);
            PicturedataAccess = new GenericDataAccess<Picture>(unitofWork);
        }

        public Optional<string> Create(NewsCreateViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                News news = AutoMapperInstance.ConvertModel<NewsCreateViewModel, News>(vm);

                news.Creator = user.Account;
                news.Updator = user.Account;

                dataAccess.Add(news);

                if (vm.ThumbList != null)
                {
                    PhotoRecord.Update(m => vm.ThumbList.Contains(m.Id), entity => entity.NewsId = news.Id);
                }

                return Optional<string>.Ok("News has been inserted");

            });
        }

        public Optional<List<NewsListViewModel>> List(bool IsApi)
        {
            return logger.Transaction(() =>
            {
                IQueryable<News> query = dataAccess.QueryByCondition(x => true).OrderByDescending(x => x.UpdateDateTime).Take(10);

                List<NewsListViewModel> vm = new List<NewsListViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<News, NewsListViewModel>(query, (dbm, vms) =>
                    {
                        string timeZone = UserTimeZoneService.GetUserTimeZone(user);
                        DateTime time = TimeZoneFactory.GetTimeByZoneInfo(dbm.UpdateDateTime.Value, timeZone);
                        vms.UpdateDateTime = time.ToYYYYMMDD();

                        if (IsApi)
                        {
                            vms.UpdateDateTime = time.Regular();
                            vms.Url = dbm.Url;
                        }

                        GetNewsPic(dbm, vms);
                    });
                }

                return Optional<List<NewsListViewModel>>.Ok(vm);
            });
        }

        

        private void GetNewsPic(News dbm, NewsListViewModel vms)
        {
            Picture picture = PicturedataAccess.QueryByCondition(x => x.NewsId == dbm.Id).FirstOrDefault();

            if (picture != null)
            {
                var url = filePath + picture.FileName;

                vms.Photo = url;
            }
        }


        public Optional<string> Delete(long id)
        {
            return logger.Transaction(() =>
            {
                News news = dataAccess.QueryByCondition(x => x.Id == id).Single();

                dataAccess.Delete(news);

                return Optional<string>.Ok("record has been affected");
            });
        }

        public Optional<NewsDetailViewModel> Detail(long id)
        {
            return logger.Transaction(() =>
            {
                News news = dataAccess.QueryByCondition(x => x.Id == id).Single();

                var vm = AutoMapperInstance.ConvertModel<News, NewsDetailViewModel>(news);

                string timeZone = UserTimeZoneService.GetUserTimeZone(user);
                vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.CreateDateTime, timeZone);
                if (vm.UpdateDateTime!=null)
                {
                    vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.UpdateDateTime.Value, timeZone);
                }
                IQueryable<Picture> query = PicturedataAccess.QueryByCondition(x => x.NewsId == id);

                if (query != null)
                {
                    vm.Photos = query.Select(m => new Photo { Id = m.Id, FileName = m.FileName }).ToList();

                    foreach (var photo in vm.Photos)
                    {
                        photo.Src = filePath + photo.FileName;

                    }
                }

                return Optional<NewsDetailViewModel>.Ok(vm);
            });
        }


        public Optional<string> Update(NewsUpdateViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                News news = dataAccess.QueryByCondition(x => x.Id == vm.id).Single();

                news.Title = vm.Title;
                news.Content = vm.Content;
                news.Url = vm.Url;
                news.UpdateDateTime = vm.UpdateDateTime;
                news.Updator = user.Account;

                dataAccess.Update(news);

                long Newsid = news.Id;

                if (vm.ThumbList != null)
                    PhotoRecord.Update(m => vm.ThumbList.Contains(m.Id), entity => entity.NewsId = Newsid);

                return Optional<string>.Ok("record has been updated");

            });
        }

        public Optional<NewsUpdateViewModel> Update(long id)
        {
            return logger.Transaction(() =>
            {
                News news = dataAccess.QueryByCondition(x => x.Id == id).Single();

                var vm = AutoMapperInstance.ConvertModel<News, NewsUpdateViewModel>(news);

                IQueryable<Picture> query = PicturedataAccess.QueryByCondition(x => x.NewsId == id);

                if (query != null)
                {
                    vm.Photos = query.Select(m => new Photo { Id = m.Id, FileName = m.FileName }).ToList();

                    foreach (var photo in vm.Photos)
                    {
                        photo.Src = filePath + photo.FileName;

                    }
                }

                return Optional<NewsUpdateViewModel>.Ok(vm);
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
