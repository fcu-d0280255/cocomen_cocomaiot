using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.Catalog;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.Prize;
using Cocoma.ClawApp.Business.CoreBusiness.PhotoBusiness;
using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Page;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Prize;
using System.Web.Mvc;

namespace Cocoma.ClawApp.ShoppingMall.Web.Controllers
{
    public class PublicHomeController : Controller
    {
        // GET: PublicHome
        public ActionResult Index()
        {
            PublicHomeIndexView vm;
            bool is_valid;

            vm = new PublicHomeIndexView();
            using (CatalogServant catalog_servant = new CatalogServant())
            {
                var catalog_result = catalog_servant.ListTopLayer();
                if (catalog_result)
                {
                    vm.Catalogs = catalog_result.Value;
                }
                using (PrizeServant prize_servant = new PrizeServant())
                {
                    is_valid = true;

                    var prize_result = prize_servant.ListByNoCatalog(is_valid);

                    vm.Prizes = AutoMapperInstance.ConvertListModel<MallPrize, PrizeList>(prize_result.Value);

                    foreach (var prize in vm.Prizes)
                    {
                        prize.Photos = PhotoServant.ListBy(prize.Id, false);
                    }

                    return View(vm);
                }
            }
        }

        [HttpGet]
        public ActionResult Detail(string id)
        {
            using (PrizeServant servant = new PrizeServant())
            {
                PublicPrizeDetailView vm;
                bool is_valid;
                Optional<MallPrize> result;

                is_valid = true;
                result = servant.DetailBy(id, is_valid);
                if (result)
                {
                    vm = new PublicPrizeDetailView();
                    vm.Prize = AutoMapperInstance.ConvertModel<MallPrize, PrizeDetail>(result.Value);

                    return View(vm);
                }
                return RedirectToAction("Error500", "Error");
            }
        }

        [HttpGet]
        public ActionResult Catalog(string CatalogId)
        {
            PublicHomeIndexView vm;
            bool is_valid;

            vm = new PublicHomeIndexView();
            using (CatalogServant catalog_servant = new CatalogServant())
            using (PrizeServant prize_servant = new PrizeServant())
            {
                var catalog_result = catalog_servant.GetBy(CatalogId);
                if (catalog_result)
                {
                    vm.QueryingCatalog = catalog_result.Value;
                }

                var subcatalog_result = catalog_servant.ListBy(CatalogId);

                if (subcatalog_result)
                {
                    vm.Catalogs = subcatalog_result.Value;
                }
                is_valid = true;

                var prize_result = prize_servant.ListBy(is_valid, CatalogId);

                if (prize_result)
                {
                    vm.Prizes = AutoMapperInstance.ConvertListModel<MallPrize, PrizeList>(prize_result.Value);
                    foreach(var prize in vm.Prizes)
                    {
                        prize.Photos = PhotoServant.ListBy(prize.Id, false);
                    }
                }
                    

                return View("Index", vm);
            }
        }
    }
}