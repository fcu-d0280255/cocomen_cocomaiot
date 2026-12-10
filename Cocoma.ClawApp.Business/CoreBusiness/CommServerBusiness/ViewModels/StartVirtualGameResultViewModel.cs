using Binodata.Web.Common.Models;
using Binodata.Web.Common.Communicate;
using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.CommServerBusiness.ViewModels
{
    public class StartVirtualGameResultViewModel
    {
        public string TaskId { get; set; }
        public int Currency { get; set; }
        public int PocketAmount { get; set; }
    }
}
