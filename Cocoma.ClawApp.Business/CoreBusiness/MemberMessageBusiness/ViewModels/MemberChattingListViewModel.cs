using Binodata.ClawDevice.Management.Business.CoreBusiness.PhotoBusiness.ViewModel;
using Binodata.IoT.Library.Format.DateFormat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberMessageBusiness.ViewModels
{
    public class MemberChattingListViewModel
    {
        public Guid GUID { get; set; }
        public string Account { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string CategoryName { get; set; }
        public string StatusName { get; set; }
        public string Url { get; set; }
        public bool IsRead { get; set; }
        public bool IsHidden { get; set; }
        public DateTime CreateDateTime { get; set; }
        public Guid? ActivityPrizeGUID { get; set; }
        public IEnumerable<string> PicUrl { get; set; }
        public int Source { get; set; }

        public string CreateTimeString {
            get {
                return CreateDateTime.Regular();
            }
        }

    }

}
