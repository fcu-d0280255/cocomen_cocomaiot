using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.Attributes;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualBallBusiness.ViewModel
{
    public class CreateProbBallViewModel
    {
        public Guid GUID { get; set; }

        [BallNumberProb]
        [DisplayName("彩球編號")]
        [Required]
        public int BallNumber { get; set; }

        public int TypeId { get; set; }

        [Required]
        [DisplayName("權重")]
        public int Value { get; set; }

        public DateTime CreateDateTime { get; set; }

        public CreateProbBallViewModel()
        {
            GUID = Guid.NewGuid();
            CreateDateTime = DateTime.UtcNow;

            var ProbabilityType = GeneralConstType.GetBallPrizeTypeId(BallPrizeTypeName.probability);
            TypeId = ProbabilityType;
        }
    }
}
