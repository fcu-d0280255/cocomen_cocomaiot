using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using System.ComponentModel.DataAnnotations;


namespace Cocoma.ClawApp.Business.Attributes
{
    class PrizeNameAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            string Name = (string)value;
            if (PrizeValidServant.AnyName(Name))
            {
                ErrorMessage = "獎品名稱重複";
                return false;
            }

            return true;
        }
    }
}
