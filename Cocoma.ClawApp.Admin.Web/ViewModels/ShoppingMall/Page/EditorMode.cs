using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Page
{
    [Flags]
    public enum EditorMode
    {
        None,
        ReadOnly,
        Edit
    }
}