using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Page
{
    [Flags]
    public enum EditorMode
    {
        None,
        ReadOnly,
        Edit
    }
}