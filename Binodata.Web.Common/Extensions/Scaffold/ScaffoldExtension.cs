using Binodata.Libary.Utility;
using Binodata.Web.Common.Attribute;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Text;
using System.Web.Mvc;

namespace Binodata.Web.Common.Extensions.Scaffold
{
    public static partial class ScaffoldExtenstion
    {
        public static MvcHtmlString ScaffoldDisplayTable<T>(this HtmlHelper<IEnumerable<T>> Html, IEnumerable<T> models)
        {
            StringBuilder html = new StringBuilder();

            using (HtmlTagBuilder table = new HtmlTagBuilder(html, "table", new { @class = "table table-inverse" }))
            {
                using (HtmlTagBuilder tr = new HtmlTagBuilder(html, "tr", new { }))
                {
                    html.Append(Html.TableHeader());
                }

                html.Append(Html.TableBody(models));
            }

            return MvcHtmlString.Create(html.ToString());
        }

        private static MvcHtmlString TableHeader<T>(this HtmlHelper<IEnumerable<T>> Html)
        {
            StringBuilder html = new StringBuilder();

            foreach (PropertyInfo property in typeof(T).GetProperties())
            {
                DisplayNameAttribute attribute = property.GetCustomAttribute(typeof(DisplayNameAttribute)) as DisplayNameAttribute;
                if (attribute == null)
                    html.AppendFormat("<th>{0}</th>", property.Name);
                else
                    html.AppendFormat("<th>{0}</th>", attribute.DisplayName);
            }

            return MvcHtmlString.Create(html.ToString());
        }
        
        private static MvcHtmlString TableBody<T>(this HtmlHelper<IEnumerable<T>> Html, IEnumerable<T> models)
        {
            StringBuilder html = new StringBuilder();
            foreach (T model in models)
            {
                using (HtmlTagBuilder tr = new HtmlTagBuilder(html, "tr", new { }))
                {
                    html.Append( model.TableData() );
                }
            }
            return MvcHtmlString.Create(html.ToString());
        }

        private static MvcHtmlString TableData<T>(this T model)
        {
            StringBuilder html = new StringBuilder();
            foreach (PropertyInfo property in typeof(T).GetProperties())
            {
                if (model == null || property.GetValue(model)==null)
                    html.Append("<td></td>").AppendLine();
                else
                    html.AppendFormat("<td>{0}</td>", property.GetValue(model).ToString()).AppendLine();
            }
            return MvcHtmlString.Create( html.ToString() );
        }

        private static string EditProperty<T>(this HtmlHelper<T> Html, T model, PropertyInfo property)
        {
            if (property.GetCustomAttribute(typeof(HideAttribute)) == null)
                return Html.TextBox(model, property);
            else
                return helper.HiddenFor(Html, model, property).ToString();
        }
        
        private static MvcHtmlString SubmitForm<T>(this HtmlHelper<T> Html, string title= "提交")
        {
            StringBuilder html = new StringBuilder();
            using(HtmlTagBuilder raw = new HtmlTagBuilder( html, "div", new { @class= "form-group" }))
            {
                using (HtmlTagBuilder col = new HtmlTagBuilder( html, "div", new { @class = "col-md-offset-2 col-md-10" }))
                {
                    HtmlTagBuilder.Single(  html, "input", new { type = "submit", value = title, @class = "btn btn-default" });
                }
            }
            return MvcHtmlString.Create( html.ToString() );
        }

        private static string TextBox<Model>(this HtmlHelper<Model> Html, Model model, PropertyInfo property)
        {
            StringBuilder html = new StringBuilder();

            using (HtmlTagBuilder form = new HtmlTagBuilder(html, "div", new { @class = "form-group" }))
            {
                html.Append(helper.LabelFor(Html, model, property, new { @class = "col-md-2 control-label" }));
                using (HtmlTagBuilder body = new HtmlTagBuilder(html, "div", new { @class = "col-md-10" }))
                {
                    html.Append(helper.TextBoxFor(Html, model, property, new { @class = "form-control" }));
                    html.Append(helper.ValidationMessageFor(Html, model, property, new { @class = "text-danger" }));
                }
            }

            return html.ToString();
        }


        private readonly static HtmlHelperSupport<int, long, double, DateTime, string> helper = new HtmlHelperSupport<int, long, double, DateTime, string>();
    }
}