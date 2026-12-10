using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualBallBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualBallBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeA,TypeD")]
    public class VirtualBallController : Controller
    {
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (VirtualBallServant servant = new VirtualBallServant(userInfo))
            {
                var vm = servant.List();

                return View(vm.Value);
            }
        }

        [HttpGet]
        public ActionResult CreateQuan()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateQuan(CreateQuanBallViewModel vm)
        {
            using (VirtualBallServant servant = new VirtualBallServant())
            {
                if (ModelState.IsValid)
                {
                    int BallNumber = vm.BallNumber;
                    Optional<string> result = servant.CreateSingleBall(vm, BallNumber);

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
        public ActionResult CreateProb()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateProb(CreateProbBallViewModel vm)
        {
            using (VirtualBallServant servant = new VirtualBallServant())
            {
                if (ModelState.IsValid)
                {
                    int BallNumber = vm.BallNumber;
                    Optional<string> result = servant.Create(vm, BallNumber);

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
        public ActionResult Delete(Guid GUID)
        {
            using (VirtualBallServant servant = new VirtualBallServant())
            {
                servant.SetZero(GUID);
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateProbValue(UpdateProbValueViewModel vm)
        {
            using (VirtualBallServant servant = new VirtualBallServant())
            {
                var result = servant.UpdateProbValue(vm);

                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateQuanValue(UpdateQuanValueViewModel vm)
        {
            using (VirtualBallServant servant = new VirtualBallServant())
            {
                var result = servant.UpdateQuanValue(vm);

                return RedirectToAction("Index");
            }
        }
    }
}