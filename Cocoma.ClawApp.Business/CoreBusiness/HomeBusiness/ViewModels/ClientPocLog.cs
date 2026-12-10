
using System;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.CoreBusiness.HomeBusiness.ViewModels
{
    public class ClientPocLog
    {
        public string Type { get; set; }

        public int IncreaseAmount { get; set; }
        public int DecreaseAmount { get; set; }

        public DateTime CreateDateTime { get; set; }

        public string Memo { get; set; }
    }
}
