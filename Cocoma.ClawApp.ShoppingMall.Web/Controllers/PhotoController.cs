using Binodata.Web.Common.Interface;
using Cocoma.ClawApp.Business.CoreBusiness.PhotoBusiness;
using Cocoma.ClawApp.Business.Models;
using Cocoma.ClawApp.ShoppingMall.Web.Services;
using System;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.ShoppingMall.Web.Controllers
{
    public class PhotoController : AuthenticatedController
    {
        [HttpPost]
        public ActionResult Create(HttpPostedFileBase file, string folder)
        {
            if (file == null)
            {
                return Json(new { OK = false });
            }
            else
            {
                string photoGuid = Guid.NewGuid().ToString();

                long photo_id = PhotoServant.Create(photoGuid);

                Save(file, photoGuid, folder);

                return Json(new { OK = true, Id = photo_id, Src = Url.Action("Details", new { filename = photoGuid ,folder = folder }) });
            }
        }

        //[HttpPost]
        //public ActionResult CreateProfile(string base64, string fileName)
        //{
        //    if (base64 == null || fileName == null)
        //    {
        //        return Json(new { OK = false });
        //    }
        //    else
        //    {
        //        IStorageService stroage = StorageService.Create(Server);
        //        stroage.Save(base64, fileName);

        //        return Json(new { OK = true });
        //    }
        //}

        //<img src="~/Photo/Details?filename=123.png">
        public ActionResult Details(string filename,string folder)
        {
            IStorageService stroage = StorageService.Create(Server, folder);
            return new FileContentResult(stroage.Load(filename), "application/octet-stream");
        }

        [HttpPost]
        public ActionResult Delete(long Id, string folder)
        {
            IStorageService stroage = StorageService.Create(Server, folder);
            stroage.Delete(Id);

            return Json(new { Id = Id });
        }

        //public ActionResult GC()
        //{
        //    try
        //    {
        //        IStorageService stroage = StorageService.Create(Server);
        //        stroage.GC();
        //    }
        //    catch (Exception ex)
        //    {
        //        return Content(ex.Message);
        //    }
        //    return Content("GC Complete");
        //}

        private void Save(HttpPostedFileBase file, string photoGuid, string folder)
        {
            IStorageService stroage = StorageService.Create(Server, folder);
            stroage.Save(file.InputStream, photoGuid);
        }
    }
}