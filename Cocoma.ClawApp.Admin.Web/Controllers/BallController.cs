using System;
using System.Web.Mvc;
using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness.ViewModel;
using StackExchange.Redis;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeA,TypeD")]
    public class BallController : Controller
    {
        public ActionResult Index()
        {
            return View(BallServant.Index());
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
            if (ModelState.IsValid)
            {
                int BallNumber = vm.BallNumber;
                BallServant.CreateSingleBall(vm, BallNumber);
                return RedirectToAction("Index");
            }

            return View(vm);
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
            if (ModelState.IsValid)
            {
                int BallNumber = vm.BallNumber;
                BallServant.Create(vm, BallNumber);
                return RedirectToAction("Index");
            }

            return View(vm);
        }


        [HttpGet]
        public ActionResult Update(Guid GUID)
        {
            return View(BallServant.Edit(GUID));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(UpdateViewModel vm)
        {
            BallServant.Update(vm);

            return RedirectToAction("Detail", new { GUID = vm.GUID });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(Guid GUID)
        {
            BallServant.SetZero(GUID);

            return RedirectToAction("Index");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateProbValue(UpdateProbValueViewModel vm)
        {
            BallServant servant = new BallServant();

            var result = servant.UpdateProbValue(vm);

            return Json(result);
        }
    }
}