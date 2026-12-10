using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness.ViewModels
{
    public class NewsUpdateViewModel
    {
        public long id { get; set; }
        
        [Required]
        [DisplayName("標題")]
        public string Title { get; set; }

        [DisplayName("內文")]
        public string Content { get; set; }
        public string Url { get; set; }
        public Nullable<System.DateTime> UpdateDateTime { get; set; }
        public IEnumerable<long> ThumbList { get; set; }

        public IEnumerable<Photo> Photos { get; set; }

        public NewsUpdateViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}
