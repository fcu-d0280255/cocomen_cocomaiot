using Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Page
{
    public abstract class AuthenticatedView
    {
        public LoginView UserInfo { get; set; }
    }
}