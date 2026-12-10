using System.Reflection;
using System.Web.Mvc;
using System.Web.Mvc.Html;

namespace Binodata.Web.Common.Extensions.Scaffold
{
    public class HtmlHelperSupport
    {
        public MvcHtmlString LabelFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            return MvcHtmlString.Create(string.Empty);
        }

        public MvcHtmlString TextBoxFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            return MvcHtmlString.Create(string.Empty);
        }

        public MvcHtmlString ValidationMessageFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            return MvcHtmlString.Create(string.Empty);
        }

        public MvcHtmlString HiddenFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property)
        {
            return MvcHtmlString.Create(string.Empty);
        }
    }

    public class HtmlHelperSupport<T1> : HtmlHelperSupport
    {

        public new MvcHtmlString LabelFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            if (property.PropertyType == typeof(T1))
                return Html.LabelFor(model.GetPropertyExpress(default(T1), property.Name), htmlAttributes);
            else
                return base.LabelFor(Html, model, property, htmlAttributes);
        }

        public new MvcHtmlString TextBoxFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            if (property.PropertyType == typeof(T1))
                return Html.TextBoxFor(model.GetPropertyExpress(default(T1), property.Name), htmlAttributes);
            else
                return base.TextBoxFor(Html, model, property, htmlAttributes);
        }

        public new MvcHtmlString ValidationMessageFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            if (property.PropertyType == typeof(T1))
                return Html.ValidationMessageFor(model.GetPropertyExpress(default(T1), property.Name), "", htmlAttributes);
            else
                return base.ValidationMessageFor(Html, model, property, htmlAttributes);
        }

        public new MvcHtmlString HiddenFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property)
        {
            if (property.PropertyType == typeof(T1))
                return Html.HiddenFor(model.GetPropertyExpress(default(T1), property.Name));
            else
                return base.HiddenFor(Html, model, property);
        }
    }

    public class HtmlHelperSupport<T1, T2> : HtmlHelperSupport<T2>
    {
        public new MvcHtmlString LabelFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            if (property.PropertyType == typeof(T1))
                return Html.LabelFor(model.GetPropertyExpress(default(T1), property.Name), htmlAttributes);
            else
                return base.LabelFor(Html, model, property, htmlAttributes);
        }

        public new MvcHtmlString TextBoxFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            if (property.PropertyType == typeof(T1))
                return Html.TextBoxFor(model.GetPropertyExpress(default(T1), property.Name), htmlAttributes);
            else
                return base.TextBoxFor(Html, model, property, htmlAttributes);
        }

        public new MvcHtmlString ValidationMessageFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            if (property.PropertyType == typeof(T1))
                return Html.ValidationMessageFor(model.GetPropertyExpress(default(T1), property.Name), "", htmlAttributes);
            else
                return base.ValidationMessageFor(Html, model, property, htmlAttributes);
        }

        public new MvcHtmlString HiddenFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property)
        {
            if (property.PropertyType == typeof(T1))
                return Html.HiddenFor(model.GetPropertyExpress(default(T1), property.Name));
            else
                return base.HiddenFor(Html, model, property);
        }
    }

    public class HtmlHelperSupport<T1, T2, T3> : HtmlHelperSupport<T2, T3>
    {
        public new MvcHtmlString LabelFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            if (property.PropertyType == typeof(T1))
                return Html.LabelFor(model.GetPropertyExpress(default(T1), property.Name), htmlAttributes);
            else
                return base.LabelFor(Html, model, property, htmlAttributes);
        }

        public new MvcHtmlString TextBoxFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            if (property.PropertyType == typeof(T1))
                return Html.TextBoxFor(model.GetPropertyExpress(default(T1), property.Name), htmlAttributes);
            else
                return base.TextBoxFor(Html, model, property, htmlAttributes);
        }

        public new MvcHtmlString ValidationMessageFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            if (property.PropertyType == typeof(T1))
                return Html.ValidationMessageFor(model.GetPropertyExpress(default(T1), property.Name), "", htmlAttributes);
            else
                return base.ValidationMessageFor(Html, model, property, htmlAttributes);
        }

        public new MvcHtmlString HiddenFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property)
        {
            if (property.PropertyType == typeof(T1))
                return Html.HiddenFor(model.GetPropertyExpress(default(T1), property.Name));
            else
                return base.HiddenFor(Html, model, property);
        }
    }

    public class HtmlHelperSupport<T1, T2, T3,T4> : HtmlHelperSupport<T2, T3,T4>
    {
        public new MvcHtmlString LabelFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            if (property.PropertyType == typeof(T1))
                return Html.LabelFor(model.GetPropertyExpress(default(T1), property.Name), htmlAttributes);
            else
                return base.LabelFor(Html, model, property, htmlAttributes);
        }

        public new MvcHtmlString TextBoxFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            if (property.PropertyType == typeof(T1))
                return Html.TextBoxFor(model.GetPropertyExpress(default(T1), property.Name), htmlAttributes);
            else
                return base.TextBoxFor(Html, model, property, htmlAttributes);
        }

        public new MvcHtmlString ValidationMessageFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            if (property.PropertyType == typeof(T1))
                return Html.ValidationMessageFor(model.GetPropertyExpress(default(T1), property.Name), "", htmlAttributes);
            else
                return base.ValidationMessageFor(Html, model, property, htmlAttributes);
        }

        public new MvcHtmlString HiddenFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property)
        {
            if (property.PropertyType == typeof(T1))
                return Html.HiddenFor(model.GetPropertyExpress(default(T1), property.Name));
            else
                return base.HiddenFor(Html, model, property);
        }
    }

    public class HtmlHelperSupport<T1, T2, T3, T4,T5> : HtmlHelperSupport<T2, T3, T4,T5>
    {
        public new MvcHtmlString LabelFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            if (property.PropertyType == typeof(T1))
                return Html.LabelFor(model.GetPropertyExpress(default(T1), property.Name), htmlAttributes);
            else
                return base.LabelFor(Html, model, property, htmlAttributes);
        }

        public new MvcHtmlString TextBoxFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            if (property.PropertyType == typeof(T1))
                return Html.TextBoxFor(model.GetPropertyExpress(default(T1), property.Name), htmlAttributes);
            else
                return base.TextBoxFor(Html, model, property, htmlAttributes);
        }

        public new MvcHtmlString ValidationMessageFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property, object htmlAttributes)
        {
            if (property.PropertyType == typeof(T1))
                return Html.ValidationMessageFor(model.GetPropertyExpress(default(T1), property.Name), "", htmlAttributes);
            else
                return base.ValidationMessageFor(Html, model, property, htmlAttributes);
        }

        public new MvcHtmlString HiddenFor<Model>(HtmlHelper<Model> Html, Model model, PropertyInfo property)
        {
            if (property.PropertyType == typeof(T1))
                return Html.HiddenFor(model.GetPropertyExpress(default(T1), property.Name));
            else
                return base.HiddenFor(Html, model, property);
        }
    }
}
