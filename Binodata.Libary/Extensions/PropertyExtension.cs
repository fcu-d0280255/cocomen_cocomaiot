using System;

namespace Binodata.Libary.Extensions
{
    public static class PropertyExtension
    {
        public static bool HasProperty(this Type type, string propertyName)
        {
            return type.GetProperty(propertyName) != null;
        }
    }
}
