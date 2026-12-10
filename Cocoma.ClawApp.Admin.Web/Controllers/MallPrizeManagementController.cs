using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall;
using Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Page.Management;
using Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Prize;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.Catalog;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.Prize;
using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall.Prize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class MallPrizeManagementController : Controller
    {
        // GET: PrizeManagement
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Create()
        {
            
            PrizeCreateView vm;

            using (CatalogServant servant = new CatalogServant())
            {
                vm = new PrizeCreateView();
                var result = servant.List();
                if (result)
                {
                    vm.Catalogs = result.Value;
                }
                using(PrizeServant prize_servant = new PrizeServant())
                {
                    var client_result = prize_servant.ClientList();
                    if (client_result)
                    {
                        vm.ClientItems = client_result.Value;
                    }
                }

                return View(vm);
            }

        }

        [HttpPost]
        public ActionResult Create(PrizeCreateRequest request)
        {
            string resource = "~/Views/Management/Prize/Create.cshtml";

            using (CatalogServant catalog_servant = new CatalogServant())
            using (PrizeServant servant = new PrizeServant())
            {
                PrizeCreateView vm;
                Optional<List<MallCatalog>> catalog_result;

                vm = new PrizeCreateView()
                {
                    Prize = request
                };
                if (ModelState.IsValid)
                {
                    Optional<PrizeCreateResponse> result = servant.Create(request, null);
                    if (result)
                    {
                        vm.PrizeDetail = AutoMapperInstance.ConvertModel<MallPrize, PrizeDetail>(result.Value.Prize);

                        return RedirectToAction("List");
                    }
                    return RedirectToAction("Error500", "Error");
                }
                catalog_result = catalog_servant.List();
                if (catalog_result)
                    vm.Catalogs = catalog_result.Value;

                return RedirectToAction("List");
            }
        }

        [HttpGet]
        public ActionResult Edit(string id)
        {
            //string resource = "~/Views/Management/Prize/Edit.cshtml";

            using (CatalogServant catalog_servant = new CatalogServant())
            using (PrizeServant servant = new PrizeServant())
            using (PrizeCatalogRelationshipServant relation_servant = new PrizeCatalogRelationshipServant())
            {
                PrizeEditView vm;
                Optional<MallPrize> result;
                Optional<List<MallCatalog>> catalog_result;
                Optional<List<MallCatalog>> relation_result;

                result = servant.DetailBy(id, null);
                if (result)
                {
                    vm = new PrizeEditView()
                    {
                        Prize = Business.AutoMapperInstance.ConvertModel<MallPrize, PrizeEditRequest>(result.Value),
                        PrizePhotos = result.Value.Photos
                    };
                    catalog_result = catalog_servant.List();
                    if (catalog_result)
                        vm.Catalogs = catalog_result.Value;
                    relation_result = relation_servant.ListCatalogsBy(id);
                    if (relation_result)
                        vm.PrizeCatalogs = relation_result.Value;

                    return View(vm);
                }
                return RedirectToAction("Error500", "Error");
            }
        }

        [HttpPost]
        public ActionResult Edit(PrizeEditRequest request)
        {
            //string resource = "~/Views/Management/Prize/Edit.cshtml";
            PrizeEditView vm;
            Optional<List<MallCatalog>> catalog_result;

            using (CatalogServant catalog_servant = new CatalogServant())
            using (PrizeServant servant = new PrizeServant())
            {
                vm = new PrizeEditView()
                {
                    Prize = request
                };
                if (ModelState.IsValid)
                {
                    Optional<MallPrize> result = servant.Edit(request, null);
                    if (result)
                    {
                        vm.PrizeDetail = AutoMapperInstance.ConvertModel<MallPrize, PrizeDetail>(result.Value);

                        return RedirectToAction("List");
                    }
                    return RedirectToAction("Error500", "Error");
                }
                catalog_result = catalog_servant.List();
                if (catalog_result)
                    vm.Catalogs = catalog_result.Value;

                return RedirectToAction("List");
            }
        }

        [HttpPost]
        public ActionResult EditSortWight(PrizeSortWeightEditRequest request)
        {
            using(PrizeServant servant = new PrizeServant())
            {
                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.EditSortWeight(request);
                    if (result)
                    {
                        return RedirectToAction("List");
                    }
                    return RedirectToAction("Error500", "Error");
                }
                
                return RedirectToAction("List");
            }
        }

        [HttpPost]
        public ActionResult AddCatalog(PrizeAddCatalogRequest request)
        {
            PrizeAddCatalogJsonView vm;

            using (PrizeServant servant = new PrizeServant())
            {
                var result = servant.AddCatalog(request);
                vm = new PrizeAddCatalogJsonView();
                vm.IsSuccess = result;
                vm.ErrorCode = result.ErrorCode;
                vm.Message = result.ErrorMessage;
                vm.Data = result.Value.Catalog;

                return Json(vm);
            }
        }

        [HttpPost]
        public ActionResult RemoveCatalog(PrizeRemoveCatalogRequest request)
        {
            PrizeAddCatalogJsonView vm;

            using (PrizeServant servant = new PrizeServant())
            {
                var result = servant.RemoveCatalog(request);
                vm = new PrizeAddCatalogJsonView();
                vm.IsSuccess = result;
                vm.ErrorCode = result.ErrorCode;
                vm.Message = result.ErrorMessage;
                vm.Data = result.Value.Catalog;

                return Json(vm);
            }
        }

        [HttpGet]
        public ActionResult Detail(string id)
        {
            PrizeDetailView vm;

            using (PrizeServant servant = new PrizeServant())
            using (PrizeCatalogRelationshipServant relation_servant = new PrizeCatalogRelationshipServant())
            {
                Optional<MallPrize> result;
                Optional<List<MallCatalog>> relation_result;

                result = servant.DetailBy(id, null);
                if (result)
                {
                    vm = new PrizeDetailView();
                    vm.PrizeDetail = AutoMapperInstance.ConvertModel<MallPrize, PrizeDetail>(result.Value);
                    relation_result = relation_servant.ListCatalogsBy(id);
                    if (relation_result)
                        vm.PrizeCatalogs = relation_result.Value;

                    return View(vm);
                }
                return RedirectToAction("Error500", "Error");
            }
        }

        [HttpGet]
        public ActionResult List()
        {
            using (PrizeServant servant = new PrizeServant())
            using (PrizeCatalogRelationshipServant relation_servant = new PrizeCatalogRelationshipServant())
            {
                List<PrizeManagementList> list;
                Optional<List<MallPrize>> result;

                result = servant.List();
                if (result)
                {
                    list = AutoMapperInstance.ConvertList<MallPrize, PrizeManagementList>(result.Value.AsQueryable(), (dbm, vms) =>
                    {
                        var relation_result = relation_servant.ListCatalogsBy(dbm.Id);
                        if (relation_result)
                            vms.Catalogs = relation_result.Value;
                    });

                    return View(list.OrderByDescending(x => x.SortWeight));
                }
                return RedirectToAction("Error500", "Error");
            }
        }

        [HttpGet]
        public ActionResult ListOwned()
        {
            using (PrizeServant servant = new PrizeServant())
            {
                List<PrizeManagementList> list;
                Optional<List<MallPrize>> result;

                result = servant.ListBy(null);
                if (result)
                {
                    list = AutoMapperInstance.ConvertListModel<MallPrize, PrizeManagementList>(result.Value);

                    return View(list);
                }
                return RedirectToAction("Error500", "Error");
            }
        }
    }
}