using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.Common;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.HomeBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.HomeBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.TransactionBusiness;
using Cocoma.ClawApp.Business.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [CocomaAuthorize(Roles = "經銷商,特約商,管理者,TypeD")]
    public class HomeController : Controller
    {
        public ActionResult Index(string id)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (HomeServant servant = new HomeServant(userInfo))
            {
                var result = servant.Index();

                if (result)
                {
                    List<SelectListItem> items = new List<SelectListItem>();
                    ////移轉有額外特別分出系統轉點跟購買轉點須做下拉選單給用戶選擇 
                    items.Add(new SelectListItem { Text = "系統點數", Value = ((int)TransactionType.TransferSystm).ToString() });
                    items.Add(new SelectListItem { Text = "購買點數", Value = ((int)TransactionType.TransferPurchase).ToString() });
                    ViewBag.TransferList = items;
                    result.Value.ValidateError = id;
                    return View(result.Value);
                }
                else
                {
                    return RedirectToAction("Error500", "Error");
                }
            }
        }
        [HttpGet]
        public ActionResult DepsitDetail(Guid guid)
        {
            using(HomeServant servant = new HomeServant())
            {
                var vm = servant.DepositDetail(guid).Value;
                return View(vm);
            }
            
        }
        
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult PockectTransfer(TransferViewModel vm)
        {
            //Dictionary<string, int> dict = new Dictionary<string, int>();
            
            using (TransactionServant servant = new TransactionServant(UserInfoService.Get(HttpContext)))
            {
                Optional<ModelStateDictionary> dic = servant.CheckViewModel(vm);
                if (dic)
                    ModelState.Merge(dic.Value);

                if (ModelState.IsValid)
                {
                    var result = servant.Transfer(vm);

                    if (result)
                    {
                        return RedirectToAction("Index");
                    }
                }
                else
                {
                    string errors = ModelState.Select(x => x.Value.Errors)
                           .Where(y => y.Count > 0).ToList().First().First().ErrorMessage;
                    return RedirectToAction("Index",new {id = errors });
                }
                return RedirectToAction("Error500", "Error");
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult PockectPurchase(PurchaseViewModel vm)
        {
            using (TransactionServant servant = new TransactionServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.Purchase(vm);

                if (result)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return RedirectToAction("Error500", "Error");
                }
            }
        }


        [HttpGet]
        public ActionResult GenerateDepositQRCode()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GenerateDepositQRCode(CreateDepositQRCode vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (TransactionServant servant = new TransactionServant(userInfo))
            {
                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.GenerateDepositQRCode(vm);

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
        public ActionResult GenerateCoinDepositQRCode()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GenerateCoinDepositQRCode(CreateCoinQRCode vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (TransactionServant servant = new TransactionServant(userInfo))
            {
                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.GenerateCoinQRCode(vm);

                    if (result)
                    {
                        return RedirectToAction("Index");
                    }

                    return RedirectToAction("Error500", "Error");
                }

                return View(vm);
            }
        }

        public ActionResult DepositError([Bind(Include = "Deposit")]CreateDepositQRCode vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            string message = null;

            if (vm.Deposit != 0 || !vm.Deposit.Equals(""))
            {
                using (TransactionServant servant = new TransactionServant(userInfo))
                {
                    var result = servant.DepositError(vm.Deposit);

                    if (result.Value)
                    {
                        return Json(result.Value, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        message = "餘額不足";
                        return Json(message, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        public ActionResult CoinError([Bind(Include = "Deposit")]CreateCoinQRCode vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            string message = null;

            if (vm.Deposit != 0 || !vm.Deposit.Equals(""))
            {
                using (TransactionServant servant = new TransactionServant(userInfo))
                {
                    var result = servant.DepositError(vm.Deposit);

                    if (result.Value)
                    {
                        return Json(result.Value, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        message = "餘額不足";
                        return Json(message, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        
        [HttpGet]
        public ActionResult GetQRCode(string text = "security")
        {
            using (TransactionServant servant = new TransactionServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.GetQRCode(text);

                return File(result.Value.ToArray(), "image/png");
            }
        }
        [HttpGet]
        public ActionResult GetQRCodeGuid(Guid guid)
        {
            using (TransactionServant servant = new TransactionServant())
            {

                return File(servant.GetQRCodeGuidByZip(guid).ToArray(), "application/zip");
            }
        }
    }
}