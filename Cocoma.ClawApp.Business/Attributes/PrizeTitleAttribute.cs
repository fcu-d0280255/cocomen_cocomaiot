using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using System.ComponentModel.DataAnnotations;


namespace Cocoma.ClawApp.Business.Attributes
{
    class PrizeTitleAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            string Title = (string)value;
            if( PrizeValidServant.AnyTitle(Title) )
            {
                ErrorMessage = "獎項重複";
                return false;
            }

            return true;
        }
    }
}
