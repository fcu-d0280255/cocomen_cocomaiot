using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Web.Mvc;

namespace Binodata.Web.Common.Extensions.Scaffold
{
    public static class ScaffoldDisplay
    {
        public static MvcHtmlString ToDisplay<Model>(this Model model)
        {
            StringBuilder html = new StringBuilder();
            foreach (PropertyInfo property in typeof(Model).GetProperties())
            {
                if (property.HasDisplayName())
                    html.Append( model.Template(property) ).AppendLine();
            }
            return MvcHtmlString.Create( html.ToString() );
        }

        private static string Template<Model>(this Model model, PropertyInfo property)
        {
            StringBuilder result = new StringBuilder();
            result.Append("<div class='form-group'>");

            result.AppendFormat("<label class='control-label'>{0}</label>", property.DisplayName());
            result.Append(model.DisplayByType(property));

            result.Append("</div>");
            return result.ToString();
        }

        private static string DisplayByType<Model>(this Model model, PropertyInfo property)
        {
            if (property.PropertyType == typeof(List<string>))
                   return Scaffold( property.GetValue(model) as List<string> );
            else 
                   return string.Format("<input type='text' class='form-control'  value='{0}' disabled>", model.GetValue(property));
        }

        private static string Scaffold(List<string> list)
        {
            if (list == null)
                return "null";

            StringBuilder result = new StringBuilder();
            result.Append("<ul>");
            foreach (string e in list)
                result.AppendFormat("<li>{0}</li>", e);
            result.Append("</ul>");

            return result.ToString();
        }
    }
}