using Cocoma.ClawApp.Business.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mall.ViewModels
{
    public class MallPrizeListRequestViewModel : GetPageViewModel
    {
        public string CatalogId { get; set; }
        public string SearchSign { get; set; }
    }
}
