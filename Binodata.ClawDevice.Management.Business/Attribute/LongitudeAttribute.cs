using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Business.Attribute
{
    /// <summary>
    /// 經度座標的整數須介於 -180 和 180 之間( google map api )
    /// </summary>
    public class LongitudeAttribute : ValidationAttribute, IClientValidatable
    {
        public override bool IsValid(object value)
        {
            return true;
        }

        public IEnumerable<ModelClientValidationRule> GetClientValidationRules(ModelMetadata metadata, ControllerContext context)
        {
            var rule = new ModelClientValidationRule();
            rule.ErrorMessage = "經度座標的整數須介於 -180 和 180 之間( google map api )";
            rule.ValidationType = "longitude";
            yield return rule;
        }
    }
}
