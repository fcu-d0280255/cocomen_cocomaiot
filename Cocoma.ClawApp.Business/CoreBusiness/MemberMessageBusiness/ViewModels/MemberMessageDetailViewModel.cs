using Binodata.ClawDevice.Management.Business.CoreBusiness.PhotoBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberMessageBusiness.ViewModels
{
    public class MemberMessageDetailViewModel
    {
        public long Id { get; set; }
        public string Account { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Url { get; set; }
        public bool IsRead { get; set; }
        public bool IsHidden { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public string ActivityPrizeTitle { get; set; }
        public IEnumerable<Photo> Photos { get; set; }
    }
}
