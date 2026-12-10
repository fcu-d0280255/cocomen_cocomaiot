using System;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;


namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel
{
    public class PrizeBasicViewModel
    {
        public string ThumbUrl { get; set; }
        public int BallNumber { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Inventory { get; set; }
        public int Attribute { get; set; }
        public bool Publish { get; set; }


        public DateTime CreateDateTime { private get; set; }
        public string CreateTime
        {
            get
            {
                return CreateDateTime.Regular();
            }
        }


        public DateTime? UpdateDateTime { private get; set; }
        public string UpdateTime
        {
            get
            {
                return UpdateDateTime.Regular();
            }
        }
    }
}
