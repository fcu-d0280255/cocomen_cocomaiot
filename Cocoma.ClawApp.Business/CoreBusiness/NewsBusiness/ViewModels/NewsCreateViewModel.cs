using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness.ViewModels
{
    public class NewsCreateViewModel
    {
        [Required]
        [DisplayName("標題")]
        public string Title { get; set; }

        [Required]
        [DisplayName("內文")]
        public string Content { get; set; }
        public string Url { get; set; }
        public string Creator { get; set; }
        public System.DateTime CreateDateTime { get; set; }
        public string Updator { get; set; }
        public Nullable<System.DateTime> UpdateDateTime { get; set; }
        public IEnumerable<long> ThumbList { get; set; }

        public NewsCreateViewModel()
        {
            CreateDateTime = DateTime.UtcNow;
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}
