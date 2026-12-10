using System;
using System.Reflection;
using System.Text;

namespace Binodata.Web.Common.Extensions.Scaffold
{
    public class HtmlTagBuilder : IDisposable
    {
        private readonly StringBuilder html;
        private readonly string tag;

        public HtmlTagBuilder(StringBuilder html, string tag, object attributes)
        {
            this.html = html;
            this.tag = tag;
            AppendAttribute(attributes);
        }

        public void Dispose()
        {
            html.Append("</").Append(tag).Append(">").AppendLine();
        }

        public static void Single(StringBuilder html, string tag, object attributes)
        {
            using (HtmlTagBuilder body = new HtmlTagBuilder(html, tag, attributes))
            { }
        }

        private void AppendAttribute(object attributes)
        {
            html.Append("<").Append(tag);
            foreach (PropertyInfo property in attributes.GetType().GetProperties())
            {
                html.Append(" ").Append(property.Name).Append("=")
                        .Append("\"").Append(property.GetValue(attributes).ToString()).Append("\"");
            }
            html.Append(">").AppendLine();
        }
    }
}
