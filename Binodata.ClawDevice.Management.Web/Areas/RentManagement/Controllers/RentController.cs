using Binodata.ClawDevice.Management.Business.CoreBusiness.ClientsBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.RentBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.RentBusiness.ViewModel;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using Binodata.ClawDevice.Management.Web.Areas.Attribute;
using Binodata.ClawDevice.Management.Web.Areas.Services;
using Binodata.IoT.Library.Utility;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Web.Areas.RentManagement.Controllers
{
    [Account]
    [AllowAnonymous]
    public class RentController : Controller
    {
        private const int PAGE_SIZE = 10;

        // GET: RentManagement/Rent
        public ActionResult RentList()
        {
            return View();
        }

        public ActionResult RentListPartial(int page = 1)
        {
            using (var servant = new RentServant(UserInfoService.Get(HttpContext)))
            {
                page = page < 1 ? 1 : page;
                Optional<IPagedList<RentViewModel>> result = servant.PageList(page, PAGE_SIZE);

                if (result)
                    return PartialView("_PagedRentList", result.Value);
                else
                    return RedirectToAction("Error500", "Error", new { Area = "" });
            }
        }

        [HttpGet]
        public ActionResult Add()
        {
            using (var servant = new RentServant(UserInfoService.Get(HttpContext)))
            {
                Optional<CreateRentViewModel> result = servant.Add();
                if (result)
                    return View(result.Value);
                else
                    return RedirectToAction("Error500", "Error", new { Area = "" });

            }

        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(CreateRentViewModel vm)
        {
            using (var servant = new RentServant(UserInfoService.Get(HttpContext)))
            {
                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.Add(vm);
                    if (result)
                        return RedirectToAction("RentList");
                }
                else
                {
                    Optional<CreateRentViewModel> result = servant.AddInvalid(vm);
                    if (result)
                        return View(result.Value);
                }
                return RedirectToAction("Error500", "Error", new { Area = "" });
            }

        }

        [HttpGet]
        public ActionResult Update(Guid guid)
        {
            using (var servant = new RentServant(UserInfoService.Get(HttpContext)))
            {
                Optional<UpdateRentViewModel> result = servant.Update(guid);

                if (result)
                    return View(result.Value);
                else
                    return RedirectToAction("Error500", "Error", new { Area = "" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(UpdateRentViewModel vm)
        {
            using (var servant = new RentServant(UserInfoService.Get(HttpContext)))
            {
                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.Update(vm);
                    if (result)
                        return RedirectToAction("RentList");

                }
                else
                {
                    Optional<UpdateRentViewModel> result = servant.UpdateInvalid(vm);
                    if (result)
                        return View(result.Value);
                }
                return RedirectToAction("Error500", "Error", new { Area = "" });
            }

        }

        [HttpGet]
        public ActionResult Detail(Guid guid)
        {
            using (var servant = new RentServant(UserInfoService.Get(HttpContext)))
            {
                Optional<DetailRentViewModel> result = servant.Detail(guid);

                if (result)
                    return View(result.Value);
                else
                    return RedirectToAction("Error500", "Error", new { Area = "" });

            }
            
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Delete()
        //{
        //    return View("RentList");
        //}

    }
}