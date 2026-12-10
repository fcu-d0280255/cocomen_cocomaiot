using System;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;


namespace Cocoma.ClawApp.Business.CoreBusiness.BallBusiness.ViewModel
{
    public class ApiDetailsViewModel
    {
        public string ThumbUrl { get; set; }
        public int PrizeNumber { get; set; }
        public string Name { get; set; }
        public  int RemainNumber { get; set; }
        public  int Attribute { get; set; }
        public  int GameType { get; set; }
        public  bool Publish { get; set; }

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

        public ApiDetailsViewModel()
        {
            ThumbUrl = "http://13.78.50.204/prize.jpg";
        }
    }
}
