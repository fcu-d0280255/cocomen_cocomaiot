using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Cocoma.ClawApp.Business.CoreBusiness.BallBusiness.ViewModel
{
    public class EditViewModel
    {
        public Guid GUID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string ShortDescription { get; set; }
        public string LongDescription { get; set; }
        public int Attribute { get; set; }
        public int GameType { get; set; }
        public  IEnumerable<Tuple<int, string, string>> AttributeNames
        {
            get
            {
                yield return new Tuple<int, string, string>( 1, "實體", Attribute == 1 ? "checked" : "" );
                yield return new Tuple<int, string, string>( 0, "虛擬", Attribute == 0 ? "checked" : "" );
            }
        }

        public  IEnumerable<Tuple<int, string, string>> GameTypeNames
        {
            get
            {
                yield return new Tuple<int, string, string>( 0, "數量", GameType == 0 ? "checked" : "");
                yield return new Tuple<int, string, string>( 1, "機率", GameType == 1 ? "checked" : "");
            }
        }
    }
}
