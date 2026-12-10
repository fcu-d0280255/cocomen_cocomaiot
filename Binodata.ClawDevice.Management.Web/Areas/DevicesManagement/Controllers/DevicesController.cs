using Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness.ViewModels;
using Binodata.ClawDevice.Management.Web.Areas.Attribute;
using Binodata.ClawDevice.Management.Web.Areas.Services;
using Binodata.ClawDevice.Management.Web.Models.Device;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DataResult;
using Binodata.IoT.Library.Helper;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Web.Areas.DevicesManagement.Controllers
{
    [Account]
    public class DevicesController : Controller
    {

        private const int PAGE_SIZE = 10;

        // GET: DevicesManagement/DevicesManagement
        [Authorize(Roles = "管理者,主機管理者,下層單位")]
        public ActionResult Index()
        {
            using (var servant = new DeviceServant(UserInfoService.Get(HttpContext)))
            {
                Optional<List<DeviceWebViewModel>> result = servant.Index(); 

                return View(result.Value);
            }
        }

        public ActionResult GetQRCodeImage(string secureDeviceAddress)
        {

            DeviceQRCodeServant codeServant = new DeviceQRCodeServant();
            ApiResult<string> result = codeServant.GetDeviceQRCodeImage(secureDeviceAddress);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        
        [HttpGet]
        [Authorize(Roles = "管理者,主機管理者")]
        public ActionResult Add()
        {
            DeviceServant servant = new DeviceServant(UserInfoService.Get(HttpContext));
            Optional<CreateDeviceViewModel> result = servant.InitAdd();
            if (result)
            {
                return View(result.Value);
            }
            else
            {
                return RedirectToAction("Error500", "Error", new { Area = "" });
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        [Authorize(Roles = "管理者,主機管理者")]
        public ActionResult Add(CreateDeviceViewModel vm)
        {
            using (var servant = new DeviceServant(UserInfoService.Get(HttpContext)))
            {
                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.Add(vm);
                    if (result)
                        return RedirectToAction("Index");
                }
                else
                {
                    Optional<CreateDeviceViewModel> result = servant.InitAdd(vm);
                    if (result)
                        return View(result.Value);
                }
                return RedirectToAction("Error500", "Error", new { area = "" });
            }

        }

        [HttpGet]
        public ActionResult Detail(Guid guid)
        {
            using (var servant = new DeviceServant(UserInfoService.Get(HttpContext)))
            {
                Optional<DetailDeviceViewModel> result = servant.Detail(guid);
                var vm = result.Value;

                return View(vm);
            }

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        [Authorize(Roles = "管理者")]
        public ActionResult Delete(Guid guid)
        {
            using (var servant = new DeviceServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.Delete(guid);
                if (result)
                    return RedirectToAction("Index");
                else
                    return RedirectToAction("Error500", "Error", new { area = "" });
            }
        }


        [HttpGet]
        [Authorize(Roles = "管理者,主機管理者")]
        public ActionResult Update(Guid guid)
        {
            DeviceServant servant = new DeviceServant(UserInfoService.Get(HttpContext));
            Optional<UpdateDeviceViewModel> result = servant.Update(guid);
            if (result)
                return View(result.Value);
            else
                return RedirectToAction("Error500", "Error", new { area = "" });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "管理者,主機管理者")]
        public ActionResult Update(UpdateDeviceViewModel vm)
        {
            DeviceServant servant = new DeviceServant(UserInfoService.Get(HttpContext));
            Optional<string> result = servant.Update(vm);
            if (result)
                return RedirectToAction("Index");
            else
                return RedirectToAction("Error500", "Error", new { area = "" });
        }


        [HttpPost]
        public ActionResult LoadData(Guid guid)
        {
            var draw = Request.Form.GetValues("draw").FirstOrDefault();
            var start = Request.Form.GetValues("start").FirstOrDefault();
            var length = Request.Form.GetValues("length").FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int totalRecords = 0;

            using (DeviceServant servant = new DeviceServant())
            {
                var result = servant.List(guid);

                var AllData = result.Value;

                totalRecords = AllData.Count();

                var data = AllData.Skip(skip).Take(pageSize).ToList();

                return Json(new
                {
                    draw = draw,
                    recordsFiltered = totalRecords,
                    totalRecords = totalRecords,
                    data = data
                }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}