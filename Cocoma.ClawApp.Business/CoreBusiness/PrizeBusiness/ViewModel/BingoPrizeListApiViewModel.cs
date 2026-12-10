using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel
{
    public class BingoPrizeListApiViewModel
    {
        public int[] BallNumber { get; set; }
        public int[] SelectBall { get; set; }
        public IEnumerable<BasicPrizeApiViewModel> Prize { get; set; }
    }
}
