using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.BingoManagementBusiness.ViewModels
{
    public class BingoManagementIndexViewModel
    {
        public System.Guid GUID { get; set; }
        public string Value { get; set; }
        public System.DateTime CreateDateTime { get; set; }
        public Nullable<bool> Active { get; set; }

        public int FirstBallNumber { get; set; }
        public int SecondBallNumber { get; set; }
        public int ThirdBallNumber { get; set; }
        public int FourthBallNumber { get; set; }
        public int FifthBallNumber { get; set; }
        public int SixthBallNumber { get; set; }
        public int SeventhBallNumber { get; set; }
        public int EighthBallNumber { get; set; }
        public int NinthBallNumber { get; set; }
    }
}
