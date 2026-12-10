using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.ViewModels.Mall;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualPrizeBusiness.ViewModels
{
    public class VirtualPrizeCreateViewModel
    {
        public Guid GUID { get; set; }
        public int AttributeId { get; set; }
        [Required]
        [System.Web.Mvc.Remote("HasVirtualPrizeName", "VirtualPrize")]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        public string ExURL { get; set; }
        public IEnumerable<long> ThumbList { get; set; }
        [Required]
        [Range(0,int.MaxValue,ErrorMessage ="兌獎券數量不得小於0")]
        public int Inventory { get; set; }
        public bool IsAudit { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        [Required]
        public DateTime DueDateTime { get; set; }
        public int KeepDays { get; set; }
        public int ShippingType { get; set; }
        public int RecycleDeposit { get; set; }
        public int RecycleCoin { get; set; }
        public int RecycleStatus { get; set; }
        public List<SelectListItem> RecycleStatusList {
            get {
                var items = typeof(RecycleCurrencyStatusEnum).ToDictionary().Select(m => new SelectListItem()
                {
                    Text = m.Value,
                    Value = m.Key.ToString()
                }).ToList();

                return items;
            }
        }

        public VirtualPrizeCreateViewModel()
        {
            GUID = Guid.NewGuid();
            CreateDateTime = DateTime.UtcNow;
            UpdateDateTime = DateTime.UtcNow;
            DueDateTime = DateTime.UtcNow;
            AttributeId = (int)PrizeAttributeName.Virtual;
        }
    }
}
