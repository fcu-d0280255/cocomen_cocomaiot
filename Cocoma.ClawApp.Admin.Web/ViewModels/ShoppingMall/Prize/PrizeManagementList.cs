using Cocoma.ClawApp.Business.Models.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Prize
{ 
    public class PrizeManagementList : PrizeList
    {
        public bool IsPublic { get; set; }
        public long SortWeight { get; set; }
        public List<MallCatalog> Catalogs { get; set; }
    }
}