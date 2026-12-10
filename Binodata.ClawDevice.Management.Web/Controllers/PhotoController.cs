using Binodata.ClawDevice.Management.Business.CoreBusiness.PhotoBusiness;
using Binodata.ClawDevice.Management.Web.Services;
using Binodata.Web.Common.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Web.Controllers
{
    public class PhotoController : Controller
    {
        [HttpPost]
        public ActionResult Create(HttpPostedFileBase file)
        {
            if (file == null)
            {
                return Json(new { OK = false });
            }
            else
            {
                string photoGuid = Guid.NewGuid().ToString();

                long photo_id = PhotoServant.Create(id => Save(file, photoGuid));

                return Json(new { OK = true, Id = photo_id, Src = Url.Action("Details", new { filename = Encode(photoGuid) }) });
            }
        }

        [HttpPost]
        public ActionResult CreateProfile(string base64, string fileName)
        {
            if (base64 == null || fileName == null)
            {
                return Json(new { OK = false });
            }
            else
            {
                IStorageService stroage = StorageService.Create(Server);
                stroage.Save(base64, fileName);

                return Json(new { OK = true });
            }
        }

        //<img src="~/Photo/Details?filename=123.png">
        public ActionResult Details(string filename)
        {
            IStorageService stroage = StorageService.Create(Server);

            return new FileContentResult(stroage.Load(filename), "application/octet-stream");
        }

        [HttpPost]
        public ActionResult Delete(long Id)
        {
            IStorageService stroage = StorageService.Create(Server);
            stroage.Delete(Id);

            return Json(new { Id = Id });
        }

        public ActionResult GC()
        {
            try
            {
                IStorageService stroage = StorageService.Create(Server);
                stroage.GC();
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
            return Content("GC Complete");
        }

        private string Save(HttpPostedFileBase file, string photoGuid)
        {
            IStorageService stroage = StorageService.Create(Server);
            stroage.Save(file.InputStream, Encode(photoGuid));

            return Encode(photoGuid);
        }

        private static string Encode(string photoGuid)
        {
            return string.Format("{0}", photoGuid);
        }
    }
}