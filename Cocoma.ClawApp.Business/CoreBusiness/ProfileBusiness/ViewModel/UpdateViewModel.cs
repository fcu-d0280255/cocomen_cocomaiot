
using Binodata.IoT.Library.Helper;
using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness.ViewModel
{
    public class UpdateViewModel
    {
        public UpdateViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;
        }
        public string Name { get; set; }
        public int? Gender { get; set; }
        public string Birthday { get; set; }
        public int Deposit { get; set; }
        public DateTime? UpdateDateTime { get; private set; }
        public int MarkStatus { get; set; }
        public string MarkMemo { get; set; }
    }
}
