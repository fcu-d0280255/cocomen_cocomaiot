using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.TaskBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.TaskBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    public class TaskController : Controller
    {
        [Account]
        [ExceptionHandle]
        [CocomaAuthorize(Roles = "管理者,TypeD")]
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (TaskServant servant = new TaskServant(userInfo))
            {
                var vm = servant.List();

                var value = vm.Value;

                return View(value);
            }
        }

        [HttpGet]
        public ActionResult Create()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (TaskServant servant = new TaskServant(userInfo))
            {
                Optional<TaskCreateViewModel> result = servant.InitTaskAdd();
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
        public ActionResult Create(TaskCreateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (TaskServant servant = new TaskServant(userInfo))
            {
                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.Create(vm);

                    if (result)
                    {
                        return RedirectToAction("Index");
                    }

                    return RedirectToAction("Error500", "Error");
                }

                return View(vm);
            }
        }

    }
}