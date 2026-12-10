using System;
using System.Web.Mvc;
using Binodata.ClawApp.Attribute;

using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness;
using Cocoma.ClawApp.Admin.Web.Models;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness.Models;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [CocomaAuthorize(Roles = "sa")]
    public class ManagerController : Controller
    {
        public ActionResult Index()
        {
            ManagerServant servant = new ManagerServant();

            var result = servant.List();

            var value = result.Value;

            return View(value);
        }

        public ActionResult Details(Guid guid)
        {
            return View(ManagerServant.Details(guid));
        }

        public ActionResult Create()
        {
            //var roleList = ManagerServant.HandleRoles();
            //ViewBag.Roles = roleList;
            
            CreateViewModel vm = new CreateViewModel();
            ManagerServant s = new ManagerServant();
            vm.RoleList = s.GetRoleListData();

            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(CreateViewModel vm)
        {
            var dic = ManagerServant.CheckViewModel(vm.Mail, vm.CellPhoneNumber);
            if (dic)
                ModelState.Merge(dic.Value);

            //if (ModelState.IsValid)
            //{
                ManagerServant.Add(vm);
            //}
            //else
            //{
            //    return View(vm);
            //}
            return RedirectToAction("Index");
        }

        public ActionResult Update(Guid guid)
        {
            return View(ManagerServant.Edit(guid));
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Update(Guid GUID, UpdateViewModel vm)
        {
            ManagerServant.Update(GUID, vm);
            return RedirectToAction("Index");
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult ResetPassword(ResetPasswordViewModel vm)
        {
            ManagerServant.ResetPassword(vm.Account, vm.Password);
            return RedirectToAction("Index");
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Delete(Guid guid)
        {
            ManagerServant.Delete(guid);
            return RedirectToAction("Index");
        }
    }
}