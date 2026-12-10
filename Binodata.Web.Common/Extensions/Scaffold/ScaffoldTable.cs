using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Web.Mvc;

namespace Binodata.Web.Common.Extensions.Scaffold
{
    public static class ScaffoldTable
    {
        public static MvcHtmlString ToTableHeader<T>(this IEnumerable<T> models)
        {
            StringBuilder html = new StringBuilder();
            foreach (PropertyInfo property in typeof(T).GetProperties())
            {
                if (property.HasDisplayName())
                    html.AppendFormat("<th>{0}</th>", property.DisplayName());
            }

            return MvcHtmlString.Create(html.ToString());
        }

        public static MvcHtmlString ToTableData<T>(this T model)
        {
            StringBuilder html = new StringBuilder();
            foreach (PropertyInfo property in typeof(T).GetProperties())
            {
                if (property.HasDisplayName())
                    html.AppendFormat("<td>{0}</td>", model.Scaffold(property)).AppendLine();
            }
            return MvcHtmlString.Create(html.ToString());
        }
    }
}