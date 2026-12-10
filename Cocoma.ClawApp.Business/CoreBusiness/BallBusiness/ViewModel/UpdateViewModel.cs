using Binodata.IoT.Library.Helper;
using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.BallBusiness.ViewModel
{
    public class UpdateViewModel
    {
        public Guid GUID { get; set; }
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string LongDescription { get; set; }
        public int Attribute { get; set; }
        public int GameType { get; set; }
        public DateTime? UpdateDateTime { get; set; }

        public UpdateViewModel()
        {
            UpdateDateTime = DateTime.UtcNow;
        }
    }
}
