using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Page
{
    public abstract class AuthenticatedView
    {
        public LoginView UserInfo { get; set; }
    }
}