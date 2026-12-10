
using Binodata.IoT.Library.Helper;
using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.PhotoBusiness.ViewModel
{
    public class CreateViewModel
    {
        public string FileName { get; set; }
        public DateTime CreateDateTime { get; set; }

        public CreateViewModel()
        {
            CreateDateTime = DateTime.UtcNow;
        }
    }
}
