using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.APPVersionBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.OrderBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.OrderBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.SharedRewardBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.SharedRewardBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeC")]
    public class SharedRewardReportController : Controller
    {
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (OrderServant servant = new OrderServant(userInfo))
            {
                ViewBag.UserLayer = userInfo.Layer;

                var result = servant.ReportList();

                return View(result.Value);
            }
        }

        [HttpGet]
        public ActionResult Detail(string id)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (OrderServant servant = new OrderServant(userInfo))
            {
                ViewBag.UserLayer = userInfo.Layer;
                var result = servant.Detail(id);
                return View(result.Value);
            }
        }

        [HttpGet]
        public ActionResult UpdateStatus()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (OrderServant servant = new OrderServant(userInfo))
            {
                ViewBag.StatusList = servant.StatusList();
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(PurchaseOrderUpdateStatusViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (OrderServant servant = new OrderServant(userInfo))
            {
                Optional<string> result = servant.UpdateStatus(vm);

                if (ModelState.IsValid)
                {
                    if (result)
                    {
                        return RedirectToAction("Index");
                    }

                    return RedirectToAction("Error500", "Error");
                }
                return View(vm);
            }
        }

        [HttpGet]
        public ActionResult CreateReport()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (SharedRewardServant servant = new SharedRewardServant(userInfo))
            {

                var result = servant.FileLogList();

                return View(result.Value);
            }
        }
        
        [HttpGet]
        public ActionResult UpdateOneStatus(string orderNo)
        {
            using (OrderServant servant = new OrderServant())
            {
                Optional<PurchaseOrderUpdateOneStatusViewModel> result = servant.UpdateOneStatus(orderNo);
                ViewBag.StatusList = servant.StatusList();
                return View(result.Value);
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult UpdateOneStatus(PurchaseOrderUpdateOneStatusViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (OrderServant servant = new OrderServant(userInfo))
            {
                Optional<string> result = servant.UpdateOneStatus(vm);

                if (ModelState.IsValid)
                {
                    if (result)
                    {
                        return RedirectToAction("Index");
                    }

                    return RedirectToAction("Error500", "Error");
                }
                return View(vm);
            }
        }

        public ActionResult HasLowerOrderNo([Bind(Include = "LowerOrderNo")]PurchaseOrderUpdateStatusViewModel vm)
        {
            using (var servant = new OrderServant())
            {
                string message = null;

                if (vm.LowerOrderNo != null || !vm.LowerOrderNo.Equals(""))
                {
                    var result = servant.HasOrderNo(vm.LowerOrderNo);
                    if (!result.Value)
                    {
                        message = "此訂單編號範圍並不存在，請輸入其他訂單編號。";
                        return Json(message, JsonRequestBehavior.AllowGet);

                    }
                    return Json(result.Value, JsonRequestBehavior.AllowGet);
                }
                return Json(true, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult HasUpperOrderNo([Bind(Include = "UpperOrderNo")]PurchaseOrderUpdateStatusViewModel vm)
        {
            using (var servant = new OrderServant())
            {
                string message = null;

                if (vm.UpperOrderNo != null || !vm.UpperOrderNo.Equals(""))
                {
                    var result = servant.HasOrderNo(vm.UpperOrderNo);
                    if (!result.Value)
                    {
                        message = "此訂單編號範圍並不存在，請輸入其他訂單編號。";
                        return Json(message, JsonRequestBehavior.AllowGet);

                    }
                    return Json(result.Value, JsonRequestBehavior.AllowGet);
                }
                return Json(true, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Download()
        {
            using (var servant = new SharedRewardServant())
            {
                var file = servant.GeneraterSharedRewardFile().Value;

                string fileName = file.FileName;
                var builder = file.FileContent.ToString();

                byte[] fileBytes = Encoding.UTF8.GetBytes(builder);

                ViewBag.ValidNumber = "hello";
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
             }
        }
    }
}