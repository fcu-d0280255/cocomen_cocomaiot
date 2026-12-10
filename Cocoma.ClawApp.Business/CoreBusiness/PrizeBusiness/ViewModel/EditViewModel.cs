using Cocoma.ClawApp.Business.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel
{
    public class Photo
    {
        public long Id { get; set; }
        public string FileName { get; set; }
        public string Src { get; set; }
    }

    public class EditViewModel
    {
        public Guid GUID { get; set; }
        public string PrizeRuleCondition { get; set; }
        public string Title { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public IEnumerable<Photo> Photos { get; set; }
        public string PhotoDomain { get; set; }
        public string Description { get; set; }
        public int Attribute { get; set; }
        public int Inventory { get; set; }
        public bool IsBig { get; set; }
        public string AttributeName { get; set; }
        public int KeepDays { get; set; }
        public int ShippingType { get; set; }
        public bool InventoryEditable
        {
            get
            {
                return Attribute == 0;
            }
        }
        public IEnumerable<Tuple<int, string, string>> PrizeClassName
        {
            get
            {
                yield return new Tuple<int, string, string>(0, "小獎", IsBig == false ? "checked" : "");
                yield return new Tuple<int, string, string>(1, "大獎", IsBig == true ? "checked" : "");
            }
        }
    }
}
