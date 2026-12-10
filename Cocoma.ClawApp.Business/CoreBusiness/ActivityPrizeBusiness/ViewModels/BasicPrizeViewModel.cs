using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness.ViewModels
{
    public class BasicPrizeViewModel
    {
        public BasicPrizeApiViewModel Prize { get; set; }
        public string Message { get; set; }
        public int ActivityDays { get; set; }
    }
}
