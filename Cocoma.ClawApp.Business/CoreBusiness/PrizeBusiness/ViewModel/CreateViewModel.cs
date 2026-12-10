using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.Attributes;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel
{
    public class CreateViewModel
    {
        public Guid GUID { get; set; }
        public long PrizeRuleId { get; set; }
        public IEnumerable<PrizeResultModel> PrizeRuleList { get; set; }
        public IEnumerable<long> ThumbList { get; set; }

        [Required]
        /*[System.Web.Mvc.Remote("HasPrizeTitle", "PrizeSingleBall")]*/
        public string Title { get; set; }

        [Required]
        /*[System.Web.Mvc.Remote("HasPrizeName", "PrizeSingleBall")]*/
        public string Name { get; set; }

        public string Description { get; set; }
        public int Inventory { get; set; }
        public int Attribute { get; set; }
        public bool Publish { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public int KeepDays { get; set; }
        public int ShippingType { get; set; }

        public CreateViewModel()
        {
            GUID = Guid.NewGuid();
            CreateDateTime = DateTime.UtcNow;
            UpdateDateTime = DateTime.UtcNow;
        }
        public bool IsBig { get; set; }
        public int PrizeClass { get; set; }
        public IEnumerable<Tuple<int, string, string>> PrizeClassName
        {
            get
            {
                yield return new Tuple<int, string, string>(0, "小獎", "checked");
                yield return new Tuple<int, string, string>(1, "大獎", "");
            }
        }

        public static IEnumerable<Tuple<int, string,string>> AttributeNames
        {
            get
            {
                yield return new Tuple<int, string,string>(1, "實體", "checked");
                yield return new Tuple<int, string,string>(0, "虛擬", "");
                yield return new Tuple<int, string,string>(2, "現金", "");
            }
        }

    }
}



