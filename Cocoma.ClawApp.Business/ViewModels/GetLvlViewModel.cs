
using Cocoma.Member.Entities;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.ViewModels
{
    public class GetLvlViewModel
    {
        public int Lvl { get; set; }

        public int BallUpper { get; set; }

        public int CumNum { get; set; }

        public List<LvlMap> LvlMap { get; set; }
    }
}
