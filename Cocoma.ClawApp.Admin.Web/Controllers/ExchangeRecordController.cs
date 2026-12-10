using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel;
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
    public class ExchangeRecordController : Controller
    {
        // GET: Exchange
        public ActionResult Index()
        {
            ExchangeRecordServant servant = new ExchangeRecordServant();
            Optional<List<ExchangeIndexViewModel>> result = servant.Index(false);
            ViewBag.StatusList = servant.StatusList();
            if (result.ErrorCode == 0)
            {
                return View(result.Value);
            }
            else
            {
                return RedirectToAction("Error500", "Error");
            }
        }
        [HttpPost]
        public ActionResult Index(FormCollection collection)
        {
            using(ExchangeRecordServant servant = new ExchangeRecordServant())
            {
                ViewBag.StatusList = servant.StatusList();
                var result = servant.UpdateStatus(collection);
                if (result.ErrorCode == 0)
                {
                    return View(servant.Index(false).Value);
                }
                else
                {
                    return RedirectToAction("Error500", "Error");
                }
            }
            
        }


        public ActionResult RecordList()
        {
            ExchangeRecordServant servant = new ExchangeRecordServant();
            Optional<List<ExchangeIndexViewModel>> result = servant.Index(true); 
            if (result.ErrorCode == 0)
            {
                return View(result.Value);
            }
            else
            {
                return RedirectToAction("Error500", "Error");
            }
        }

        public ActionResult ReservatedList()
        {
            using(ExchangeRecordServant servant = new ExchangeRecordServant())
            {
                var result = servant.ReservatedList();
                return View(result.Value);
            }
        }

        // GET: Exchange/Details/5
        public ActionResult Detail(Guid guid)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (ExchangeRecordServant servant = new ExchangeRecordServant(userInfo))
            {
                Optional<ExchangeDetailViewModel> result = servant.Detail(guid);

                if (result.ErrorCode == 0)
                {
                    return View(result.Value);
                }
                else
                {
                    return RedirectToAction("Error500", "Error");
                }
            }
        }

        [HttpGet]
        public ActionResult RecycleBackList()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (ExchangeRecordServant servant = new ExchangeRecordServant(userInfo))
            {
                var result = servant.RecycleBackList();

                return View(result.Value);
            }
        }


        [HttpGet]
        public ActionResult CreateShippingData(Guid guid)
        {
            ExchangeRecordServant servant = new ExchangeRecordServant();

            Optional<ExchangeShippingDataViewModel> result = servant.CreateShippingData(guid);

            return View(result.Value);

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateShippingData(ExchangeShippingDataViewModel vm)
        {
            ExchangeRecordServant servant = new ExchangeRecordServant();

            Optional<string> result = servant.CreateShippingData(vm);

            if (ModelState.IsValid)
            {
                if (result)
                    return RedirectToAction("Index");
                else
                    return RedirectToAction("Error500", "Error");
            }
            return View(vm);
        }

        [HttpGet]
        public ActionResult UpdateExchangeStatus()
        {
            ExchangeRecordServant servant = new ExchangeRecordServant();
            ViewBag.StatusList = servant.StatusList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateExchangeStatus(ExchangeUpdateStatusViewModel vm)
        {
            ExchangeRecordServant servant = new ExchangeRecordServant();

            Optional<string> result = servant.UpdateExchangeStatus(vm);

             return RedirectToAction("Index");
        }

        public ActionResult HasLowerId([Bind(Include = "LowerId")]ExchangeUpdateStatusViewModel vm)
        {
            using (var servant = new ExchangeRecordServant())
            {
                string message = null;

                if (vm.LowerId != 0 || !vm.LowerId.Equals(""))
                {
                    var result = servant.HasExchangeId(vm.LowerId);
                    if (!result.Value)
                    {
                        message = "此編號範圍並不存在，請輸入其他編號。";
                        return Json(message, JsonRequestBehavior.AllowGet);

                    }
                    return Json(result.Value, JsonRequestBehavior.AllowGet);
                }
                return Json(true, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult HasUpperId([Bind(Include = "UpperId")]ExchangeUpdateStatusViewModel vm)
        {
            using (var servant = new ExchangeRecordServant())
            {
                string message = null;

                if (vm.UpperId != 0 || !vm.UpperId.Equals(""))
                {
                    var result = servant.HasExchangeId(vm.UpperId);
                    if (!result.Value)
                    {
                        message = "此編號範圍並不存在，請輸入其他編號。";
                        return Json(message, JsonRequestBehavior.AllowGet);

                    }
                    return Json(result.Value, JsonRequestBehavior.AllowGet);
                }
                return Json(true, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
