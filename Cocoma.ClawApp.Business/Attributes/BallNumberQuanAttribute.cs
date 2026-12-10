using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness;
using System.ComponentModel.DataAnnotations;

namespace Cocoma.ClawApp.Business.Attributes
{
    class BallNumberQuanAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            int BallNumber = (int)value;
            if (BallNumber > 99 || BallNumber < 1)
            {
                ErrorMessage = "編號 1 至 99";
                return false;
            }
            
            if( BallServant.Any(BallNumber)  )
            {
                ErrorMessage = "編號重複";
                return false;
            }

            return true;
        }
    }
}
