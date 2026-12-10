using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness.ViewModels
{
    public class ActivityPrizeTitleViewModel
    {
        public int Id { get; set; }
        public Guid GUID { get; set; }
        public string Attribute { get; set; }
        public string Title { get; set; }
        public DateTime StartDatetime { get; set; }
        public DateTime DueDateTime { get; set; }
    }
}
