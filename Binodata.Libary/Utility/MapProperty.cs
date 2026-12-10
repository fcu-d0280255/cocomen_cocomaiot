using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Binodata.Libary.Utility
{
    public static class MapProperty
    {
        public static To Mapping<To, From>(From from, Action<To> _override)
            where To : new()
        {
            To to = new To();

            MappingHelper(to, from);
            _override(to);
            return to;
        }

        public static To Mapping<To, From>(From from)
            where To : new()
        {
            return Mapping<To, From>(from, to => { });
        }

        public static IEnumerable<To> MapAll<To, From>(IEnumerable<From> froms)
            where To : new()
        {
            return froms.Select(  from => Mapping<To,From>(from) );
        }

        public static void OverrideBy<To, From>(this To to, From from)
        {
            MappingHelper(to, from);
        }

        public delegate void Procedure();

        public static void OverrideBy<To, From>(this To to, From from, Procedure _override)
        {
            MappingHelper(to, from);
            _override();
        }

        public static T Clone<T>(T obj)
            where T : new()
        {
            return MapProperty.Mapping<T,T>(obj);
        }
        
        public static IDictionary<string,object> ToDictionary<T>(this T obj)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            foreach (PropertyInfo property in typeof(T).GetProperties())
                result[property.Name] = property.GetValue(obj);

            return result;
        }

        public static IEnumerable<string> PropertyNames<T>(this T obj)
        {
            return from property in typeof(T).GetProperties()
                   select property.Name;
        }

        public static void SetProperty<T,Value>(this T obj, string name, Value value)
        {
            foreach (PropertyInfo property in typeof(T).GetProperties())
            {
                if (property.Name == name && property.PropertyType == typeof(Value))
                    property.SetValue( obj, value);
            }
        }


        private static void MappingHelper<To, From>(To to, From from)
        {
            foreach (PropertyInfo fromProperty in typeof(From).GetProperties())
            {
                foreach (PropertyInfo toProperty in typeof(To).GetProperties())
                {
                    if (IsMappingPermit(toProperty, fromProperty))
                        toProperty.SetValue(to, fromProperty.GetValue(from));
                }
            }
        }

        private static bool IsMappingPermit(PropertyInfo toProperty, PropertyInfo fromProperty)
        {
            return fromProperty.Name == toProperty.Name &&
                fromProperty.PropertyType == toProperty.PropertyType &&
                toProperty.SetMethod != null && 
                fromProperty.GetMethod != null;
        }
    }
}
