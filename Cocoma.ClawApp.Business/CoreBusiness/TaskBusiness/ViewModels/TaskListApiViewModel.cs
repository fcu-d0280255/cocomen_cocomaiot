using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.TaskBusiness.ViewModels
{
    public class TaskListApiViewModel
    {
        public Guid GUID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string PrizeType { get; set; }
        public string PrizeInfo { get; set; }
        public string TaskType { get; set; }
        public string Count { get; set; }
        public bool Status { get; set; }
    }
}
