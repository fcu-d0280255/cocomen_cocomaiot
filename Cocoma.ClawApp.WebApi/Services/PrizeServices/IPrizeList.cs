using Binodata.IoT.Library.DataResult;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.WebApi.Services.PrizeServices
{
   public interface IPrizeList
    {
        object GetPrizeList(ListPrizeApiViewModel vm, string UserPhone);
    }
}
