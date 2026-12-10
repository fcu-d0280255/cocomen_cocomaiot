using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.SharedRewardBusiness.ViewModels
{
    public class SharedRewardUpdateViewModel
    {
        public int Id { get; set; }
        [Required]
        public string TypeName { get; set; }
        [Required]
        public int LayerSR { get; set; }
        [Required]
        public int UpperLayerSR { get; set; }
    }
}
