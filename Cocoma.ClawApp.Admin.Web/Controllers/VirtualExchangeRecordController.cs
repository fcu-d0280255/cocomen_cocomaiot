using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者, TypeD")]
    public class VirtualExchangeRecordController : Controller
    {
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant(userInfo))
            {
                var vm = servant.RecordList();

                var value = vm.Value;

                return View(value);
            }
        }

        public ActionResult ExpiredList()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant(userInfo))
            {
                var vm = servant.ExpiredList();

                var value = vm.Value;

                return View(value);
            }
        }

        [HttpGet]
        public ActionResult ExchangePickUpYourself(Guid guid)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant(userInfo))
            {
                servant.ExchangePickUpYourself(guid);

                return RedirectToAction("ExpiredList");
            }
        }

        public ActionResult List()
        {
            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                var vm = servant.QRList();

                var value = vm.Value;

                return View(value);
            }
        }

        [HttpGet]
        public ActionResult GetQRCodeGuid(long prizeId,Guid guid)
        {
            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                return File(servant.GetQRCodeGuidByZip(prizeId, guid).ToArray(), "application/zip");
            }
        }

        [HttpGet]
        public ActionResult Create()
        {
            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                Optional<VirtualExchangeQRCreateViewModel> result = servant.InitVirtualPrizeAdd();
                if (result)
                {
                    return View(result.Value);
                }
                else
                {
                    return RedirectToAction("Error500", "Error", new { Area = "" });
                }
            }
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VirtualExchangeQRCreateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant(userInfo))
            {
                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.Create(vm);

                    if (result)
                    {
                        return RedirectToAction("List");
                    }

                    return RedirectToAction("Error500", "Error");
                }

                return View(vm);
            }
        }
        
        [HttpGet]
        public ActionResult GetQRCode(string text = "security")
        {
            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.GetQRCode(text);

                return File(result.Value.ToArray(), "image/png");
            }
        }
        public ActionResult SerialNumberIndex()
        {
            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                var result = servant.SerialNumberIndex();
                return View(result.Value);
            }
        }

        public ActionResult SerialNumberDetailList(Guid Guid, bool IsVirtual)
        {
            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                var result = servant.SerialNumberDetailList(Guid, IsVirtual);
                return View(result.Value);
            }
        }

        public ActionResult SerialNumberShortCutIndex()
        {
            using(VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                var result = servant.SerialNumberShortCutIndex();
                return View(result.Value);
            }
        }

        public ActionResult SerialNumberShortCutDetail(long Id)
        {
            using(VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                var result = servant.SerialNumberShortCutDetail(Id);
                return View(result.Value);
            }
        }

        [HttpPost]
        public ActionResult SerialNumberShortCutDetail(SerialNumberShortCutDetailViewModel vm)
        {
            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                var result = servant.SerialNumberShortCutDetail(vm);
                return RedirectToAction("SerialNumberShortCutIndex");
            }
        }

        public ActionResult SerialNumberCreate()
        {
            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                Optional<SerialNumberCreateViewModel> result = servant.InitSerialNumberCreate();
                if (result)
                {
                    return View(result.Value);
                }
                else
                {
                    return RedirectToAction("Error500", "Error", new { Area = "" });
                }
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SerialNumberCreate(SerialNumberCreateViewModel vm)
        {
            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                Optional<string> result = servant.SerialNumberCreate(vm);
                if (result)
                {
                    return RedirectToAction("SerialNumberIndex");
                }
                else
                {
                    return RedirectToAction("Error500", "Error", new { Area = "" });
                }
            }
        }

        public ActionResult SerialNumberShortCutCreate()
        {
            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                var result = servant.SerialNumberShortCutCreate();
                if (result)
                {
                    return View(result.Value);
                }
                else
                {
                    return RedirectToAction("Error500", "Error", new { Area = "" });
                }
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SerialNumberShortCutCreate(SerialNumberShortCutCreateViewModel vm)
        {
            using (VirtualExchangeRecordServant servant = new VirtualExchangeRecordServant())
            {
                var result = servant.SerialNumberShortCutCreate(vm);
                if (result)
                {
                    return RedirectToAction("SerialNumberShortCutIndex");
                }
                else
                {
                    return RedirectToAction("Error500", "Error", new { Area = "" });
                }
            }
        }

    }
}