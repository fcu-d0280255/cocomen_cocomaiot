using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.ReservationTimeBusiness.ViewModels
{
    public class PrizePlaceCreateViewModel
    {
        public List<SelectListItem> Place { get; set; }
        public List<SelectListItem> Prize { get; set; }
    } 
}
