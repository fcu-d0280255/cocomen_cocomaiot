using System;

namespace Binodata.Web.Common.Attribute
{
    [AttributeUsage(AttributeTargets.Property)]
    public class ScaffoldPropertyAttribute : System.Attribute
    {
        private IScaffold Scaffold { get; set; }
        public ScaffoldPropertyAttribute(Type type)
        {
            Scaffold = Activator.CreateInstance(type) as IScaffold;
        }

        public string Call(object viewModel)
        {
            if (Scaffold == null)
                return "ScaffoldPropertyAttribute 必須傳入繼承IScaffold的Type,請參照範例";
            else
                return Scaffold.Call(viewModel);
        }
    }

    public interface IScaffold
    {
        string Call(object viewModel);
    }
}