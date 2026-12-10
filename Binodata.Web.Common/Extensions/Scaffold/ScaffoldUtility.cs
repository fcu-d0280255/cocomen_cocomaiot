using Binodata.Web.Common.Attribute;
using System.ComponentModel;
using System.Reflection;


namespace Binodata.Web.Common.Extensions.Scaffold
{
    public static class ScaffoldUtility
    {
        public static string Scaffold<T>(this T model, PropertyInfo property)
        {
            ScaffoldPropertyAttribute scaffold = property.GetCustomAttribute(typeof(ScaffoldPropertyAttribute)) as ScaffoldPropertyAttribute;
            if (scaffold == null)
                return model.GetValue(property);
            else
                return scaffold.Call(property.GetValue(model));
        }

        public static string GetValue<T>(this T model, PropertyInfo property)
        {
            return (model == null || property.GetValue(model) == null) ? string.Empty : property.GetValue(model).ToString();
        }

        public static string DisplayName(this PropertyInfo property)
        {
            return (property.GetCustomAttribute(typeof(DisplayNameAttribute)) as DisplayNameAttribute).DisplayName;
        }

        public static bool HasDisplayName(this PropertyInfo property)
        {
            return property.GetCustomAttribute(typeof(DisplayNameAttribute)) as DisplayNameAttribute != null;
        }
    }
}