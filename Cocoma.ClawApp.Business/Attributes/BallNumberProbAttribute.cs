using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Attributes
{
    public class BallNumberProbAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            int BallNumber = (int)value;
            if (BallNumber > 199 || BallNumber < 101)
            {
                ErrorMessage = "編號 101 至 199";
                return false;
            }

            if (BallServant.Any(BallNumber))
            {
                ErrorMessage = "編號重複";
                return false;
            }

            return true;
        }
    }
}
