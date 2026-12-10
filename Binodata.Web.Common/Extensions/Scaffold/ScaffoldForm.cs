using Binodata.Web.Common.ViewModel;

using System.Reflection;
using System.Text;
using System.Web.Mvc;

namespace Binodata.Web.Common.Extensions.Scaffold
{
    public static partial class ScaffoldForm
    {
        public static MvcHtmlString ToEditForm<Model>(this Model model)
        {
            StringBuilder html = new StringBuilder();
            foreach (PropertyInfo property in typeof(Model).GetProperties())
            {
                if (property.HasDisplayName())
                    html.AppendFormat( model.ScaffoldBy(property) ).AppendLine();
            }
            return MvcHtmlString.Create(html.ToString());
        }

        private static string ScaffoldBy<Model>(this Model model, PropertyInfo property)
        {
            if (property.PropertyType == typeof(SelectOneOrZero))
                return model.Radio(property);
            else if (property.PropertyType == typeof(SelectZeroOrMany))
                return model.ComboBox(property);
            else if (property.PropertyType == typeof(Toggle))
                return model.Toggle(property);
            else
                return model.Input(property);
        }
    }

    /// <summary>
    ///  Toggle
    /// </summary>
    public static partial class ScaffoldForm
    {
        private static string Toggle<Model>(this Model model, PropertyInfo property)
        {
            StringBuilder result = new StringBuilder();
            result.Append("<fieldset>");

            result.AppendFormat("<legend>{0}</legend>", property.DisplayName());
            result.Append( model.ToggleType(property) );

            result.Append("</fieldset>");
            return result.ToString();
        }

        private static string ToggleType<Model>(this Model model, PropertyInfo property)
        {
            Toggle toggle = property.GetValue(model) as Toggle;

            return model.ToggleType(property, toggle);
        }

        private static string ToggleType<Model>(this Model model, PropertyInfo property, Toggle toggle)
        {
            StringBuilder result = new StringBuilder();

            result.Append("<div class='form-group radio'>");
            result.AppendFormat("<input type='radio' name='{0}.{1}.Value' value='true' {2}>", typeof(Model).Name, property.Name, toggle.Value ? "checked" : "");
            result.AppendFormat("<label class='control-label'>{0}</label>", toggle.ON);
            result.Append("</div>");

            result.Append("<div class='form-group radio'>");
            result.AppendFormat("<input type='radio' name='{0}.{1}.Value' value='false' {2}>", typeof(Model).Name, property.Name, !toggle.Value ? "checked" : "");
            result.AppendFormat("<label class='control-label'>{0}</label>", toggle.OFF);
            result.Append("</div>");


            return result.ToString();
        }
    }

        /// <summary>
        ///  Combo Box
        /// </summary>
    public static partial class ScaffoldForm
    {
        private static string ComboBox<Model>(this Model model, PropertyInfo property)
        {
            StringBuilder result = new StringBuilder();
            result.Append("<fieldset>");

            result.AppendFormat("<legend>{0}</legend>", property.DisplayName());
            result.AppendFormat(model.ComboType(property));

            result.Append("</fieldset>");
            return result.ToString();
        }


        private static string ComboType<Model>(this Model model, PropertyInfo property)
        {
            SelectZeroOrMany select = property.GetValue(model) as SelectZeroOrMany;

            return model.ComboType(property, select);
        }

        private static string ComboType<Model>(this Model model, PropertyInfo property, SelectZeroOrMany select)
        {
            StringBuilder result = new StringBuilder();

            foreach (Item item in select.SelectSet)
                result.Append(model.ScaffoldCombo(property, item.Name, item.Id, select.IdList.Contains(item.Id)));

            return result.ToString();
        }

        private static string ScaffoldCombo<Model>(this Model model, PropertyInfo property, string label, int? value, bool isChecked = false)
        {
            StringBuilder result = new StringBuilder();

            result.Append("<div class='form-group checkbox'>");
            result.AppendFormat("<input type='checkbox' name='{0}.{1}.IdList' value='{2}' {3}>", typeof(Model).Name, property.Name, value, isChecked ? "checked" : "");
            result.AppendFormat("<label class='control-label'>{0}</label>", label);
            result.Append("</div>");

            return result.ToString();
        }
    }

    /// <summary>
    ///  基本Input Form
    /// </summary>
    public static partial class ScaffoldForm
    {
        private static string Input<Model>(this Model model, PropertyInfo property)
        {
            StringBuilder result = new StringBuilder();
            result.Append("<div class='form-group'>");

            result.AppendFormat("<label class='control-label'>{0}</label>", property.DisplayName());
            result.Append(model.InputType(property));

            result.Append("</div>");
            return result.ToString();
        }

        private static string InputType<Model>(this Model model, PropertyInfo property)
        {
            string type = property.PropertyType.IsValueType ? "number" : "text";
            return string.Format("<input type='{0}' class='form-control'  name='{1}.{2}' value='{3}'>", type, typeof(Model).Name, property.Name, model.GetValue(property));
        }
    }

    /// <summary>
    ///  SelectOneOrZero
    /// </summary>
    public static partial class ScaffoldForm
    {
        private static string Radio<Model>(this Model model, PropertyInfo property)
        {
            StringBuilder result = new StringBuilder();
            result.Append("<fieldset>");

            result.AppendFormat("<legend>{0}</legend>", property.DisplayName());
            result.AppendFormat(model.RadioType(property));

            result.Append("</fieldset>");
            return result.ToString();
        }

        private static string RadioType<Model>(this Model model, PropertyInfo property)
        {
            SelectOneOrZero select = property.GetValue(model) as SelectOneOrZero;

            return model.RadioType(property, select);
        }

        private static string RadioType<Model>(this Model model, PropertyInfo property, SelectOneOrZero select)
        {
            StringBuilder result = new StringBuilder();

            foreach (Item item in select.SelectSet)
                result.Append(model.ScaffoldRadio ( property, item.Name, item.Id, item.Id == select.Id ));

            result.Append(model.ScaffoldRadio( property, "empty", null));
            return result.ToString();
        }
        
        private static string ScaffoldRadio<Model>(this Model model, PropertyInfo property, string label, int? value, bool isChecked=false)
        {
            StringBuilder result = new StringBuilder();

            result.Append("<div class='form-group'>");
                result.Append("<div class='radio'>");
                    result.AppendFormat("<input type='radio' name='{0}.{1}.Id' value='{2}' {3}>", typeof(Model).Name, property.Name, value, isChecked ? "checked" : "");
                    result.AppendFormat("<label class='control-label'>{0}</label>", label);
                result.Append("</div>");
            result.Append("</div>");

            return result.ToString();
        }
    }
}