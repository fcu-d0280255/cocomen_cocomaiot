using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Binodata.Common.Services;
using Cocoma.ClawApp.Business.Models;
using Cocoma.ClawApp.ShoppingMall.Web.Attribute;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Page;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.User;

namespace Cocoma.ClawApp.ShoppingMall.Web.Controllers
{
    [Member]
    public abstract class AuthenticatedController : Controller
    {
        protected Business.Models.Member MemberInfo
        {
            get
            {
                return AutoMapperInstance.ConvertModel<LoginView, Business.Models.Member>(this.UserInfo);
            }
        }

        protected LoginView UserInfo
        {
            get
            {
                return AccountService.Get<LoginView>(this.HttpContext.ApplicationInstance.Context);
            }
        }

        protected void UpdateUserInfo(Business.Models.Member member)
        {
            LoginView user_info;

            user_info = AutoMapperInstance.ConvertModel<Business.Models.Member, LoginView>(member);
            AccountService.Update(user_info, HttpContext.ApplicationInstance.Context);
        }

        protected override ViewResult View(IView view, object model)
        {
            if (model is AuthenticatedView)
            {
                ((AuthenticatedView)model).UserInfo = this.UserInfo;
            }

            return base.View(view, model);
        }
        protected override ViewResult View(string viewName, string masterName, object model)
        {
            if (model is AuthenticatedView)
            {
                ((AuthenticatedView)model).UserInfo = this.UserInfo;
            }

            return base.View(viewName, masterName, model);
        }
    }
}