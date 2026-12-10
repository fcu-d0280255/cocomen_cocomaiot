using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.Mall
{
    public static class EnumExtenstions
    {
        public static string ToDescription(this Enum value)
        {
            return value.GetType()
                        .GetRuntimeField(value.ToString())
                        .GetCustomAttributes<System.ComponentModel.DescriptionAttribute>()
                        .FirstOrDefault() ?.Description ?? value.ToString();
        }

        public static List<KeyValuePair<int, string>> ToKeyValueList(this Type type)
        {
            if (!type.IsEnum)
                return new List<KeyValuePair<int, string>>();

            return Enum.GetValues(type)
                       .Cast<object>()
                       .Where(f => !((Enum)f).IsIgnored())
                       .Select(m => new KeyValuePair<int, string>((int)m, ((Enum)m).ToDescription()))
                       .ToList();
        }

        public static Dictionary<int, string> ToDictionary(this Type type, IEnumerable<Enum> elimination = null)
        {
            if (!type.IsEnum)
                return new Dictionary<int, string>();

            return Enum.GetValues(type)
                       .Cast<object>()
                       .Where(m => !((Enum)m).IsIgnored() && (elimination == null || elimination.Count() <= 0 || !elimination.Any(n => Enum.Equals(n, m))))
                       .OrderBy(m => m)
                       .ToDictionary(m => (int)m, n => ((Enum)n).ToDescription());
        }

        private static bool IsIgnored(this Enum value)
        {
            if (value == null)
            {
                throw new ArgumentException("value");
            }

            string name = value.ToString();
            var fieldInfo = value.GetType().GetField(name);

            return fieldInfo == null /*|| fieldInfo.IsDefined(typeof(IgnoreAttribute), true)*/;
        }
    }
}
