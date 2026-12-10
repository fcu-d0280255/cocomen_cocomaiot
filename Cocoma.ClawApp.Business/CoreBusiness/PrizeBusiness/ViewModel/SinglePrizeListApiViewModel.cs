using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel
{
    public class SinglePrizeListApiViewModel : BasicPrizeApiViewModel
    {
        public string BallNumber { get; set; }
        public bool IsBig { get; set; }
    }
}
