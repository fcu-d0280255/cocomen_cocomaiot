using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualPrizeBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualPrizeBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,特約商,TypeD")]
    public class VirtualPrizeController : Controller
    {
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (VirtualPrizeServant servant = new VirtualPrizeServant(userInfo))
            {
                ViewBag.Roles = userInfo.Roles.First();
                var result = servant.List(userInfo.ClientId);
                return View(result.Value);
            }
        }

        [HttpGet]
        public ActionResult Create()
        {
            VirtualPrizeCreateViewModel vm = new VirtualPrizeCreateViewModel();
            return View(vm);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VirtualPrizeCreateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (VirtualPrizeServant servant = new VirtualPrizeServant(userInfo))
            {
                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.Create(userInfo.ClientId,vm);

                    if (result)
                    {
                        return RedirectToAction("Index");
                    }

                    return RedirectToAction("Error500", "Error");
                }

                return View(vm);
            }
        }

        public ActionResult VirtualPrizeItem()
        {
            using(VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                var result = servant.VirtualPrizeItem();
                return View(result);
            }
        }

        public ActionResult CheckedList(string[] PrizeGuid,long[] Status,int[] InnerStatus, bool? SpaceCancel)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                ViewBag.StatusList = servant.StatusList();
                ViewBag.InnerStatusList = servant.InnerStatusList();
                ViewBag.Roles = userInfo.Roles.First();
                var result = servant.CheckedList(PrizeGuid,Status,InnerStatus,SpaceCancel);
                return View(result.Value);
            }
        }

        public ActionResult ChangeStatusList(FormCollection collection)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                ViewBag.StatusList = servant.StatusList();
                ViewBag.InnerStatusList = servant.InnerStatusList();
                ViewBag.Roles = userInfo.Roles.First();
                var result = servant.ChangeStatusList(collection);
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

        public ActionResult RecordList()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                ViewBag.StatusList = servant.StatusList();
                ViewBag.InnerStatusList = servant.InnerStatusList();
                ViewBag.Roles = userInfo.Roles.First();
                var result = servant.RecordList(userInfo.ClientId);
                return View(result.Value);
            }
        }

        [HttpPost]
        public ActionResult RecordList(FormCollection collection)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using(VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                ViewBag.StatusList = servant.StatusList();
                ViewBag.InnerStatusList = servant.InnerStatusList();
                ViewBag.Roles = userInfo.Roles.First();
                var result = servant.RecordList(collection);
                if (result.ErrorCode == 0)
                {
                    return View(servant.RecordList(userInfo.ClientId).Value);
                }
                else
                {
                    return RedirectToAction("Error500", "Error");
                }
                
            }
        }

        [HttpPost]
        public ActionResult RemindNoData(string[] collection)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                return Json(servant.remindnodata(collection).Value);
            }
        }

        public ActionResult PickUpSelfList()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                ViewBag.Roles = userInfo.Roles.First();
                var result = servant.PickUpSelfList(userInfo.ClientId);
                return View(result.Value);
            }
        }

        [HttpPost]
        public ActionResult PickUpSelfList(FormCollection collection)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                var result = servant.PickUpSelfList(collection);
                if (result.ErrorCode == 0)
                {
                    ViewBag.Roles = userInfo.Roles.First();
                    return View(servant.PickUpSelfList(userInfo.ClientId).Value);
                }
                else
                {
                    return RedirectToAction("Error500", "Error");
                }
            }
        }

        public ActionResult AuditPickedUpSelfList()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                ViewBag.Roles = userInfo.Roles.First();
                var result = servant.AuditPickUpSelfList(userInfo.ClientId);
                return View(result.Value);
            }
        }

        public ActionResult CancelList()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                var result = servant.CancelList(userInfo.ClientId);
                return View(result.Value);
            }
        }

        public ActionResult PrizeBundleList()
        {
            using(VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                var result = servant.PrizeBundleList();
                return View(result.Value);
            }
        }

        [HttpGet]
        public ActionResult PrizeBundleCreate()
        {
            return View(new PrizeBundleCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PrizeBundleCreate(PrizeBundleCreateViewModel vm)
        {
            using(VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                var result = servant.PrizeBundleCreate(vm);
                return RedirectToAction("PrizeBundleList");
            }
        }

        [HttpGet]
        public ActionResult BundleRelationList(long BundleId)
        {
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                var result = servant.BundleRelationList(BundleId);
                return View(result.Value);
            }
        }

        [HttpGet]
        public ActionResult BundleRelationCreate(long BundleId)
        {
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                var result = servant.BundleRelationCreate(BundleId);
                return View(result.Value);
            }
        }

        [HttpPost]
        public ActionResult BundleRelationCreate(BundleRelationCreateViewModel vm)
        {
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                var result = servant.BundleRelationCreate(vm);
                return RedirectToAction("BundleRelationList",new { BundleId =  result.Value});
            }
        }

        [HttpPost]
        public ActionResult BundleRelationSetMain(long RelationId)
        {
            using(VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                var result = servant.BundleRelationSetMain(RelationId);
                return RedirectToAction("BundleRelationList", new { BundleId = result.Value });
            }
        }

        [HttpPost]
        public ActionResult BundleRelationPublish(long RelationId)
        {
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                var result = servant.BundleRelationPublish(RelationId);
                return RedirectToAction("BundleRelationList", new { BundleId = result.Value });
            }
        }

        [HttpGet]
        public ActionResult Update(Guid guid)
        {
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                
                var userInfo = UserInfoService.Get(HttpContext);
                ViewBag.Roles = userInfo.Roles.First();
                Optional<VirtualPrizeUpdateViewModel> result = servant.Update(guid);

                return View(result.Value);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(VirtualPrizeUpdateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (VirtualPrizeServant servant = new VirtualPrizeServant(userInfo))
            {
                Optional<string> result = servant.Update(vm);

                //if (ModelState.IsValid)
                //{
                    if (result)
                    {
                        return RedirectToAction("Index");
                    }

                    return RedirectToAction("Error500", "Error");
                //}
                //return View(vm);
            }
        }

        [HttpGet]
        public ActionResult UpdatePrizeAudit(Guid guid)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (VirtualPrizeServant servant = new VirtualPrizeServant(userInfo))
            {
                Optional<VirtualPrizeUpdateAuditViewModel> result = servant.InitPrizeAudit(guid);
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
        public ActionResult UpdatePrizeAudit(VirtualPrizeUpdateAuditViewModel vm)
        { 
            var userInfo = UserInfoService.Get(HttpContext);

            using (VirtualPrizeServant servant = new VirtualPrizeServant(userInfo))
            {
                Optional<VirtualPrizeUpdateAuditViewModel> result = servant.UpdatePrizeAudit(vm);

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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(Guid guid)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (VirtualPrizeServant servant = new VirtualPrizeServant(userInfo))
            {
                var result = servant.Delete(guid);

                return Json(result);
            }
        }

        public ActionResult HasVirtualPrizeName([Bind(Include = "Name")]VirtualPrizeCreateViewModel vm)
        {
            using (var servant = new VirtualPrizeServant())
            {
                string message = null;

                if (vm.Name != null || !vm.Name.Equals(""))
                {
                    var result = servant.HasVirtualPrizeName(vm.Name);
                    if (!result.Value)
                    {
                        message = "此兌換券名稱已經存在，請輸入其他名稱。";
                        return Json(message, JsonRequestBehavior.AllowGet);

                    }
                    return Json(result.Value, JsonRequestBehavior.AllowGet);
                }
                return Json(true, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TooglePublish(Guid GUID)
        {
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                servant.TooglePublish(GUID);
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public ActionResult InsertDueDateTime()
        {
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                //將舊有的VirtualExchangeRecord 的 DueDateTime 為NULL
                //塞入原本prize裡的DueDateTime
                servant.InsertDueDateTime(); 
                //servant.InsertStausAndType();
                return RedirectToAction("Index","Home");
            }
        }

        [HttpGet]
        public ActionResult PrizeChart()
        {
            using(VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                var result = servant.ChartPrizeSelect();
                return View(result);
            }
        }

        [HttpGet]
        public ActionResult AllPrizeChart()
        {
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                var result = servant.AllChartPrizeSelect();
                return View(result);
            }
        }

        [HttpGet]
        public ActionResult PrizeChartResult(Guid PrizeGuid)
        {
            using (VirtualPrizeServant servant = new VirtualPrizeServant())
            {
                var result = servant.ChartPrizeResult(PrizeGuid);
                return View(result);
            }
        }

    }
}