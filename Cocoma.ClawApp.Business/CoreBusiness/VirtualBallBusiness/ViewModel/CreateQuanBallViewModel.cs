using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.Attributes;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualBallBusiness.ViewModel
{
    public class CreateQuanBallViewModel
    {
        public Guid GUID { get; set; }

        [BallNumberQuan]
        [DisplayName("彩球編號")]
        [Required]
        public int BallNumber { get; set; }

        public int TypeId { get; set; }

        public DateTime CreateDateTime { get; set; }

        public CreateQuanBallViewModel()
        {
            GUID = Guid.NewGuid();
            CreateDateTime = DateTime.UtcNow;

            var QuantityType = GeneralConstType.GetBallPrizeTypeId(BallPrizeTypeName.Quantity);
            TypeId = QuantityType;
        }
    }
}



