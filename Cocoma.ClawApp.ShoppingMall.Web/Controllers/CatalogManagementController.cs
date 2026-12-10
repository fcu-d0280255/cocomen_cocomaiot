using Cocoma.ClawApp.Business.CoreBusiness.Mall.Catalog;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.Prize;
using Cocoma.ClawApp.Business.Models.Error;
using Cocoma.ClawApp.Business.ViewModels.Mall.Catalog;
using Cocoma.ClawApp.Business.ViewModels.Mall.Prize;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Page;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Page.Management;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.ShoppingMall.Web.Controllers
{

    [RoutePrefix("Management")]
    [Route("Catalog/{action}")]
    public class CatalogManagementController : Controller
    {
#if DEBUG
        // GET: CatalogManagement
        public ActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public ActionResult Create()
        {
            CatalogCreateView vm;

            using (CatalogServant servant = new CatalogServant())
            {
                vm = new CatalogCreateView();
                var result = servant.List();
                if (result)
                    vm.Catalogs = result.Value;
            }

            return View("~/Views/Management/Catalog/Create.cshtml", vm);
        }

        [HttpPost]
        public ActionResult Create(MallCatalogCreateRequest request)
        {
            string resource = "~/Views/Management/Catalog/Create.cshtml";
            CatalogCreateView vm;

            vm = new CatalogCreateView();
            if (ModelState.IsValid)
            {
                using(CatalogServant servant = new CatalogServant())
                {
                    var result = servant.Create(request);

                    if (result)
                    {
                        vm.NewCatalog = result.Value;
                        var list_result = servant.List();
                        if (list_result)
                            vm.Catalogs = list_result.Value;

                        return View(resource, vm);
                    }
                    //if (result.ErrorCode == Duplicate Error)
                    // show duplicate error

                    return RedirectToAction("Error500", "Error");
                }
            }

            return View(resource, vm);
        }

        [HttpGet]
        public ActionResult Edit(string id)
        {
            CatalogEditView vm;

            using (CatalogServant servant = new CatalogServant())
            {
                vm = new CatalogEditView();
                vm.Mode = EditorMode.Edit;
                var result = servant.GetBy(id);
                if (result)
                    vm.Catalog = result.Value;
                var list_result = servant.List();
                if (list_result)
                    vm.Catalogs = list_result.Value;
            }

            return View("~/Views/Management/Catalog/Edit.cshtml", vm);
        }

        [HttpPost]
        public ActionResult Edit(MallCatalogEditRequest request)
        {
            string resource = "~/Views/Management/Catalog/Edit.cshtml";
            CatalogEditView vm;

            vm = new CatalogEditView();
            if (ModelState.IsValid)
            {
                using (CatalogServant servant = new CatalogServant())
                {
                    var result = servant.Edit(request);

                    if (result)
                    {
                        vm.Mode = EditorMode.ReadOnly;
                        vm.Catalog = result.Value;
                    }
                    else
                    {
                        var get_result = servant.GetBy(request.Id);
                        if (get_result)
                            vm.Catalog = get_result.Value;
                        if (result.ErrorCode == (int)ErrorCode.DataDuplicate)
                            this.ModelState.AddModelError("error", result.ErrorMessage);
                        else
                            return RedirectToAction("Error500", "Error");
                    }
                    var list_result = servant.List();
                    if (list_result)
                        vm.Catalogs = list_result.Value;

                    return View(resource, vm);
                }
            }

            return View(resource, vm);
        }

        [HttpPost]
        public ActionResult Delete(MallCatalogDeleteRequest request)
        {
            using (CatalogServant servant = new CatalogServant())
            {
                var result = servant.Delete(request);

                if (result)
                {
                    return RedirectToAction("List");
                }
                else
                {
                    return RedirectToAction("List");
                }
            }
        }

        public ActionResult List()
        {
            using (CatalogServant servant = new CatalogServant())
            {
                var result = servant.List();
                if (result)
                {
                    return View("~/Views/Management/Catalog/List.cshtml", result.Value);
                }

                return RedirectToAction("Error500", "Error");
            }
        }
#endif
    }

}