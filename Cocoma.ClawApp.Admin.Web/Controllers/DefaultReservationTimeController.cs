using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.DefaultReservationTimeBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ReservationTimeBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class DefaultReservationTimeController : Controller
    {
        public ActionResult Index()
        {
            using (ReservationTimeServant servant = new ReservationTimeServant())
            {
                var result = servant.Index();

                return View(result.Value);
            }
        }

        public ActionResult PlaceList()
        {
            using(ReservationTimeServant servant = new ReservationTimeServant())
            {
                return View(servant.PlaceList().Value);
            }
        }

        public ActionResult PrizePlaceList()
        {
            using(ReservationTimeServant servant = new ReservationTimeServant())
            {
                return View(servant.PrizePlaceList().Value);
            }
        }

        public ActionResult RecordList()
        {
            using (ReservationTimeServant servant = new ReservationTimeServant())
            {
                return View(servant.RecordList().Value);
            }
        }

        public ActionResult Create()
        {
            using (ReservationTimeServant servant = new ReservationTimeServant())
            {
                var vm = new ReservationSettingDateTimeCreateViewModel();
                vm.PlaceList = servant.PlaceSelectList();
                return View(vm);
            }
            
        }

        [HttpPost]
        public ActionResult Create(ReservationSettingDateTimeCreateViewModel request)
        {
            using(ReservationTimeServant servant = new ReservationTimeServant())
            {
                var result = servant.Create(request);
                return RedirectToAction("Index");
            }
        }

        public ActionResult PlaceCreate()
        {
            return View(new ReservationPlaceCreateViewModel());
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult PlaceCreate(ReservationPlaceCreateViewModel request)
        {
            using(ReservationTimeServant servant = new ReservationTimeServant())
            {
                servant.PlaceCreate(request);
                return RedirectToAction("PlaceList");
            }
        }

        public ActionResult PrizePlaceCreate()
        {
            using(ReservationTimeServant servant = new ReservationTimeServant())
            {
                var result = servant.PrizeSelectList();
                return View(result.Value);
            }
        }

        [HttpPost]
        public ActionResult PrizePlaceCreate(PrizePlaceCreateRequestViewModel vm)
        {
            using(ReservationTimeServant servant = new ReservationTimeServant())
            {
                var result = servant.CreatePrizePlace(vm);
                return RedirectToAction("PrizePlaceList");
            }
        }

        [HttpGet]
        public ActionResult RecordUpdate(Guid RecordGuid)
        {
            using(ReservationTimeServant servant = new ReservationTimeServant())
            {
                servant.RecordUpdate(RecordGuid);
                return RedirectToAction("RecordList");
            }
        }
        [HttpPost]
        public ActionResult PlaceTooglePublish(long id)
        {
            using (ReservationTimeServant servant = new ReservationTimeServant())
            {
                servant.PlaceTooglePublish(id);
                return RedirectToAction("PlaceList");
            }
        }

        [HttpPost]
        public ActionResult TooglePublish(long id)
        {
            using (ReservationTimeServant servant = new ReservationTimeServant())
            {
                servant.TooglePublish(id);
                return RedirectToAction("Index");
            }
        }

        
        [HttpPost]
        public ActionResult PrizeTooglePulish(long id)
        {
            using (ReservationTimeServant servant = new ReservationTimeServant())
            {
                servant.PrizeTooglePulish(id);
                return RedirectToAction("PrizePlaceList");
            }
        }
    }
}