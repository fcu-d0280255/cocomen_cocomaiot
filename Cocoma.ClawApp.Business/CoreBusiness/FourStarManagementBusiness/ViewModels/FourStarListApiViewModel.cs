using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.FourStarManagementBusiness.ViewModels
{
    public class FourStarListApiViewModel
    {
        public List<int[]> BallNumber { get; set; }
        public List<int[]> HasBall { get; set; }
        public List<BasicPrizeApiViewModel> Prize { get; set; }
    }
}
