using System;
using System.Web.Mvc;

using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Models;
using Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness;
using Binodata.ClawDevice.Management.Web.Areas.Attribute;
using Binodata.Common.WebApi.Services;
using System.Web.Configuration;
using Binodata.ClawDevice.Management.Business.CoreBusiness.Services;
using Binodata.ClawDevice.Management.Web.Areas.Services;
using Binodata.IoT.Library.Utility;
using System.Collections.Generic;

/// <summary>
/// TODO : 經緯度的前台驗證進度還差( Update )
/// TODO : Model 驗證有空要補
/// </summary>
namespace Binodata.ClawDevice.Management.Web.Areas.LocationManagement.Controllers
{
    [Account]
    [Authorize(Roles = "管理者,主機管理者")]
    public class LocationController : Controller
    {
        [HttpGet]
        public ActionResult LocationList()
        {
            using (var servant = new LocationServant(UserInfoService.Get(HttpContext)))
            {
                Optional<List<IndexViewModel>> result = null;
                if (User.IsInRole("管理者"))
                {
                    result = servant.Index();
                }
                else
                {
                    result = servant.IndexBy(User.Identity.Name);
                }
                return View(result.Value);
            }
        }

        [HttpGet]
        public ActionResult Add()
        {
            using (var servant = new LocationServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.Add();
                ViewBag.Address = MvcHtmlString.Create(AddressServant.Get());
                return View(result.Value);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(CreateViewModel vm)
        {
            using (var servant = new LocationServant(UserInfoService.Get(HttpContext)))
            {
                servant.Add(vm);

                return RedirectToAction("LocationList");
            }
        }

        public ActionResult HasLocationCode([Bind(Include = "LocationCode")]CreateViewModel vm)
        {
            using (var servant = new LocationServant())
            {
                string message = null;

                if (vm.LocationCode != null || !vm.LocationCode.Equals(""))
                {
                    var result = servant.HasLocationCode(vm.LocationCode);
                    if (!result.Value)
                    {
                        message = "這個店名已經存在，請輸入其他店名。";
                        return Json(message, JsonRequestBehavior.AllowGet);

                    }
                    return Json(result.Value, JsonRequestBehavior.AllowGet);
                }
                return Json(true, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult Detail(Guid? guid)
        {
            using (var servant = new LocationServant(UserInfoService.Get(HttpContext)))
            {
                if (!guid.HasValue)
                    return Content("Guid 不可能為空值,可能混到舊版資料");

                var result = servant.Detail(guid.Value);

                return View(result.Value);
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Delete(Guid? guid)
        {
            using (var servant = new LocationServant(UserInfoService.Get(HttpContext)))
            {
                if (!guid.HasValue)
                    return Content("Guid 不可能為空值,可能混到舊版資料");

                servant.Delete(guid.Value);
                return RedirectToAction("LocationList");
            }
        }

        [HttpGet]
        public ActionResult Update(Guid? guid)
        {
            using (var servant = new LocationServant(UserInfoService.Get(HttpContext)))
            {
                if (!guid.HasValue)
                    return Content("Guid 不可能為空值,可能混到舊版資料");

                ViewBag.Address = MvcHtmlString.Create(AddressServant.Get());

                var result = servant.Update(guid.Value);
                return View(result);
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Update(UpdateViewModel vm)
        {
            using (var servant = new LocationServant(UserInfoService.Get(HttpContext)))
            {
                servant.Update(vm);

                return RedirectToAction("LocationList");
            }
        }

        protected override void OnException(ExceptionContext filterContext)
        {
            filterContext.Result = new ViewResult()
            {
                ViewName = "~/Views/Error/Error500.cshtml"
            };
            filterContext.ExceptionHandled = true;
        }

        public JsonResult GetLatLng(string address) //Longitude  Latitude
        {
            string host = "https://maps.googleapis.com/maps/api/geocode/json";
            string key = WebConfigurationManager.AppSettings["GoogleMapApiKey"];

            GeoInformationService servant = new GeoInformationService(host, key);
            var result = servant.GetLocationInfoByAddress(address);

            return Json(result, JsonRequestBehavior.AllowGet);


        }
    }
}