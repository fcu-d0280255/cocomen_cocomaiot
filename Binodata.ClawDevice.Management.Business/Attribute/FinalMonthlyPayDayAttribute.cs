using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Business.Attribute
{
    /// <summary>
    /// 收租,新增更新收租日
    /// </summary>
    public class FinalMonthlyPayDayAttribute : ValidationAttribute, IClientValidatable
    {
        public override bool IsValid(object value)
        {
            return true;
        }

        public IEnumerable<ModelClientValidationRule> GetClientValidationRules(ModelMetadata metadata, ControllerContext context)
        {
            var rule = new ModelClientValidationRule();
            rule.ErrorMessage = "若系統收租為是，收租日必須介於1到28；若系統收租為否，收租日必須等於0。";
            rule.ValidationType = "finalmonthlypayday";
            yield return rule;
        }
    }
}
