using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.TaskBusiness.ViewModels
{
    public class TaskCreateViewModel
    {
        public Guid GUID { get; set; }
        [Required]
        public string Title { get; set; }
        public string Content { get; set; }
        [Required]
        public long ActivityPrizeId { get; set; }
        [Required]
        public int Type { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "不得小於1")]
        public int Count { get; set; }
        public IEnumerable<SelectListItem> ActivityPrizeList { get; set; }
        public IEnumerable<SelectListItem> TypeList { get; set; }

        public TaskCreateViewModel()
        {
            GUID = Guid.NewGuid();
        }
    }
}
