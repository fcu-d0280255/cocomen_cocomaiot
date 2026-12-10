using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness.ViewModels
{
    public class ActivityPrizeCreateTitleViewModel
    {
        [Required]
        public Guid GUID { get; set; }
        [Required]
        [System.Web.Mvc.Remote("HasPrizeTitle", "ActivityPrize")]
        public string Title { get; set; }
        [Required]
        public int Attribute { get; set; }
        [Required]
        public DateTime StartDateTime { get; set; }
        [Required]
        public DateTime DueDateTime { get; set; }

        public IEnumerable<SelectListItem> AttributeList { get; set; }

        public ActivityPrizeCreateTitleViewModel()
        {
            GUID = Guid.NewGuid();
            StartDateTime = DateTime.UtcNow;
            DueDateTime = DateTime.UtcNow;
        }
    }
}
