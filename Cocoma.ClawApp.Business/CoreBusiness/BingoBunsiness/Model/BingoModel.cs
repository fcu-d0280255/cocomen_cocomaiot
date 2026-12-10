using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.BingoBunsiness.Model
{
    public class BingoModel
    {
        public int BingoSubjectId { get; set; }

        public Guid GUID { get; set; }

        public int[] Bingo { get; set; }

        public int[] SelectedBall { get; set; }

        public int BingoResult { get; set; }
    }
}
