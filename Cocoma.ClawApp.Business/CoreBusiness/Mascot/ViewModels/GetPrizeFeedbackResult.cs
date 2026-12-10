using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mascot.ViewModels
{
    public class GetPrizeFeedbackResult
    {
        public bool IsSucess { get; set; } = false;
        public long PrizeId { get; set; }
        public Guid PrizeGuid { get; set; } = Guid.Empty;
        public string PrizeName { get; set; } = string.Empty;
        public int PrizeShippingType { get; set; } = 0;
        public string Message { get; set; } = string.Empty;
        public string PrizeDescription { get; set; } = string.Empty;
        public string PrizePictureUrl { get; set; } = string.Empty;
        public bool IsPrizeVirtual { get; set; } = false;
        public bool IsPrizeReservation { get; set; } = false;
    }
}
