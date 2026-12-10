using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.SharedRewardBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.SharedRewardBusiness.ViewModels;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Windows.Forms;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [CocomaAuthorize(Roles = "經銷商,管理者,TypeC")]
    public class SharedRewardResultController : Controller
    {
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (var servant = new SharedRewardServant(userInfo))
            {
                ViewBag.UserLayer = userInfo.Layer;

                //Optional<List<SharedRewardRecordViewModel>> result = servant.ResultList(userInfo.ClientId);

                Optional<SharedRewardRecordInfoViewModel> result = servant.GetSharedRewardRecordInfo(userInfo.ClientId);

                return View(result.Value);
            }
        }

        public ActionResult Detail(string ClientId, string Interval)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (var servant = new SharedRewardServant(userInfo))
            {
                ViewBag.UserLayer = userInfo.Layer;
                ViewBag.Interval = Interval;

                var clientId = long.Parse(ClientId);
                Optional<List<SharedRewardRecordViewModel>> result = servant.ResultList(clientId, Interval);

                return View(result.Value);
            }
        }

        public ActionResult DownloadSharedFile()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DownloadSharedFile(DownloadSharedRewardResultYearModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (var servant = new SharedRewardServant(userInfo))
            {
                var file = servant.GetSharedFileContent(vm.Years); //List

                string fileName = string.Format("{0}年度分潤報表.xls", vm.Years);
                var builder = file.ToString();
                byte[] fileBytes = Encoding.UTF8.GetBytes(builder);

                return File(fileBytes, "APPLICATION/OCTET-STREAM", fileName);
            }
        }

      
    }
}