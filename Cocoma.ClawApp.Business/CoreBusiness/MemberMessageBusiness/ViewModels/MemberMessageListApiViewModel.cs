using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberMessageBusiness.ViewModels
{
    public class MemberMessageListApiViewModel
    {
        public long Id { get; set; }
        public Guid GUID { get; set; }
        public string Account { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Url { get; set; }
        public bool IsRead { get; set; }
        public bool IsHidden { get; set; }
        public string CreateDateTime { get; set; }
        public Guid ActivityPrizeGUID { get; set; }
        public IEnumerable<string> PicUrl { get; set; }
    }
}
