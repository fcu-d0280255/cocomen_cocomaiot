using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.AppointedStoreBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.AppointedStoreBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,經銷商,TypeC,TypeB")]
    public class AppointedStoreController : Controller
    { 
       
        // GET: AppointedStore
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (AppointedStoreServant servant = new AppointedStoreServant(userInfo))
            {
                ViewBag.UserLayer = userInfo.Layer;
                ViewBag.Account = userInfo.Account;
                var result = servant.List(userInfo.ClientId);
                var value = result.Value;

                return View(value);
            }
        }

        [HttpGet]
        public ActionResult Detail(Guid guid)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (AppointedStoreServant servant = new AppointedStoreServant(userInfo))
            {
                Optional<AppointedStoreDetailViewModel> result = servant.Detail(guid);

                return View(result.Value);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangeStatus(AppointedStoreViewModel vm, int status)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (AppointedStoreServant servant = new AppointedStoreServant(userInfo))
            {
                Optional<string> result = servant.ChangeStatus(vm, status);

                return Json(result);
            }
        }

        public ActionResult Create()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ClientServant servant = new ClientServant(userInfo))
            {
                var result = servant.GetClientAccountByClientId(userInfo.ClientId);
                if (userInfo.Roles.Contains("經銷商") || userInfo.Roles.Contains("管理者"))
                {
                    return RedirectToAction("DeterTerms", "AppointedStore", new { id = result.Value });
                }

               return RedirectToAction("DeterTerms", "Account", new { id = result.Value });
            }
        }

        [HttpGet]
        public ActionResult Register(string id)
        {
            var vm = ClientStaticServant.CheckClientByAccount(id);

            ViewBag.Address = MvcHtmlString.Create(Binodata.Common.WebApi.Services.AddressServant.Get());
            ViewBag.Categories = GetCategoryTypeList().Select(x => new CategoryViewModel
            {
                Id = x.Id,
                Name = x.Name
            });

            return View(vm);
        }
        public List<CategoryViewModel> GetCategoryTypeList()
        {
            using (ClientServant servant = new ClientServant())
            {
                Optional<List<CategoryViewModel>> result = servant.GetAllCategoryType();

                return result.Value;
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel vm)
        {
            using (var servant = new ClientManagerServant())
            {
                Optional<ModelStateDictionary> dic = servant.CheckViewModel(vm.AccountViewModel.Mail, vm.AccountViewModel.CellPhoneNumber);
                if (dic)
                    ModelState.Merge(dic.Value);

                if (ModelState.IsValid)
                {
                    vm.IsOnSite = true;
                    //if (vm.Layer==1 || vm.Layer==0) //只提供管理者與第一層經銷商可直接啟用特約商
                    //{
                    //    vm.ClientStatusId = GeneralConstType.GetClientStatusCode(ClientStatusName.On);
                    //}
                   
                    var result = servant.RegisterAuthorizedStore(vm);
                    if (result)
                        return RedirectToAction("Success", "Account");
                }
                else
                {
                    ViewBag.Address = MvcHtmlString.Create(Binodata.Common.WebApi.Services.AddressServant.Get());
                    ViewBag.CategoryList = ClientStaticServant.GetClientCategoryData();
                    return View(vm);

                }
                return RedirectToAction("Error500", "Error", new { area = "" });
            }
        }

        public ActionResult DeterTerms(string id)
        {
            ClientAccountViewModel vm = new ClientAccountViewModel();
            vm.Account = id;
            return View(vm);
        }

        [HttpPost]
        public ActionResult Delete(Guid guid)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (AppointedStoreServant servant = new AppointedStoreServant(userInfo))
            {
                var result = servant.Delete(guid);

                return Json(result);
            }
        }
    }
}