using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Business.Attribute
{
    /// <summary>
    /// 緯度座標的整數須介於 -90 和 90 之間( google map api )
    /// </summary>
    class LatitudeAttribute : ValidationAttribute, IClientValidatable
    {
        public override bool IsValid(object value)
        {
            return true;
        }

        public IEnumerable<ModelClientValidationRule> GetClientValidationRules(ModelMetadata metadata, ControllerContext context)
        {
            var rule = new ModelClientValidationRule();
            rule.ErrorMessage = "緯度座標的整數須介於 -90 和 90 之間( google map api )";
            rule.ValidationType = "latitude";
            yield return rule;
        }
    }
}
