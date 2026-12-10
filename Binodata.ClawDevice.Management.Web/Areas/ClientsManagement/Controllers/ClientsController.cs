using Binodata.ClawDevice.Management.Business.CoreBusiness.ClientsBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using Binodata.ClawDevice.Management.Web.Areas.Attribute;
using Binodata.ClawDevice.Management.Web.Areas.Services;
using Binodata.IoT.Library.Utility;
using PagedList;
using System;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Web.Areas.ClientsManagement.Controllers
{
    [Account]
    [Authorize(Roles = "管理者,主機管理者,下層單位")]
    public class ClientsController : Controller
    {
        private const int PAGE_SIZE = 10;

        public ActionResult ClientsList(int page = 1)
        {
            return View();
        }

        public ActionResult ClientListPartial(int page = 1)
        {
            using (ClientsServant servant = new ClientsServant(UserInfoService.Get(HttpContext)))
            {
                page = page < 1 ? 1 : page;
                Optional<IPagedList<ClientViewModel>> result = servant.PageList(page, PAGE_SIZE);

                if (result)
                {
                    ViewData.Model = result.Value;
                    return PartialView("_PagedClientsList");
                }
                else
                {
                    return RedirectToAction("Error500", "Error", new { Area = "" });
                }
            }
        }

        [HttpGet]
        public ActionResult Add()
        {
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Add(CreateClientViewModel vm)
        {
            using (var servant = new ClientsServant(UserInfoService.Get(HttpContext)))
            {
                Optional<ModelStateDictionary> dic = servant.CheckViewModel(vm);
                if (dic)
                    ModelState.Merge(dic.Value);

                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.Add(vm);
                    if (result)
                        return RedirectToAction("ClientsList");
                    else
                        return RedirectToAction("Error500", "Error", new { area = "" });
                }
                return View(vm);
            }
        }
        
        [HttpGet]
        public ActionResult Update(Guid guid)
        {
            ClientsServant servant = new ClientsServant(UserInfoService.Get(HttpContext));
            Optional<UpdateClientViewModel> result = servant.Update(guid);
            if (result)
                return View(result.Value);
            else
                return RedirectToAction("Error500", "Error", new { area = "" });
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Update(Guid guid, UpdateClientViewModel vm)
        {
            vm.ClientGUID = guid;
            using(var servant = new ClientsServant(UserInfoService.Get(HttpContext)))
            {
                Optional<ModelStateDictionary> dic = servant.CheckViewModel(vm);
                if (dic)
                    ModelState.Merge(dic.Value);

                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.Update(vm);
                    if (result)
                        return RedirectToAction("ClientsList");
                    else
                        return RedirectToAction("Error500", "Error", new { area = "" });
                }
                return View(vm);
            }
        }

        [HttpGet]
        public ActionResult Detail(Guid guid)
        {
            using (var servant = new ClientsServant(UserInfoService.Get(HttpContext)))
            {
                Optional<DetailClientViewModel> result = servant.Detail(guid);
                if (result)
                    return View(result.Value);
                else
                    return RedirectToAction("Error500", "Error", new { area = "" });
            }
            
        }

        [ValidateAntiForgeryToken]
        public ActionResult Delete(Guid guid)
        {
            using (var servant = new ClientsServant(UserInfoService.Get(HttpContext)))
            {
                Optional<ModelStateDictionary> dic = servant.CheckDelete(guid);
                if (dic)
                    ModelState.Merge(dic.Value);

                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.Delete(guid);
                    if (result)
                        return RedirectToAction("ClientsList");
                    else
                        return RedirectToAction("Error500", "Error", new { area = "" });
                }
                else
                {
                    return RedirectToAction("ClientsList");
                }

            }
        }

        public ActionResult CheckDelete(Guid guid)
        {
            return Content("");
        }

    }

}